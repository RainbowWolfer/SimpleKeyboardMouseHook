---
name: review-rules
description: >-
  仅在用户明确点名或要求审查代码合规性时加载。对照本项目根目录 AGENTS.md 与 .editorconfig 检查代码合规性，
  列出违规项并提供修复建议。触发词：review-rules、规则检查、合规审查、检查 rules、违反规则。
---

# 代码规则合规审查（KeyboardMouseHook）

对照项目根目录 `AGENTS.md` 与 `.editorconfig` 中的约束，逐条检查用户指定的代码，输出违规清单与修复建议。

---

## 执行流程

### Step 1 — 加载规则

读取仓库根目录 `AGENTS.md` 与 `.editorconfig`。若当前会话已在上下文中，直接引用。

### Step 2 — 确认审查目标

明确待检查的代码文件、代码块或当前变更；目标不明确时先向用户确认。

### Step 3 — 逐维检查

| 维度 | 核心检查要点 |
|------|--------------|
| C# 语法与格式 | K&R 同行左花括号、Tab 缩进（宽度 4）+ CRLF、禁用 `var`、文件级 `namespace`、不加冗余 `this.`、null 使用 `is null` / `is not null`、`catch (Exception ex)` 先写 `Debug.WriteLine(ex);`、集合初始化优先 `[]`、控制流保留花括号 |
| WPF 与界面 | 偶数字号阶梯（禁奇数字号与 `.5` 小数字号）、从 `OriginalSource` 向上遍历兼容 `ContentElement`、跨线程回 UI 使用 `Dispatcher.CheckAccess()` + `_ = Dispatcher.BeginInvoke(...)` |
| 钩子与托盘生命周期 | `LowLevelKeyboardProc` 委托由字段持久引用防 GC、`OnExit` 正确释放 `TrayIcon` / 停止定时器 / 调用 `UnhookWindowsHookEx`、钩子回调无阻塞操作、单实例 `Mutex` 完好 |
| 构建与依赖 | 保持 `0 Warnings, 0 Errors`、坚持零第三方包 / 极简依赖定位 |

### Step 4 — 输出报告

按严重度（🔴 高 / 🟡 中 / 🟢 低）以表格列出位置、问题与具体修复代码（before / after）。

### Step 5 — 询问后修复与验证

1. 仅在用户确认后执行自动修复；纯格式与语法规范可直接修，涉及运行时行为变化时先给出方案确认。
2. 修复 C# 文件后运行 `dotnet build SimpleKeyboardMouseHook.slnx -c Release -warnaserror` 验证 0 警告 0 错误。
