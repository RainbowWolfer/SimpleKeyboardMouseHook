<div align="center">

<img src="KeyboardMouseHook/AppIcon.png" alt="Simple Keyboard Mouse Hook Logo" width="104" height="104" />

# Simple Keyboard Mouse Hook

**Control your Windows mouse cursor, clicks and scroll wheel from the keyboard.**

*A lightweight, zero-dependency .NET 10 WPF system tray utility with smooth acceleration, fine precision mode and dual-state tray feedback.*

English | [简体中文](README_zh.md)

[![CI](https://github.com/RainbowWolfer/SimpleKeyboardMouseHook/actions/workflows/ci.yml/badge.svg)](https://github.com/RainbowWolfer/SimpleKeyboardMouseHook/actions/workflows/ci.yml)
[![Latest Release](https://img.shields.io/github/v/release/RainbowWolfer/SimpleKeyboardMouseHook?include_prereleases&style=flat-square)](https://github.com/RainbowWolfer/SimpleKeyboardMouseHook/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/RainbowWolfer/SimpleKeyboardMouseHook/total?style=flat-square)](https://github.com/RainbowWolfer/SimpleKeyboardMouseHook/releases)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20(x64%20%7C%20ARM64)-0078D6?style=flat-square&logo=windows)](https://github.com/RainbowWolfer/SimpleKeyboardMouseHook/releases)
[![.NET](https://img.shields.io/badge/.NET-10.0%20WPF-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/github/license/RainbowWolfer/SimpleKeyboardMouseHook?style=flat-square)](LICENSE.txt)

[Website](https://rainbowwolfer.github.io/SimpleKeyboardMouseHook/) · [Download](https://github.com/RainbowWolfer/SimpleKeyboardMouseHook/releases/latest) · [Report a Bug](https://github.com/RainbowWolfer/SimpleKeyboardMouseHook/issues/new?template=bug_report.yml) · [Request a Feature](https://github.com/RainbowWolfer/SimpleKeyboardMouseHook/issues/new?template=feature_request.yml) · [Changelog](CHANGELOG.md)

</div>

---

## Preview

<p align="center">
  <img src="docs/images/about.png" alt="About dialog with shortcut reference card" width="460" />
  <img src="docs/images/settings.png" alt="Settings dialog for cursor speed, scroll interval, language and feedback options" width="440" />
  <br />
  <sub><b>Shortcut reference and real-time settings</b>: tune speed curves, scroll interval, natural scrolling, drag lock, side buttons, UI language, chime and status pill.</sub>
</p>

<p align="center">
  <img src="docs/images/context-menu.png" alt="Modern dark rounded system tray context menu" width="236" />
  &nbsp;&nbsp;
  <img src="docs/images/hud.png" alt="Non-activating bottom status pill showing Mouse Mode ON" width="265" />
  <br />
  <sub><b>Modern dark tray menu and unobtrusive HUD</b>: rounded dark context menu, non-activating click-through status pill and dual-state tray icon (full color when active, dimmed when paused).</sub>
</p>

---

## Shortcuts

| Shortcut | Action |
| --- | --- |
| `Alt + F3` | Toggle active / paused mode (or left-click the tray icon) |
| `W / A / S / D` | Move cursor with smooth acceleration |
| `Ctrl + W / A / S / D` | Fine slow-speed pixel movement |
| `Shift + W / A / S / D` | Vertical and horizontal scroll wheel |
| `Space` | Left click (hold to drag) |
| `Ctrl + Space` | Right click |
| `Shift + Space` | Middle click |
| `F` | Toggle left-button drag lock (configurable) |
| `Q / E` | Browser Back / Forward side buttons (configurable) |

---

## Features

- **Zero idle CPU usage**: the movement loop stops completely while paused and only runs while mouse mode is active.
- **Smooth acceleration and fine precision**: starts at a controllable base speed for small targets, accelerates smoothly on sustained hold with normalized diagonal velocity, and drops to fine precision speed whenever `Ctrl` is held.
- **Clean modifier routing**: `Ctrl + Space` sends right click and `Shift + Space` sends middle click without triggering accidental left clicks; all click and wheel events use modern Win32 `SendInput`.
- **Dual-state tray icon, dark menu and non-activating HUD**: displays the full-color icon while active and dims when paused, paired with a modern rounded dark tray menu, optional short chime and click-through bottom pill without stealing focus.
- **Zero third-party NuGet dependencies & bilingual UI**: built purely on .NET 10 WPF and Win32 P/Invoke, with instant **English / 简体中文** hot-switching, optional natural scrolling and local JSON settings under `%LOCALAPPDATA%\RainbowWolfer\SimpleKeyboardMouseHook\settings.json`.
- **Practical desktop details**: optional start with Windows, `Restart as Administrator` menu entry for controlling elevated windows, Explorer crash recovery (`TaskbarCreated`), and automatic state reset on screen lock.

---

## Download

### Requirements
- Windows 10 (version 19041 or later) or Windows 11, on **x64** or **ARM64**.

### Which file?
Every [release](https://github.com/RainbowWolfer/SimpleKeyboardMouseHook/releases/latest) includes 4 executables:

1. **x64 or ARM64?** Most PCs are x64 (`Win64`). Pick `ARM64` for Snapdragon laptops and tablets such as Surface Pro.
2. **Installer or Portable?**
   - **Installer** is a small framework-dependent setup. If the [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) is missing, it downloads and installs it automatically, installs to `C:\Program Files\RainbowWolfer\SimpleKeyboardMouseHook\`, and creates Start Menu shortcuts.
   - **Portable** is a self-contained single-file `.exe` with the .NET 10 runtime bundled inside. No installation or admin rights required.

| File | Package |
| --- | --- |
| `SimpleKeyboardMouseHook_V*_Win64_Installer.exe` | x64 installer, framework-dependent (**recommended for most PCs**) |
| `SimpleKeyboardMouseHook_V*_Win64_Portable.exe` | x64 single-file portable `.exe`, self-contained |
| `SimpleKeyboardMouseHook_V*_ARM64_Installer.exe` | ARM64 installer, framework-dependent (**recommended for Snapdragon / Surface Pro**) |
| `SimpleKeyboardMouseHook_V*_ARM64_Portable.exe` | ARM64 single-file portable `.exe`, self-contained |

> [!NOTE]
> **Windows SmartScreen**: Simple Keyboard Mouse Hook is not signed with a paid commercial code-signing certificate, so Windows may show *"Windows protected your PC"* on first launch. Click **More info → Run anyway**. Every release binary is built directly by GitHub Actions from the public source code, and `SHA256SUMS.txt` lets you verify the file hash.

---

## About This Project

- **Why build it**: Sometimes a laptop trackpad is awkward, a mouse is out of reach, or you just want quick one-handed cursor control from the keyboard without installing a heavy macro suite.
- **A personal project**: Built for daily personal use on Windows desktops and laptops and shared openly under the MIT license.
- **How it is developed**: Started by hand and modernized to `.NET 10` with zero external dependencies using AI coding assistance alongside manual architecture direction, strict `.editorconfig` formatting rules and a zero-warning compiler gate. *(The app itself is 100% offline with zero telemetry and zero network requests.)*

---

## Building from Source

### Prerequisites
- Windows 10 (19041+) or Windows 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Optional, for installers: [Inno Setup 7](https://jrsoftware.org/isinfo.php)

### Build & Package

```powershell
git clone https://github.com/RainbowWolfer/SimpleKeyboardMouseHook.git
cd SimpleKeyboardMouseHook

dotnet build SimpleKeyboardMouseHook.slnx -c Release -warnaserror
dotnet test SimpleKeyboardMouseHook.slnx -c Release
```

- `Scripts\Build Release Matrix.bat`: builds all 4 release packages (`Win64` / `ARM64` × `Installer` / `Portable`), checks PE headers and generates `SHA256SUMS.txt` and `bin\Publish\RELEASE_NOTES.md`.
- `Installer\Build Installer.bat`: compiles the Inno Setup 7 installer from a published output folder (`--arch x64|arm64`, `--version`, `--input-dir`, `--no-pause`).

---

## Contributing & Security

Bug reports, UX ideas and pull requests are welcome. Please read [CONTRIBUTING.md](CONTRIBUTING.md), the [Code of Conduct](CODE_OF_CONDUCT.md) and [SECURITY.md](SECURITY.md) first.

---

## License

[MIT License](LICENSE.txt)
