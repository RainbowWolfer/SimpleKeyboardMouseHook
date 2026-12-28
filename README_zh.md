<div align="center">

<img src="KeyboardMouseHook/AppIcon.png" alt="Simple Keyboard Mouse Hook Logo" width="104" height="104" />

# Simple Keyboard Mouse Hook

**用键盘控制 Windows 鼠标光标、点击与滚轮的轻量系统托盘工具。**

基于 .NET 10 与原生 WPF 构建，零第三方 NuGet 依赖，原生支持 x64 与 ARM64。

[English](README.md) | 简体中文

[![CI](https://github.com/RainbowWolfer/SimpleKeyboardMouseHook/actions/workflows/ci.yml/badge.svg)](https://github.com/RainbowWolfer/SimpleKeyboardMouseHook/actions/workflows/ci.yml)
[![Latest Release](https://img.shields.io/github/v/release/RainbowWolfer/SimpleKeyboardMouseHook?include_prereleases&style=flat-square)](https://github.com/RainbowWolfer/SimpleKeyboardMouseHook/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/RainbowWolfer/SimpleKeyboardMouseHook/total?style=flat-square)](https://github.com/RainbowWolfer/SimpleKeyboardMouseHook/releases)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20(x64%20%7C%20ARM64)-0078D6?style=flat-square&logo=windows)](https://github.com/RainbowWolfer/SimpleKeyboardMouseHook/releases)
[![.NET](https://img.shields.io/badge/.NET-10.0%20WPF-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/github/license/RainbowWolfer/SimpleKeyboardMouseHook?style=flat-square)](LICENSE.txt)

[官网](https://rainbowwolfer.github.io/SimpleKeyboardMouseHook/) · [下载](https://github.com/RainbowWolfer/SimpleKeyboardMouseHook/releases/latest) · [反馈 Bug](https://github.com/RainbowWolfer/SimpleKeyboardMouseHook/issues/new?template=bug_report.yml) · [功能建议](https://github.com/RainbowWolfer/SimpleKeyboardMouseHook/issues/new?template=feature_request.yml) · [更新日志](CHANGELOG.md)

</div>

---

## 界面预览

<p align="center">
  <img src="docs/images/about.png" alt="带有快捷键速查卡片的关于窗口" width="410" />
  <img src="docs/images/settings.png" alt="光标速度、滚轮速度、语言与状态反馈设置窗口" width="390" />
  <br />
  <sub><b>快捷键速查与实时设置</b>：随时微调速度曲线、滚轮速度、自然滚动、拖拽锁定、浏览器侧键、界面语言、提示音与状态胶囊。</sub>
</p>

<p align="center">
  <img src="docs/images/context-menu.png" alt="暗色圆角托盘右键菜单" width="232" />
  &nbsp;&nbsp;
  <img src="docs/images/hud.png" alt="底部状态提示胶囊" width="265" />
  <br />
  <sub><b>暗色圆角托盘菜单与无焦点胶囊</b>：与暗色窗口风格统一的圆角菜单、点击穿透的底部状态胶囊及双态托盘图标（启用时全彩，暂停时灰化）。</sub>
</p>

---

## 快捷键一览

| 快捷键 | 功能 |
| --- | --- |
| `Alt + F3` | 切换启用 / 暂停（或左键单击托盘图标） |
| `W / A / S / D` | 平滑加减速移动鼠标光标 |
| `Ctrl + W / A / S / D` | 慢速像素级精细微调 |
| `Shift + W / A / S / D` | 垂直与水平鼠标滚轮滚动 |
| `Space` | 鼠标左键点击（按住支持拖拽） |
| `Ctrl + Space` | 鼠标右键点击 |
| `Shift + Space` | 鼠标中键点击 |
| `F` | 切换左键拖拽锁定（可在设置中开关） |
| `Q / E` | 浏览器后退 / 前进侧键（可在设置中开关） |

---

## 功能特点

- **平滑加减速与像素精调**：按真实时间步长积分并归一化斜向速度，起步稳、长按快；按住 `Ctrl` 即刻切入慢速精调，轻松点准小控件。
- **完整鼠标操作覆盖**：支持左键与按住拖拽（`Space`）、一键拖拽锁定（`F`）、右键（`Ctrl + Space`）、中键（`Shift + Space`）、四向滚轮与自然滚动（`Shift + WASD`）以及浏览器后退/前进侧键（`Q / E`）。
- **清晰不打扰的状态反馈**：托盘图标在启用时展示全彩、暂停时柔和灰化，配暗色圆角右键菜单、可选短提示音与不抢焦点的底部状态胶囊。
- **轻量常驻零负担**：暂停态完全停止移动循环，基于纯 `.NET 10` WPF 与 Win32 API 实现，零第三方 NuGet 依赖。
- **双语热切换与实用细节**：内置 **English / 简体中文** 即时热切换、开机自启开关、托盘一键「以管理员身份重启」（便于操控任务管理器等提权窗口），配置本地保存于 `%LOCALAPPDATA%\RainbowWolfer\SimpleKeyboardMouseHook\settings.json`。

---

## 下载

### 系统要求
- Windows 10（19041 及以上）或 Windows 11，原生支持 **x64** 与 **ARM64**。

### 该下哪个文件？
每个 [Release](https://github.com/RainbowWolfer/SimpleKeyboardMouseHook/releases/latest) 提供 4 个包：

1. **x64 还是 ARM64？** 绝大多数电脑选 `Win64`（x64）；高通骁龙笔记本或二合一平板（如 Surface Pro）选 `ARM64`。
2. **安装版还是单文件便携版？**
   - **安装版（Installer，约 3.0 MB）** 是轻巧的框架依赖安装包：若电脑缺少 [.NET 10 桌面运行时](https://dotnet.microsoft.com/download/dotnet/10.0) 会自动引导安装，默认装入 `C:\Program Files\RainbowWolfer\SimpleKeyboardMouseHook\` 并创建开始菜单快捷方式。
   - **便携版（Portable，约 63–67 MB）** 是内置完整 .NET 10 运行时的自包含单文件 `.exe`：无需安装、无需管理员权限，放到任意目录双击即用。

| 文件 | 说明 |
| --- | --- |
| `SimpleKeyboardMouseHook_V*_Win64_Installer.exe` | x64 安装版，框架依赖（约 3.0 MB，**绝大多数电脑推荐**） |
| `SimpleKeyboardMouseHook_V*_Win64_Portable.exe` | x64 单文件便携版 `.exe`，自包含免安装（约 67 MB） |
| `SimpleKeyboardMouseHook_V*_ARM64_Installer.exe` | ARM64 安装版，框架依赖（约 3.0 MB，**骁龙本 / Surface Pro 推荐**） |
| `SimpleKeyboardMouseHook_V*_ARM64_Portable.exe` | ARM64 单文件便携版 `.exe`，自包含免安装（约 63 MB） |

> [!NOTE]
> **关于 Windows SmartScreen 提示**：本项目未购买商业代码签名证书，首次运行时 Windows 可能会提示「Windows 已保护你的电脑」，点击 **更多信息 → 仍要运行** 即可。所有发行包均由 GitHub Actions 从公开源码自动编译生成，并附带 `SHA256SUMS.txt` 供核验文件哈希。

---

## 关于这个项目

- **为什么做这个工具**：有时手边不方便摸鼠标、笔记本触控板不好点，或者只想单手靠键盘快速移动与点击，又不想装臃肿的键鼠宏套件，于是做了这个常驻托盘的小工具。
- **个人项目**：围绕个人日常 Windows 使用习惯持续打磨，并以 MIT 协议开源分享。
- **开发方式**：早期手写起步，在升级 `.NET 10` 与零依赖重构时结合了 AI 编程助手协作，架构取舍与交互细节由人工把控，并执行 `.editorconfig` 风格规范、零警告编译门禁与 `MSTest` 单元测试回归。（软件本身 100% 纯本地运行，零遥测、无任何联网请求。）

---

## 从源码构建

### 环境要求
- Windows 10（19041+）或 Windows 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- 可选（编译安装包）：[Inno Setup 7](https://jrsoftware.org/isinfo.php)

### 编译与打包

```powershell
git clone https://github.com/RainbowWolfer/SimpleKeyboardMouseHook.git
cd SimpleKeyboardMouseHook

dotnet build SimpleKeyboardMouseHook.slnx -c Release -warnaserror
dotnet test SimpleKeyboardMouseHook.slnx -c Release
```

- `Scripts\Build Release Matrix.bat`：一次构建全部 4 个发行包（`Win64` / `ARM64` × `Installer` / `Portable`），校验 PE 架构头并生成 `SHA256SUMS.txt` 与 `bin\Publish\RELEASE_NOTES.md`。
- `Installer\Build Installer.bat`：使用 Inno Setup 7 将已发布目录编译为多语言安装包（支持 `--arch x64|arm64`、`--version`、`--input-dir`、`--no-pause`）。

---

## 参与贡献与安全反馈

欢迎提交 Bug 报告、交互建议或 PR。提交前请阅读 [CONTRIBUTING.md](CONTRIBUTING.md)、[行为准则](CODE_OF_CONDUCT.md) 与 [SECURITY.md](SECURITY.md)。

---

## 开源协议

[MIT License](LICENSE.txt)
