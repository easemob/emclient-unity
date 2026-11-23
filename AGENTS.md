# AGENTS.md

本文件面向通用代码 agent，帮助其在当前仓库中定位 Unity 封装、保持四个平台的跨层契约一致，并选择仓库实际具备的构建与验证方式。

## 仓库定位

- 当前主线是 `new`。
- 本仓库是 Unity C# 封装层。Android 和 iOS 经各自平台 wrapper 调用移动端 SDK；Windows 和 macOS 直接编译同级目录的 `emclient-linux` C++ 核心。
- `emclient-unity` 与 `emclient-linux` 必须位于同一级目录。桌面 CMake 通过相对路径读取核心源码和依赖，没有 submodule、lock 文件或固定 commit。
- Unity 版本与 Linux、iOS、Android 底层版本解耦。分析历史版本或出包前必须分别确认版本，不能用 Unity 版本号直接推断底层版本号。

## 项目目录结构与入口

```text
.
|-- AgoraChatSDK/
|   |-- AgoraChat/                         C# API、model、manager、P/Invoke 与回调队列
|   |   |-- SDKClient.cs                   SDK 单例入口
|   |   |-- Impls/IClient.cs               初始化实现与 manager 装配
|   |   |-- Managers/BaseManager.cs        NativeCall/NativeGet 公共入口
|   |   `-- Native/CWrapperNative.cs       P/Invoke 声明
|   |-- CWrapper/CWrapper/src/CWrapper.cpp 统一 C ABI
|   |-- CWrapper/Wrapper/Wrapper_Android/  JNI 与 Java wrapper
|   |-- CWrapper/Wrapper/Wrapper_iOS/      Objective-C wrapper
|   `-- CWrapper/Wrapper/Wrapper_Common/   Windows/macOS common 与 C++ SDK wrapper
|-- UnityChatDemo/
|   |-- Assets/AgoraChat/AgoraChat/        C# 源码镜像
|   |-- Assets/AgoraChat/Plugins/          各平台二进制放置目录，Git 忽略
|   `-- Assets/Script/                     示例场景使用的人工测试脚本
|-- Win_SDK/                               Windows C# 测试与 NuGet 打包
|-- BuildSDK.md                            仓库构建说明
`-- backup/                                已移除代码的备份，不是实现入口
```

公开 manager 包括 `ChatManager`、`ContactManager`、`GroupManager`、`RoomManager`、`UserInfoManager`、`PresenceManager`、`ChatThreadManager`；内部对象操作还使用 `ConversationManager` 和 `MessageManager`。

## 开发规范和关键约束

- C# 源码有两份：`AgoraChatSDK/AgoraChat/` 和 `UnityChatDemo/Assets/AgoraChat/AgoraChat/`。修改公开 API、实现、回调、枚举或版本号时，必须同步两份对应文件。
- manager 名、method 名、JSON 字段名、callback ID 和枚举值是 C# 与各平台 wrapper 的跨层契约。修改一端时，必须同步检查 Android、iOS 和桌面 wrapper 的对应实现。
- C# 调用链通常是 `SDKClient` / manager → `BaseManager.NativeCall/NativeGet` → `CWrapperNative` → `CWrapper.cpp` → 平台 wrapper。定位问题时按此链路逐层核对，不要绕过桥接层直接修改底层。
- `UnityChatDemo/Assets/AgoraChat/Plugins/`、`*.unitypackage`、JAR、framework、SO、DLL 和 NuGet 包均被 `.gitignore` 排除。不要把本地产物当作源码提交。
- `backup/` 仅供历史参考，不要从中修复当前实现，也不要把其中代码复制回主路径而不核对现行契约。

## 回调线程模型

- 非 Windows C# 构建把 native callback 放入 `CallbackQueue_UnityMode`，由 `UnityHelper.Update()` 每帧处理一个回调，业务 delegate 最终回到 Unity 主线程。
- `_WIN32` C# 构建使用 `ThreadPool.QueueUserWorkItem`，回调不保证位于 UI 或 Unity 主线程。
- Android wrapper 通过 `EMWrapperThreadUtil` 的 `Handler(Looper.getMainLooper())` 先投递到 Android 主线程。
- iOS wrapper 通过 `EMThreadQueue` 投递到 `dispatch_get_main_queue()`。
- 排查回调延迟、卡顿和线程安全问题时，同时检查平台 wrapper 的第一次投递与 C# `CallbackQueue.cs` / `UnityHelper.cs` 的第二次投递。

