# Security Policy

## Supported Versions

Only the latest release of **Simple Keyboard Mouse Hook** receives security updates and bug fixes. Please run the latest version from [GitHub Releases](https://github.com/RainbowWolfer/SimpleKeyboardMouseHook/releases/latest).

| Version | Supported |
| --- | --- |
| Latest Release | :white_check_mark: |
| Older Releases | :x: |

## Privacy & Local Behavior

- **100% Offline**: Simple Keyboard Mouse Hook makes zero network requests, collects zero telemetry and never logs or transmits keystrokes.
- **Why a Keyboard Hook Is Used**: The app installs a Win32 low-level keyboard hook (`WH_KEYBOARD_LL`) solely in memory to detect the `Alt + F3` toggle and translate `WASD` / `Space` / `Q` / `E` into local mouse actions while active.
- **Local Configuration**: Preferences are stored locally in `%LOCALAPPDATA%\RainbowWolfer\SimpleKeyboardMouseHook\settings.json`.

## Reporting a Vulnerability

If you discover a security issue, **please do not open a public GitHub issue**. Report it privately via GitHub's [Private Vulnerability Reporting](https://github.com/RainbowWolfer/SimpleKeyboardMouseHook/security/advisories/new) or contact **@RainbowWolfer** directly.
