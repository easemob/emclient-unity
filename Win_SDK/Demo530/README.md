# Unity 5.3.0 Windows 11 验证 Demo（`ChatCWrapper.dll` + C# 5.3.0）

本目录提供一套脱离 Unity Editor 的 **Windows 11 原生编译 + C# 5.3.0 真机联调 Demo**，直接编译 `AgoraChatSDK/AgoraChat` 与 `Wrapper_Common`（复用 `emclient-linux/desktop/cmake/CoreSources.txt` 与 `imsdk-deps-builder 2026.12.30.2` 三方库）。

## 1. Windows 11 家庭版环境清单（Visual Studio 之外需确认的组件）

在 Visual Studio Installer（2022 / 2026 Community/Professional/Enterprise）中勾选：
1. **使用 C++ 的桌面开发（Desktop development with C++）**：
   - MSVC C++ x64/x86 生成工具（已验证 MSVC 19.51 / VS 2026 Community）
   - Windows 11 SDK（10.0.22621+ 或 10.0.26100+）
   - 用于 Windows 的 C++ CMake 工具（或独立安装 CMake >= 3.24 并加入 `PATH`）
2. **.NET 桌面开发（.NET desktop development）**：
   - `.NET 8.0 / 9.0 / 10.0 SDK`（`build_and_test_win.ps1` 会自动探测本机 `.NET` 主版本；也可手动传 `-p:DemoTfm=net10.0` / `net8.0` / `net7.0`）
3. **Python 3.10+**：仅在需要重新执行 `fetch_deps.py` 拉取 OSS 包时需要（如果已使用随包附带的 `thirdparty/2026.12.30.2/windows-x86_64-native-mt/`，可免拉取）。

## 2. 需额外补齐的 2 组私有预编译库（Agora + AOSL）

开源 11 个静态库（`2026.12.30.2`，含 BoringSSL `0.20261208.0` / SQLCipher `4.22.0` / curl `8.24.0` / nghttp2 `1.71.0` / libevent `2.1.13` / LWS `5.1.0` / libzip `1.12.1` / zlib `1.4`）由 `deps.lock.json` + `keys/release.pub` 锁定；Git 仓库通过 `.gitignore` 排除 `thirdparty/`，克隆后执行 `fetch_deps.py` 自动从 OSS 拉取并做签名/SHA-256 校验（离线传输压缩包内已预置 `emclient-unity/thirdparty/2026.12.30.2/windows-x86_64-native-mt/` 及 `windows-x86-native-mt/`）。

私有供应商库（`agora` `0.0.60.11` 与 `aosl` `1.3.0`）存放在私有 OSS，请按 `imsdk-deps-builder/docs/prebuilt.md` 拉取后放入 `emclient-unity\thirdparty\vendor\windows-x86_64\`：
- `agora_ap_static.lib`
- `agora_edge_allocator_static.lib`
- `agora_generic_report_static.lib`
- `agora_transport_static.lib`
- `agora_utils_static.lib`
- `aosl.lib`（或 `libaosl.lib`）与 `aosl.dll`

```powershell
# 在 imsdk-deps-builder 中拉取 Windows 私有预编译库示例：
python prebuilt.py install --vendor agora --version 0.0.60.11 --target windows-x86_64 --into .\vendor --config <oss.json>
python prebuilt.py install --vendor aosl  --version 1.3.0     --target windows-x86_64-release --into .\vendor --config <oss.json>
```

## 3. 一键编译与实测（PowerShell）

在 `emclient-unity\Win_SDK\Demo530\` 目录打开 PowerShell：

```powershell
# 1) 编译原生 ChatCWrapper.dll + C# Demo 并跑自动 9 项 WSS E2E（使用本地 QA YAML）
.\build_and_test_win.ps1 -Arch x64 -ConfigPath C:\path\to\tke-sdb-high.local.yaml

# 2) 或仅编译后手动传参运行（不依赖 YAML 凭据）
.\build_and_test_win.ps1 -Arch x64
.\bin\Release\net8.0\Unity530WinDemo.exe --appkey <org#app> --rest http://tke-sdb-a1.easemob.com --wss tke-sdb-im-api-wechat.easemob.com:443 --user <uid> --peer <uid2> --token <im-token>