## 四个平台构建与产物

### Android

- JNI wrapper：进入 `AgoraChatSDK/CWrapper/Wrapper/Wrapper_Android/Wrapper` 执行 `sh build.sh`。脚本实际运行 `ndk-build clean` 和 `ndk-build`，生成 `libChatCWrapper.so` 到该工程的 `libs/<ABI>/`。
- Java wrapper：进入 `AgoraChatSDK/CWrapper/Wrapper/Wrapper_Android/JavaWrapperDemo`，使用仓库内 `./gradlew :wrapper:build` 构建 Android library；`wrapper/build.gradle` 还提供 `makeJar` 任务并依赖 `build`。
- Unity 插件放到 `UnityChatDemo/Assets/AgoraChat/Plugins/Android`。仓库没有完整的最终复制脚本和正式 AAR 文件名记录，出包前要按实际产物清单人工核对。

### iOS

- 底层 framework 版本与下载由 `AgoraChatSDK/CWrapper/Wrapper/Wrapper_iOS/download_ios_sdk.sh` 管理。
- 从仓库根执行 `sh AgoraChatSDK/buildScript/build_ios.sh`。脚本通过 `xcodebuild` 构建 `wrapper.framework` 和 `ChatCWrapper.framework`，并移到 `Wrapper_iOS/build_<时间戳>/`。
- 将 `wrapper.framework`、`ChatCWrapper.framework`、`HyphenateChat.framework` 和 `aosl.framework` 放到 `UnityChatDemo/Assets/AgoraChat/Plugins/iOS`；`IOSBuildSetting.cs` 会在 Unity 导出 Xcode 工程后嵌入这些 framework。

### Windows

- 按 `BuildSDK.md`，在 `AgoraChatSDK/CWrapper/Wrapper/Wrapper_Common/wrapper_build/proj` 执行 `cmake -G "Visual Studio 16 2019" ..`，打开生成的 `WrapperBuilder.sln`，使用 VS 2019、Release、x64 构建。
- C++ 侧产物位于 `wrapper_build/proj/bin/Release`：`ChatCWrapper.dll`、`CommonWrapper.dll`、`SdkWrapper.dll`。C# 侧打开并构建 `AgoraChatSDK/AgoraChat.sln`，产出 `AgoraChat.dll`。
- Unity Windows 插件放到 `UnityChatDemo/Assets/AgoraChat/Plugins/x64`。Windows 独立 SDK 的复制和 NuGet 打包由 `Win_SDK/Distribute` 下的脚本完成。

### macOS

- `wrapper_build/CMakeLists.txt` 在 Apple 平台构建 universal `arm64;x86_64` 的 `easemob_universal.framework`、`SdkWrapper_universal`、`CommonWrapper_universal` 和 `ChatCWrapper.bundle`。在 `wrapper_build/proj` 中用 Xcode 生成器配置并构建该 CMake 工程。
- `build_mac/cplib_universal.sh` 把 `emclient-linux` 的 universal 动态库复制到 `ChatCWrapper.bundle/Contents/Resources/lib`，并处理 framework 中的软链接。
- Unity macOS 插件放到 `UnityChatDemo/Assets/AgoraChat/Plugins/macOS`。

桌面构建的前提始终是两个仓库同级。CMake 直接读取当前 `emclient-linux` 工作区，不固定其分支或 commit；正式构建必须另行记录精确 commit。

## 品牌出包

Windows 发布保留三条品牌线，均位于 `Win_SDK/Distribute/`：

| 品牌 | 脚本 | nuspec |
|---|---|---|
| easemob | `easemob_build.bat` | `chat_sdk.nuspec` |
| agora | `agora_build.bat` | `agora_chat_sdk.nuspec` |
| shengwang | `shengwang_build.bat` | `shengwang_chat_sdk.nuspec` |

