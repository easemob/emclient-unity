#!/usr/bin/env python3
"""Download and verify pinned imsdk-deps-builder OSS packages for emclient-unity.

Reads deps.lock.json at the repository root, fetches the pinned release from OSS
anonymously over HTTPS, verifies SHA-256 digests (and minisign signature when
minisign is on PATH), extracts selected targets under thirdparty/<version>/, and
optionally assembles the macOS Desktop bundle (adding aosl + agora_facilities)
audited by emclient-linux/desktop/tools/audit_dependencies.py.
"""

from __future__ import annotations

import argparse
import hashlib
import json
import os
import shutil
import subprocess
import sys
import tarfile
from pathlib import Path, PurePosixPath
from tempfile import TemporaryDirectory
from urllib.request import HTTPRedirectHandler, ProxyHandler, build_opener

OSS_BASE = "https://download-sdk.oss-cn-beijing.aliyuncs.com/downloads/sdk/thirdlibrary/build/imsdk-deps/releases"
UNITY_ROOT = Path(__file__).resolve().parents[5]
DEFAULT_LOCK = UNITY_ROOT / "deps.lock.json"
DEFAULT_INTO = UNITY_ROOT / "thirdparty"


class _NoRedirect(HTTPRedirectHandler):
    def redirect_request(self, *args, **kwargs):
        return None


