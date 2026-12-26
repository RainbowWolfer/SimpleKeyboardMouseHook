# Contributing to Simple Keyboard Mouse Hook

Thank you for your interest in contributing to **Simple Keyboard Mouse Hook**!

> **Project Philosophy**: Simple Keyboard Mouse Hook is a minimal, zero-dependency Windows system tray tool built on `.NET 10` WPF and Win32 APIs. Bug fixes, multi-DPI / multi-monitor edge cases, UX refinements and translations are very welcome. Please keep the zero-third-party-package baseline intact unless discussed in an issue first.

## Development Environment

- **OS**: Windows 10 (19041+) or Windows 11 (`x64` or `ARM64`)
- **SDK**: [.NET 10 SDK](https://dotnet.microsoft.com/download)
- **Optional (Installer)**: [Inno Setup 7](https://jrsoftware.org/isinfo.php)

## Code Style & Quality Gates

Please follow the rules enforced by `.editorconfig` and `AGENTS.md`:

1. **Indentation & Encoding**: **Tabs** (width 4), **CRLF**, and **UTF-8 without BOM** across `.cs`, `.xaml`, and `.iss` files.
2. **Braces & Namespaces**: **K&R same-line opening braces** (`csharp_new_line_before_open_brace = none`) and file-scoped namespaces.
3. **Explicit Types**: Use explicit local variable types instead of `var`, paired with target-typed `new(...)` and collection expressions `[]`.
4. **Hook Safety**: Keep `WH_KEYBOARD_LL` callbacks minimal and non-blocking; never perform synchronous UI mutations or IO inside the hook callback.
5. **Even FontSize Scale**: Use positive even integer font sizes (`10 / 12 / 14 / 16 / 18 / 20`).
6. **Zero Warnings Gate**: Every change must build cleanly with `dotnet build SimpleKeyboardMouseHook.slnx -c Release -warnaserror`.

## Pull Request Workflow

1. Fork and clone the repository.
2. Create a branch from `master`:
   ```bash
   git checkout -b fix/your-topic
   ```
3. Verify your build:
   ```powershell
   dotnet build SimpleKeyboardMouseHook.slnx -c Release -warnaserror
   ```
4. Open a Pull Request targeting `master` and fill out the PR template.

## Code of Conduct

Please review our [Code of Conduct](CODE_OF_CONDUCT.md) before participating.
