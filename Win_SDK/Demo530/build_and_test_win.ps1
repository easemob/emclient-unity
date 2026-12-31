param(
    [ValidateSet("x64", "Win32")]
    [string]$Arch = "x64",
    [string]$VendorDir = "",
    [string]$ConfigPath = "",
    [switch]$Interactive,
    [switch]$SkipNativeBuild
)

$ErrorActionPreference = "Stop"

$DemoDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$UnityRoot = (Resolve-Path (Join-Path $DemoDir "..\..")).Path
$WrapperBuild = Join-Path $UnityRoot "AgoraChatSDK\CWrapper\Wrapper\Wrapper_Common\wrapper_build"
$DepsVer = (Get-Content (Join-Path $UnityRoot "deps.lock.json") -Raw | ConvertFrom-Json).version
$TargetName = if ($Arch -eq "Win32") { "windows-x86-native-mt" } else { "windows-x86_64-native-mt" }
$DepsRoot = Join-Path $UnityRoot "thirdparty\$DepsVer\$TargetName"
$NativeBuildDir = Join-Path $DemoDir "build-native-$Arch"

if (-not $VendorDir) {
    $DefaultVendor = Join-Path $UnityRoot ("thirdparty\vendor\" + $(if ($Arch -eq "Win32") { "windows-x86" } else { "windows-x86_64" }))
    if (Test-Path $DefaultVendor) { $VendorDir = $DefaultVendor }
}

Write-Host "=== Unity 5.3.0 Windows Build & Demo ===" -ForegroundColor Cyan
Write-Host "UnityRoot  : $UnityRoot"
Write-Host "Arch       : $Arch ($TargetName)"
Write-Host "DepsRoot   : $DepsRoot"
Write-Host "VendorDir  : $VendorDir"

# 1. Verify open-source 2026.12.30.2 package
if (-not (Test-Path (Join-Path $DepsRoot "manifest.json"))) {
    Write-Host "[INFO] Open-source deps not found locally, fetching from OSS..." -ForegroundColor Yellow
    python (Join-Path $WrapperBuild "fetch_deps.py") --target $TargetName
    if ($LASTEXITCODE -ne 0) {
        throw "Failed to fetch open-source dependencies (exit code $LASTEXITCODE)."
    }
}

# 2. Verify proprietary vendor libs (Agora facilities + AOSL)
if (-not $SkipNativeBuild) {
    if (-not $VendorDir -or -not (Test-Path $VendorDir)) {
        throw @"
Missing Windows vendor libraries (Agora 0.0.60.11 + AOSL 1.3.0).
Please place these files into:
  $UnityRoot\thirdparty\vendor\$(if ($Arch -eq 'Win32') { 'windows-x86' } else { 'windows-x86_64' })\
    - agora_ap_static.lib
    - agora_edge_allocator_static.lib
    - agora_generic_report_static.lib
    - agora_transport_static.lib
    - agora_utils_static.lib
    - aosl.lib (or libaosl.lib) + aosl.dll
(Downloadable via imsdk-deps-builder/prebuilt.py with private OSS credentials.)
Or re-run with: -VendorDir <path-to-folder>
"@
    }

    # 3. Build native ChatCWrapper.dll / CommonWrapper.dll / SdkWrapper.dll
    $cmakeCmd = Get-Command cmake -ErrorAction SilentlyContinue
    if (-not $cmakeCmd) {
        $vsCandidates = @(
            "${env:ProgramFiles}\Microsoft Visual Studio\18\Community\Common7\IDE\CommonExtensions\Microsoft\CMake\CMake\bin\cmake.exe",
            "${env:ProgramFiles}\Microsoft Visual Studio\2022\Community\Common7\IDE\CommonExtensions\Microsoft\CMake\CMake\bin\cmake.exe",
            "${env:ProgramFiles}\Microsoft Visual Studio\2022\Professional\Common7\IDE\CommonExtensions\Microsoft\CMake\CMake\bin\cmake.exe"
        )
        $cmakeExe = $vsCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
        if (-not $cmakeExe) { throw "cmake not found in PATH or Visual Studio CMake component." }
    } else {
        $cmakeExe = $cmakeCmd.Source
    }

    & $cmakeExe -S $WrapperBuild -B $NativeBuildDir -A $Arch `
        "-DEMCLIENT_DEPENDENCY_ROOT=$DepsRoot" `
        "-DEMCLIENT_WINDOWS_VENDOR_DIR=$VendorDir"
    if ($LASTEXITCODE -ne 0) {
        throw "CMake configure failed (exit code $LASTEXITCODE)."
    }
    & $cmakeExe --build $NativeBuildDir --config Release --parallel
    if ($LASTEXITCODE -ne 0) {
        throw "Native C++ build failed (exit code $LASTEXITCODE)."
    }
}

# 4. Auto-detect installed .NET SDK major version (supports net8.0 / net9.0 / net10.0 / net7.0)
$sdkList = & dotnet --list-sdks
$majors = @()
foreach ($line in $sdkList) {
    if ($line -match '^(\d+)\.') { $majors += [int]$Matches[1] }
}
$selectedMajor = if ($majors -contains 8) { 8 } else { ($majors | Sort-Object -Descending | Select-Object -First 1) }
if (-not $selectedMajor) { throw "No .NET SDK found via 'dotnet --list-sdks'." }
$DemoTfm = "net$selectedMajor.0"
Write-Host "Using .NET TargetFramework: $DemoTfm" -ForegroundColor Cyan

dotnet build (Join-Path $DemoDir "Unity530WinDemo.csproj") -c Release "-p:DemoTfm=$DemoTfm"
if ($LASTEXITCODE -ne 0) {
    throw "C# Demo build failed (exit code $LASTEXITCODE)."
}

$OutDir = Join-Path $DemoDir "bin\Release\$DemoTfm"
if (-not $SkipNativeBuild) {
    $BinRelease = Join-Path $NativeBuildDir "bin\Release"
    if (-not (Test-Path $BinRelease)) {
        throw "Native output directory not found: $BinRelease"
    }
    Copy-Item (Join-Path $BinRelease "*.dll") $OutDir -Force
    Get-ChildItem $VendorDir -Filter "*.dll" -Recurse | Copy-Item -Destination $OutDir -Force
    $DstLicenses = Join-Path $OutDir "licenses"
    if (Test-Path $DstLicenses) {
        Remove-Item $DstLicenses -Recurse -Force
    }
    Copy-Item (Join-Path $DepsRoot "licenses") $DstLicenses -Recurse -Force
    Write-Host "[OK] Native DLLs & licenses copied to $OutDir" -ForegroundColor Green
}

# 5. Run Demo if --ConfigPath provided
if ($ConfigPath) {
    $runArgs = @("--config", $ConfigPath)
    if ($Interactive) { $runArgs += "--interactive" }
    & (Join-Path $OutDir "Unity530WinDemo.exe") @runArgs
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }
} else {
    Write-Host "`nBuild succeeded! Run demo with:" -ForegroundColor Green
    Write-Host "  $OutDir\Unity530WinDemo.exe --config <path-to-tke-sdb-high.local.yaml>"
    Write-Host "  or:"
    Write-Host "  $OutDir\Unity530WinDemo.exe --appkey <org#app> --rest <http://host> --wss <ws-host:443> --user <uid> --peer <uid2> --token <token>"
}