def sha256_file(path: Path) -> str:
    h = hashlib.sha256()
    with path.open("rb") as f:
        for chunk in iter(lambda: f.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()


def download_verified(url: str, dest: Path, expected_sha256: str | None = None, expected_size: int | None = None) -> Path:
    dest.parent.mkdir(parents=True, exist_ok=True)
    if dest.is_file() and expected_sha256 and sha256_file(dest) == expected_sha256:
        if expected_size is None or dest.stat().st_size == expected_size:
            return dest
    opener = build_opener(ProxyHandler({}), _NoRedirect())
    with TemporaryDirectory(dir=dest.parent) as tmpdir:
        tmp = Path(tmpdir) / dest.name
        with opener.open(url, timeout=120) as resp, tmp.open("wb") as out:
            shutil.copyfileobj(resp, out, 1 << 20)
        if expected_size is not None and tmp.stat().st_size != expected_size:
            raise ValueError(f"Size mismatch for {url}: got {tmp.stat().st_size}, expected {expected_size}")
        if expected_sha256 is not None:
            actual = sha256_file(tmp)
            if actual != expected_sha256:
                raise ValueError(f"SHA-256 mismatch for {url}: got {actual}, expected {expected_sha256}")
        tmp.replace(dest)
    return dest


def safe_extract_tar_gz(archive_path: Path, dest_dir: Path) -> None:
    if dest_dir.exists():
        shutil.rmtree(dest_dir)
    dest_dir.mkdir(parents=True, exist_ok=True)
    links: list[tuple[Path, str]] = []
    with tarfile.open(archive_path, "r:gz") as tar:
        for member in tar.getmembers():
            rel = PurePosixPath(member.name)
            if not rel.parts or member.name in (".", "./"):
                continue
            if rel.is_absolute() or ".." in rel.parts:
                raise ValueError(f"Unsafe archive entry: {member.name}")
            out_path = dest_dir / Path(*rel.parts)
            if member.isdir():
                out_path.mkdir(parents=True, exist_ok=True)
            elif member.issym():
                links.append((out_path, member.linkname))
            elif member.isfile():
                out_path.parent.mkdir(parents=True, exist_ok=True)
                src = tar.extractfile(member)
                if src is None:
                    raise ValueError(f"Could not read archive member: {member.name}")
                with src, out_path.open("wb") as dst:
                    shutil.copyfileobj(src, dst)
                os.chmod(out_path, member.mode & 0o755)
            else:
                raise ValueError(f"Unsupported archive entry type: {member.name}")
    for link_path, link_target in links:
        if PurePosixPath(link_target).is_absolute() or ".." in PurePosixPath(link_target).parts:
            raise ValueError(f"Unsafe symlink target: {link_target}")
        link_path.parent.mkdir(parents=True, exist_ok=True)
        link_path.symlink_to(link_target)


def verify_components(target_dir: Path) -> None:
    comp_path = target_dir / "components.json"
    manifest_path = target_dir / "manifest.json"
    if comp_path.is_file():
        info = json.loads(comp_path.read_text(encoding="utf-8"))
        for lib in info.get("libraries", []):
            lib_file = target_dir / lib["path"]
            if not lib_file.is_file():
                raise ValueError(f"Missing library: {lib_file}")
            actual = sha256_file(lib_file)
            if actual != lib["sha256"]:
                raise ValueError(f"Library SHA-256 mismatch: {lib_file}")
    elif manifest_path.is_file():
        info = json.loads(manifest_path.read_text(encoding="utf-8"))
        files = info.get("files", {})
        if not files:
            raise ValueError(f"Empty files map in {manifest_path}")
        for rel, expected in files.items():
            target_file = target_dir / rel
            if not target_file.is_file():
                raise ValueError(f"Missing file: {target_file}")
            actual = sha256_file(target_file)
            if actual != expected:
                raise ValueError(f"File SHA-256 mismatch: {target_file}")
    else:
        raise ValueError(f"Missing components.json / manifest.json in {target_dir}")


def desktop_compiler(banner: str) -> str:
    if not banner.startswith("Apple clang version "):
        return banner
    clang = "/usr/bin/clang++"
    macros = "__clang_major__ __clang_minor__ __clang_patchlevel__ __apple_build_version__"
    parts = subprocess.check_output(
        [clang, "-E", "-P", "-x", "c++", "-"], input=macros + "\n", text=True
    ).split()
    if len(parts) != 4 or not all(p.isdecimal() for p in parts):
        return banner
    return "AppleClang " + ".".join(parts)


def assemble_macos_desktop(
    package_dir: Path,
    dest_dir: Path,
    core_dir: Path,
    aosl_path: Path,
    agora_dir: Path,
) -> Path:
    info = json.loads((package_dir / "components.json").read_text(encoding="utf-8"))
    target_name = info["target"]
    if target_name not in ("macos-arm64-native", "macos-x86_64-native"):
        raise ValueError(f"Unsupported macOS desktop package target: {target_name}")
    _, arch, _ = target_name.split("-")
    audit = core_dir / "desktop/tools/audit_dependencies.py"

    if dest_dir.exists():
        shutil.rmtree(dest_dir)
    dest_dir.mkdir(parents=True, exist_ok=True)

    headers = dest_dir / "include"
    shutil.copytree(package_dir / "include", headers)
    shutil.copytree(package_dir / "licenses", dest_dir / "licenses")

    api = headers / "aosl/api"
    api.mkdir(parents=True, exist_ok=True)
    for suffix in ("defs", "errno", "log", "mpq", "ref", "so", "thread", "types", "xdump", "version"):
        shutil.copy2(core_dir / "3rd_party/aosl/api" / f"aosl_{suffix}.h", api)
    shutil.copytree(core_dir / "3rd_party/facility/include", headers / "facility/include")

    entries = []
    for item in info["libraries"]:
        if item["id"] == "nghttp2":
            continue
        comp_name = item["component"]
        source = info["components"][comp_name]["source"]
        src_path = package_dir / item["path"]
        if sha256_file(src_path) != item["sha256"]:
            raise ValueError(f"SHA-256 mismatch on {src_path}")
        rel = src_path.name if item["linkage"] == "dynamic" else f"lib/{src_path.name}"
        out_path = dest_dir / rel
        out_path.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(src_path, out_path)
        license_file = {"curl": "COPYING", "sqlcipher": "LICENSE.md"}.get(comp_name, "LICENSE")
        entries.append(
            dict(
                item,
                path=rel,
                version=source["version"],
                source=source["url"],
                build_command=f"imsdk-deps-builder {info.get('target', target_name)} {comp_name}",
                license=f"licenses/{comp_name}/{license_file}",
            )
        )

    notice = "licenses/vendor-notice.txt"
    (dest_dir / notice).write_text(
        "Proprietary prebuilt binaries (AOSL & Agora facilities). Do not redistribute outside authorized SDK builds.\n",
        encoding="utf-8",
    )

    vendors = {"aosl": aosl_path}
    for key in ("ap", "transport", "utils", "generic_report", "edge_allocator"):
        vendors[f"agora_{key}"] = agora_dir / f"libagora_{key}_static.a"

    for key, src in vendors.items():
        if not src.is_file():
            raise FileNotFoundError(f"Missing vendor binary for {key}: {src}")
        rel = "aosl.framework/aosl" if key == "aosl" else f"lib/{src.name}"
        out_path = dest_dir / rel
        out_path.parent.mkdir(parents=True, exist_ok=True)
        arches = subprocess.check_output(["lipo", "-archs", str(src)], text=True).split()
        if arch not in arches:
            raise ValueError(f"Vendor binary {src} lacks {arch} slice (found: {arches})")
        if arches == [arch]:
            shutil.copy2(src, out_path)
            action = f"copy {arch}"
        else:
            subprocess.run(["lipo", str(src), "-thin", arch, "-output", str(out_path)], check=True)
            action = f"lipo -thin {arch}"
        entries.append(
            dict(
                id=key,
                path=rel,
                linkage="dynamic" if key == "aosl" else "static",
                version="1.3.0" if key == "aosl" else "0.0.60.11",
                source="sha256:" + sha256_file(src),
                sha256=sha256_file(out_path),
                build_command=action,
                license=notice,
            )
        )

    headers_sha = subprocess.check_output(
        [sys.executable, str(audit), "--hash-headers", str(headers)], text=True
    ).strip()

    manifest = {
        "schema_version": 1,
        "source_components": info["components"],
        "sqlcipher_provider": info["sqlcipher_provider"],
        "target": f"macos-{arch}",
        "configuration": "Release",
        "compiler": desktop_compiler(info["compiler"]),
        "minimum_os": info["minimum_os"],
        "runtime": "libc++",
        "include_root": "include",
        "headers_sha256": headers_sha,
        "include_directories": [
            ".",
            "facility/include",
            "facility/include/agora_utils/inc",
            "facility/include/agora_facilities/inc",
            "facility/include/agora_facilities/internal",
            "facility/include/agora_facilities",
            "facility/include/aut",
            "aosl",
        ],
        "libraries": entries,
    }
    (dest_dir / "dependencies.json").write_text(json.dumps(manifest, indent=2) + "\n", encoding="utf-8")

    subprocess.run(
        [sys.executable, str(audit), "--bundle", str(dest_dir), "--check-target", f"macos-{arch}", "--sqlcipher"],
        check=True,
    )
    return dest_dir


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--lock", type=Path, default=DEFAULT_LOCK, help="Path to deps.lock.json")
    parser.add_argument("--into", type=Path, default=DEFAULT_INTO, help="Destination thirdparty root")
    parser.add_argument("--target", action="append", help="Specific target(s) from deps.lock.json; defaults to all")
    parser.add_argument("--assemble-desktop", action="store_true", help="Also assemble macOS desktop bundle with AOSL + Agora")
    parser.add_argument("--core", type=Path, default=UNITY_ROOT.parent / "emclient-linux", help="Path to emclient-linux")
    parser.add_argument("--aosl", type=Path, help="Path to macOS aosl binary (aosl.framework/aosl)")
    parser.add_argument("--agora", type=Path, help="Directory containing libagora_*_static.a")
    args = parser.parse_args()

    lock = json.loads(args.lock.read_text(encoding="utf-8"))
    version = lock["version"]
    manifest_sha = lock["manifest_sha256"]
    locked_targets = lock["targets"]
    selected = args.target if args.target else locked_targets
    for t in selected:
        if t not in locked_targets:
            raise SystemExit(f"Target {t!r} is not listed in {args.lock}: {locked_targets}")

    version_root = args.into / version
    cache_dir = args.into / ".cache" / version
    manifest_path = version_root / "manifest.json"
    download_verified(f"{OSS_BASE}/{version}/manifest.json", manifest_path, expected_sha256=manifest_sha)

    # Optional minisign verification when minisign is installed
    pub_key = args.lock.parent / lock.get("public_key", "keys/release.pub")
    if shutil.which("minisign") and pub_key.is_file():
        sig_path = version_root / "manifest.json.minisig"
        download_verified(f"{OSS_BASE}/{version}/manifest.json.minisig", sig_path)
        subprocess.run(["minisign", "-Vm", str(manifest_path), "-p", str(pub_key)], check=True)
        print(f"[OK] minisign verified manifest.json with {pub_key}")

    manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
    if manifest.get("version") != version:
        raise SystemExit(f"Manifest version mismatch: {manifest.get('version')} != {version}")

    for t in selected:
        entry = manifest["targets"][t]
        archive_rel = entry["path"]
        archive_dest = cache_dir / archive_rel
        print(f"[FETCH] {version}/{t} <- {OSS_BASE}/{version}/{archive_rel}")
        download_verified(
            f"{OSS_BASE}/{version}/{archive_rel}",
            archive_dest,
            expected_sha256=entry["sha256"],
            expected_size=entry["size"],
        )
        target_dir = version_root / t
        safe_extract_tar_gz(archive_dest, target_dir)
        verify_components(target_dir)
        print(f"[OK] Installed and verified {target_dir}")

        if args.assemble_desktop and t in ("macos-arm64-native", "macos-x86_64-native"):
            if not args.aosl or not args.agora:
                raise SystemExit("--assemble-desktop requires --aosl and --agora")
            arch = t.split("-")[1]
            desktop_dir = version_root / f"desktop-macos-{arch}"
            assemble_macos_desktop(target_dir, desktop_dir, args.core.resolve(), args.aosl.resolve(), args.agora.resolve())
            print(f"[OK] Assembled audited macOS desktop bundle: {desktop_dir}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
