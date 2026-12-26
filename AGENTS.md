# KeyboardMouseHook — 项目开发约定（Gemini / Antigravity）

> **当前阶段：** 本地开发
> 合法值（仅改上一行）：`本地开发` | `交付` | `后续维护`。`本地开发` 允许大胆重构与清理无用代码；`交付` / `后续维护` 默认稳态修 bug，除非用户明确要求大改。

本文件为 `KeyboardMouseHook` 最高优先级编码与架构速查。需要规则自检或调整规则时，按需调用 `.agents/skills/` 中的对应 Skill 及本机全局 Skill。

---

## 1. 技术栈与目录结构

- **定位**：零第三方 NuGet 依赖的轻量原生 Windows WPF 系统托盘工具，通过 Win32 低级键盘钩子（`WH_KEYBOARD_LL`）与 `SendInput` 实现键盘模拟鼠标移动（`WASD` 平滑加减速 + `Ctrl + WASD` 精调）、滚轮滚动（`Shift + WASD`）、左/右/中键（`Space` / `Ctrl + Space` / `Shift + Space`）、侧键（`Q / E`）与全局热键启停（`Alt + F3`）。
- **技术栈**：`.NET 10.0-windows` 纯原生 WPF + Win32 P/Invoke + 内置 `System.Text.Json`（**零第三方 NuGet 包**，无 DI 容器 / 无 `RW.Base.WPF` / 无 `RW.Common` / 无 `RW.Icons` / 无 HandyControl / 无 DevExpress）。
- **目录**：
  - `SimpleKeyboardMouseHook.slnx`：唯一解决方案文件。
  - `KeyboardMouseHook/`：主程序工程（`SimpleKeyboardMouseHook.csproj`）：
    - `App.xaml(.cs)`：全局暗色共享样式、单实例互斥与提权交接、托盘菜单与状态反馈协调。
    - `Core/NativeMethods.cs`：Win32 P/Invoke（`SendInput`、`WH_KEYBOARD_LL`、`Shell_NotifyIcon`、DWM 深色标题栏、`CreateIconIndirect`）。
    - `Core/KeyboardMouseEngine.cs`：按需启停高帧率循环、加减速与精调算法、修饰键分流、防卡键校准与异步钩子回调。
    - `Localization/Loc.cs`：零依赖中英双语本地化引擎（`system` / `en` / `zh-CN` 热切换）。
    - `Models/AppSettings.cs`：`%LocalAppData%\RainbowWolfer\SimpleKeyboardMouseHook\settings.json` 持久化与开机自启助手。
    - `TrayIcon.cs`：双态原生托盘图标（激活全彩 / 待机灰化）与 `TaskbarCreated` 自动重建。
    - `Views/StatusHudWindow.xaml(.cs)`：无焦点点击穿透状态胶囊 HUD。
    - `Views/SettingsDialog.xaml(.cs)`：速度/滚轮/语言/反馈/开机自启设置窗口。
    - `AboutDialog.xaml(.cs)`：关于与快捷键速查窗口。
  - `SimpleKeyboardMouseHook.Tests/`：基于单包 `MSTest` 的单元测试工程（覆盖移动物理、修饰键分流、拖拽锁定、自然滚动、拦截键保护、Win32 ABI 与双语字典对称性）。
  - `Installer/`：Inno Setup 7 双架构（`Win64` / `ARM64`）安装与高 DPI / 深色模式 / 静默安全卸载脚本（`SimpleKeyboardMouseHook.iss`、`CodeDependencies.iss`、`UninstallEx.iss`、`UninstallEx_Languages.iss`、`Build Installer.bat`），在线按需拉取 `.NET 10 Desktop Runtime`。
  - `Scripts/`：4 包发布矩阵脚本（`Build Release Matrix.ps1` / `.bat`），输出双架构 `Installer.exe` 与自包含单文件 `Portable.exe`、`SHA256SUMS.txt` 及 `RELEASE_NOTES.md`。
  - `docs/`：暗色桌面风中英双语 GitHub Pages 静态官网。

---

## 2. 编码与架构硬约束

### C# 与编辑器规范（对齐 `.editorconfig`）
- **Tab 缩进（宽度 4）+ CRLF + UTF-8 无 BOM**、文件级 `namespace`、不加冗余 `this.`。
- **K&R 同行左花括号**（`csharp_new_line_before_open_brace = none`）：类、方法、控制流的 `{` 均在同一行末尾。
- **禁止使用 `var`**：局部变量一律显式声明类型（配合目标类型 `new(...)` 与集合表达式 `[]`）。
- null 判断使用 `is null` / `is not null`；`catch (Exception ex)` 中记录或处理前先写 `Debug.WriteLine(ex);`。
- 禁止使用未包装的 `if`/`else`/`for` 无花括号单行语句。
- 保持**极简依赖原则**（能用 .NET BCL / Win32 原生解决的不引入第三方包），编译与发布保持 **0 Warnings, 0 Errors**。

### WPF、系统托盘与 Win32 钩子红线
- **偶数字号阶梯**：所有 XAML / 代码字号（`FontSize`）统一采用正偶整数（`10 / 12 / 14 / 16 / 18...`），严禁出现奇数或 `.5` 小数字号。
- **单实例与资源释放**：保持全局 `Mutex` 单实例约束；应用退出（`OnExit`）时必须停止定时器、调用 `TrayIcon.Dispose()`（`NIM_DELETE` + `DestroyIcon` + 释放消息窗口）并卸载钩子（`UnhookWindowsHookEx`）。
- **低级键盘钩子性能与安全**：`WH_KEYBOARD_LL` 回调运行在消息循环关键路径上，禁止在回调内做耗时 IO、阻塞弹窗或长时间锁等待；委托实例必须由字段强引用防止被 GC 回收。
- **跨线程回 UI**：非 UI 线程回主线程更新界面必须用 `Dispatcher.CheckAccess()` + `_ = Dispatcher.BeginInvoke(...)`，禁止无条件同步 `Dispatcher.Invoke`。
- **安全父节点遍历**：从 `OriginalSource` / `FocusedElement` / `DirectlyOver` 向上查找父控件时必须兼容 `ContentElement`（`LogicalTreeHelper.GetParent` 回退），禁止对非 `Visual` 直接调用 `VisualTreeHelper.GetParent`。
- **构建与打包**：运行 `Scripts\Build Release Matrix.ps1` 一次性构建 4 包发布矩阵，或通过 `dotnet publish KeyboardMouseHook\SimpleKeyboardMouseHook.csproj -c Release -r win-x64 --no-self-contained -o KeyboardMouseHook\bin\Publish\win-x64`（或 `win-arm64`）后运行 `Installer\Build Installer.bat --no-pause --arch x64`（或 `arm64`）。
