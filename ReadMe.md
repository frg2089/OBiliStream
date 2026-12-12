# OBiliStream

一个基于 [OBSharp](https://github.com/OBSharp) 的 OBS Studio .NET 插件，把哔哩哔哩直播接入 OBS：扫码登录账号，然后从插件面板一键开播 / 关播，推流地址与推流码由 B 站接口自动获取。

## 功能

- **账号设置**：OBS「工具」菜单中的「哔哩哔哩账号设置」窗口，使用 B 站手机 App 扫码登录，显示昵称、UID 与头像；登录状态（Cookie）自动持久化。
- **直播面板**：名为「哔哩哔哩直播」的 Dock，显示登录状态、直播间状态与开播 / 关播按钮。
- **自动推流**：开播时调用 B 站接口获取 RTMP 地址与推流码，配置为 OBS 的自定义 RTMP 服务（`rtmp_custom`）并开始推流；关播时同时停止 OBS 推流与 B 站直播。
- **人脸认证**：目标分区需要实名 / 人脸认证时，面板显示认证二维码，用 B 站 App 扫码后重试。
- **状态联动**：在设置窗口完成登录后，直播面板会自动刷新直播间状态，无需重新打开 OBS。

## 目录结构

```text
src/
  OBiliStream/             # OBS 插件主体
    Plugin.cs              # 插件入口、Dock 与设置窗口、依赖注入注册
    Pages/                 # UI 页面（PageBase / AccountPage / LivePage）
    ObsStreaming.cs        # OBS 推流控制
    ObsPluginPaths.cs      # 插件配置目录解析
    appsettings.json       # Cookie 与 HttpClient 配置
  OBiliStream.BiliApi/     # 哔哩哔哩 Web API 客户端
```

## 环境要求

- .NET SDK 11.0.100 或更高功能版本（由 `global.json` 固定，允许 `latestFeature` 前滚）。
- OBS Studio，以及已安装的 OBSharp 插件宿主（Loader / Runtime）。
- NuGet 还原需要访问两个源：nuget.org 与 GitHub Packages 上的 OBSharp 源。首次还原前需配置 GitHub 凭据（PAT，至少包含 `read:packages`）：

```powershell
dotnet nuget update source OBSharp `
  --username <你的GitHub用户名> --password <PAT> `
  --store-password-in-clear-text
```

> `nuget.config` 已配置包源映射：`OBSharp.*` 走 OBSharp 源，其余走 nuget.org。如果凭据被写入仓库内的 `nuget.config`，请勿将其提交；可改为在用户级 NuGet 配置中维护。

## 构建

```powershell
dotnet restore OBiliStream.slnx
dotnet build OBiliStream.slnx -c Release --no-restore
```

产物位于 `src/OBiliStream/bin/Release/net11.0/`，插件程序集为 `OBiliStream.cil`（由 `OBSharp.Sdk` 将扩展名改为 `.cil`），同目录还包括运行所需的依赖 DLL。

## 安装与使用

1. 按 OBSharp 的部署说明安装宿主模块（Windows 通常为 `%ProgramData%\obs-studio\plugins\OBSharp`）。
2. 将 `OBiliStream.cil` 及其依赖放到 OBSharp 可发现的插件目录，例如：
   `%ProgramData%\obs-studio\plugins\OBiliStream\OBiliStream.cil`。
3. 在 OBSharp 模块数据目录的 `data/plugins.ini` 中启用插件：

   ```ini
   OBiliStream = true
   ```

4. 重启 OBS。此时应出现「哔哩哔哩直播」Dock，工具菜单中出现「哔哩哔哩账号设置」。
5. 打开账号设置，用 B 站 App 扫码登录；然后在直播面板中点击「开始直播」，结束后点击「结束直播」。

> 插件目录的具体位置取决于 OBS 的安装方式（安装版 / 便携版）与 OBSharp 版本，若插件未被发现，请以 OBSharp 文档中的搜索路径为准。

## 配置

`src/OBiliStream/appsettings.json` 中的 `BiliApiClient` 节点控制 API 行为：

- `CookieFile`：Cookie 保存路径，默认为 `cookies.json`。相对路径会解析到插件配置目录（Windows 通常为 `%APPDATA%\obs-studio\plugin_config\obilistream`）。
- `Handler.UseCookies`：是否启用 Cookie 容器。
- `Client.DefaultRequestHeaders`：请求 B 站接口时使用的 HTTP 头。

该配置会随构建复制到输出目录，可按需要修改后再部署。

## 技术栈

- .NET 11 / C# latest，启用 nullable、分析器与 AOT 兼容配置
- OBSharp.Sdk、OBSharp.Interop.Qt、OBSharp.Interop.OBS
- Microsoft.Extensions.DependencyInjection / Options / Logging / Http
- Net.Codecrete.QrCodeGenerator（二维码生成，PNG data URI）

## 许可证

[GNU GPL v2](LICENSE)