修改品牌包时，只调整目标品牌文件，并检查 DLL 名称、namespace 转换结果和 nuspec 版本。不要把三条线的版本号默认视为同步。

## 版本号位置

- Unity 对外版本：`AgoraChatSDK/AgoraChat/SDKClient.cs` 的 `SdkVersion`，以及镜像 `UnityChatDemo/Assets/AgoraChat/AgoraChat/SDKClient.cs`。
- Android 底层版本：`AgoraChatSDK/CWrapper/Wrapper/Wrapper_Android/JavaWrapperDemo/wrapper/build.gradle` 中的 HyphenateChat JAR 或 Maven 依赖。
- iOS 底层版本：`AgoraChatSDK/CWrapper/Wrapper/Wrapper_iOS/download_ios_sdk.sh` 的 `SDKVERISON`。
- Windows/macOS 底层版本：该次构建实际使用的 `emclient-linux` ref 和 `include/emconfigmanager.h` 版本常量。
- Windows NuGet 版本：`Win_SDK/Distribute/*.nuspec`。

Unity 与底层版本的对应关系维护在同级 workspace 的知识库文件 `/Users/zhaoliang/code/easemob/sdk-knowledge/repos/unity.md`。版本字符串、tag 和实际构建 commit 可能不一致；能拿到精确构建 commit 时优先使用 commit。

## 默认改动边界

- 只修改任务涉及的 C#、C ABI 或平台 wrapper，避免顺手改动另一品牌、历史 `backup/`、打包脚本或二进制产物。
- 修改 C# 文件后同步镜像；修改跨层契约后逐个平台搜索同一 manager、method、JSON key 或枚举值。
- 除非任务明确要求出包，不要运行 NuGet 打包、签名、上传或生成 `.unitypackage`。
- 桌面任务不要自行切换或修改相邻 `emclient-linux` 的分支；先确认目标 ref，并优先用 `git show <ref>:<path>` 只读分析历史版本。

## 默认验证策略

仓库没有统一的自动化测试入口，也没有覆盖四个平台的 CI 测试命令：

- `UnityChatDemo/Assets/Script/*ManagerTest.cs` 是 Demo 场景驱动的人工测试脚本，不是可直接批量运行的单元测试套件。
- `Win_SDK/FrameworkTest` 是 Windows 控制台测试工程，可在相关 DLL 构建完成后用 Visual Studio 编译并人工运行。
- Android Gradle 配置声明了 JUnit/Espresso 依赖，但当前未看到实际 `src/test` 或 `src/androidTest` 用例。

最小验证顺序：

1. 对比本次涉及的两份 C# 镜像文件，确认公开签名和 `SdkVersion` 等改动一致。
2. 搜索并核对 C#、Android、iOS、桌面 wrapper 中受影响的 manager/method、JSON 字段和枚举值。
3. 构建受影响的平台 wrapper；涉及 Unity 行为时，再导入本地产物并在 `UnityChatDemo` 对应场景人工验证。
4. 涉及 Windows 独立 SDK 时，额外编译并运行 `Win_SDK/FrameworkTest`。

若缺少 Unity、Xcode、Android NDK 或 Visual Studio 环境，应如实记录未执行的构建，不要用无关检查替代。

## 已知缺口

- `UnityChatDemo/Assets/Editor/BuildSDK.cs` 中 Android、Windows、macOS 菜单函数为空；导出函数只打印日期，没有实际导出逻辑。
- 仓库没有可复现的 `.unitypackage` 导出脚本、完整产物清单和发布校验步骤。
- Android 最终 AAR 名称及复制到 Unity Plugins 的流程没有完整文档或脚本。
- 桌面 CMake 不锁定 `emclient-linux` commit，正式出包必须通过外部发版记录固化源码坐标。

## 敏感文件处理

`.gitignore` 会排除以下运行时配置：

- `appkey.conf`
- `token.conf`

当前仓库未跟踪 keystore、证书或 App Key 配置；若本地工作区后来出现这些文件，除非任务明确涉及签名或凭据，否则不要主动读取、修改或传播内容。
