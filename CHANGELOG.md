# Changelog

All notable changes to **Simple Keyboard Mouse Hook** will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.1.0] - 2026-12-26

### Added
- **Zero third-party NuGet dependencies**: replaced `RW.Common`, `RW.Common.WPF` and `Costura.Fody` with native Win32 `Shell_NotifyIcon` (`TrayIcon`) and pure `.NET 10` WPF.
- **Smooth cursor physics**: on-demand movement loop (0% idle CPU while paused), real delta-time integration, sub-pixel accumulator, diagonal normalization, smooth acceleration curve and `Ctrl + WASD` fine-precision mode.
- **More mouse actions**: added `Shift + Space` middle click and configurable `Q / E` browser Back / Forward side buttons.
- **Visual and audio status feedback**: dual-state system tray icon (green active badge / dimmed paused icon), left-click tray toggle, optional short chime and non-activating click-through bottom HUD pill.
- **Settings dialog & local persistence**: configurable base speed, max speed, fine speed, scroll interval, keyboard blocking, side buttons, chime, HUD pill and Start with Windows (`%LOCALAPPDATA%\RainbowWolfer\SimpleKeyboardMouseHook\settings.json`).
- **Administrator restart**: added `Restart as Administrator` tray menu action with smooth mutex handoff (`--elevate`) for controlling elevated windows.
- **Upgraded About dialog**: unified dark theme with DWM dark titlebar, dynamic version badge and full shortcut reference card.
- **Native Win64 & ARM64 release pipeline**: 4-package Inno Setup 7 + single-file portable matrix with high-DPI / dark-mode / silent-safe uninstaller and GitHub Actions CI, Release and Pages workflows.

### Fixed
- Fixed `Ctrl + Space` accidentally firing a left mouse down event before triggering right click.
- Switched click and wheel simulation from legacy `mouse_event` to Win32 `SendInput`, moved `Alt + F3` UI toggle out of the low-level hook callback via `Dispatcher.BeginInvoke`, and added `SessionSwitch` reset on screen lock.
- Fixed stuck/missing release states when deactivating mid-drag by automatically releasing held mouse buttons.

## [1.0.5] - 2026-01-22

### Changed
- Unified solution and installer naming under `SimpleKeyboardMouseHook`.
- Updated About dialog, README and license metadata.

## [1.0.4] - 2026-01-22

### Changed
- Migrated initial installer script to Inno Setup and removed legacy demo projects.

## [1.0.2] - 2025-11-03

### Added
- Initial public release with `WASD` cursor movement, `Shift + WASD` scrolling, `Space` left click, `Ctrl + Space` right click and `Alt + F3` global toggle.