# 3) 交互式命令行调试（追加 --interactive）
.\bin\Release\net8.0\Unity530WinDemo.exe --config C:\path\to\tke-sdb-high.local.yaml --interactive
```

### 覆盖测试项（全走 WSS 443 + 中文 UTF-8 往返）
- `T1.InitWithOptions`（5.x 全新选项 + WSS TLS）
- `T2.LoginWithToken+State+NTP`（`OnDatabaseOpened`、`OnConnected`、`OnSyncDataStart/Finished`、`ConnectionState`、`GetCorrectedTimestampMs`）
- `T3.MultiBody+UTF8+MessageControl`（双 Body + 中文内容 UTF-8 无乱码回读 + `MessageControl` + 已读回执标记）
- `T4.Conversation5x`（`GetConversationsFromDB`、`GetReadTimestamp`、`ClearConversationUnreadMessageCount`、`CleanConversationsMemoryCache`）
- `T5.ReactionV2.Full9APIs`（全部 9 个 API + `OnReactionChangedV2` 实时推送）
- `T6.Group5x+NameCard`（5.x `GroupOptions`、`UpdateGroupOptions`、中文群名片读写、`DestroyGroup` 清理）
- `T7.UserInfo5x`（`UpdateOwnInfo`、`SubscribeUserInfo`、`FetchSubscribedUsers`、`GetUserInfoFromLocal`、`UnsubscribeUserInfo`）
- `T8.DeleteConversations+LogoutWaitAck`（`DeleteConversations` + `Logout(waitServerAck=true)` + 干净析构退出）

## 4. Unity 5.3.0 四端平版状况与 Windows 11 测试记录（2026-12-31）

### 4.1 四端平版状态总览（基线 `dev_5.3.0`）

| 平台 / 层级 | 平版范围与依赖 | 当前验证结果 | 已知挂起项 / 备注 |
|---|---|---|---|
| **C# API + 镜像** | `4.16.2 → 5.3.0` 全量 API 平版；对齐 iOS/Android 5.x 移除 43 个废弃 API（保留 Reaction V1 `[Obsolete]`）；158/158 跨层方法三端一致；`NativeListener.cs` 补齐 Windows 现代 `.NET`/Unity `COMPILE_TYPE_IL2CPP` UTF-8 透传 | ✅ `AgoraChatSDK/AgoraChat` 与 `UnityChatDemo/Assets/AgoraChat/AgoraChat` 镜像 `diff` 为 0；`.NET 7`（macOS / 模拟 `UNITY_STANDALONE_WIN`）与 `.NET 10`（Win11）均 0 errors | 保留 `UnityChatDemo/Assets/Script/` 中 4.x 旧按钮代码（兼容历史定制） |
| **macOS（Wrapper_Common）** | 复用 `emclient-linux` `feat/5x-unity-5.3.0` + OSS `2026.12.30.2`（`deps.lock.json` + `keys/release.pub` + `fetch_deps.py`，移除全部 4.x 旧库回退） | ✅ `ChatCWrapper.bundle` 编译 0 errors；真机 `tke-sdb` WSS 9/9 E2E 全部通过（含中文 UTF-8 往返） | — |
| **Android（Wrapper_Android）** | 34 个文件平版对齐 `emclient-android` 5.3.0；`build.gradle` 支持 `libs/*.jar` 与 `*.aar` | ✅ 73/73 Java 文件 `javac 17` 0 errors 编译通过 | Reaction V2 暂留 `TODO(HIM-24453)` 占位待 Android L1 落地后接通；待真机打包运行验证 |
| **iOS（Wrapper_iOS）** | 26 个文件平版对齐 `emclient-ios` 5.3.0（0 新增文件，无 `project.pbxproj` 漂移） | ✅ 53/53 `.m`/`.mm` 文件 `iphonesimulator arm64` 0 errors 编译通过 | Reaction V2 留 `TODO(HIM-24453)` 占位，另有 5 处 `TODO(iOS 5.3.0)` 占位（`EMClientWrapper`/`EMConversationWrapper`/`EMChatManagerWrapper`/`EMGroupManagerWrapper`/`EMRoomManagerWrapper`）待 iOS L1 补齐后接通；待真机打包运行验证 |
| **Windows（Wrapper_Common + Demo530）** | 共享 `Wrapper_Common` 158/158 契约；OSS `2026.12.30.2` x64/x86 静态库；`CMakeLists.txt` 增 `-DNOMINMAX` 并统一使用 `emencryptutils_desktop.cpp` 跨平台 BoringSSL 5.x AES-GCM；`models.cpp` 按 L0 规范 `#ifndef _WIN32` 跳过 `setDeviceUuid`；配套 `emclient-linux` 15 文件 MSVC 适配 | ✅ Windows 11 x64 原生编译 + 离线初始化 + 中文路径通过（详见下表） | WSS 9 项 E2E、x86、历史 DB 兼容、Unity Editor/Player 实机运行待验证 |

### 4.2 Windows 11 实机测试明细

- **实测环境**：Windows 11 家庭版 · Visual Studio 2026 Community（`MSVC 19.51.36248`）· Windows SDK `10.0.26100.0` · CMake `4.4.0` · `.NET SDK 10.0.301` · OSS `2026.12.30.2`（x64/x86 各 318/318 SHA-256 通过）· 本机私有库 Agora `0.0.60.11` & AOSL `1.3.0` x64。

| 验证项目 | 状态 | 说明 |
|---|---|---|
| C++ Native x64 编译（`easemob.lib` / `SdkWrapper.dll` / `CommonWrapper.dll` / `ChatCWrapper.dll`） | ✅ 通过 | 0 errors（已合入 2 轮共 15 个 `emclient-linux` + 4 个 `emclient-unity` 适配修复） |
| C# Demo（.NET 10）编译与 Native DLL 自动复制 | ✅ 通过 | 0 errors；`build_and_test_win.ps1` 已补齐各阶段 `$LASTEXITCODE` 强校验与 `licenses` 重跑清理 |
| SDK 离线初始化 | ✅ 通过 | 正常初始化与资源释放 |
| 中文路径初始化与 UTF-8 回调解码 | ✅ 通过 | 通过 `NativeListener.cs` `COMPILE_TYPE_IL2CPP` 透传修复，3/3 中文 UTF-8 用例通过 |
| WSS 联网 9 项 E2E（登录/收发消息/重连/Reaction V2/群组/用户信息/登出） | ⏸ 待执行 | 需传入私有 QA YAML（`-ConfigPath`）在 Win11 实机执行 |
| Windows 历史 DB 加密兼容性（`emencryptutils_desktop.cpp` AES-GCM） | ⏸ 待验证 | 已抽离为跨平台 `emencryptutils_desktop.cpp`，后续在 Windows 实机补 4.x 历史 DB 迁移回归 |
| Windows `models.cpp` 跳过 `setDeviceUuid` 行为确认 | ⏸ 待确认 | 当前对齐 L0 `emchatconfigs.h` 自动获取设备 UUID；若产品需自定义 UUID 需补 L0 Windows 接口 |
| Windows x86（Win32）编译与 Unity Editor / Standalone Player 实机运行 | ⏸ 待验证 | 当前仅完成 x64 控制台宿主验证 |
