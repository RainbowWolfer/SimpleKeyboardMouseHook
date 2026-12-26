---
name: update-rules-skills
description: >-
  更新 KeyboardMouseHook 项目规则（AGENTS.md）与项目级技能（.agents/skills/）的专用入口。
  当用户要求修改项目规则、更新项目 skill、添加新约束或根据反例强化规范时使用。
---

# 更新项目 Rules & Skills（KeyboardMouseHook）

本 skill 是维护本项目 AI 行为约束与项目级技能的统一入口。

## 写法原则

1. **写在本职里**：项目核心硬约束写入根目录 `AGENTS.md`（保持精简、远离 24KB 上限）；多步专项流程放在 `.agents/skills/<name>/SKILL.md`。
2. **贴合真实技术栈**：只描述本项目实际使用的技术栈（`.NET 10` 零第三方依赖纯原生 WPF + Win32 钩子/托盘 + Inno Setup 7），不要引入未使用的框架约定（如 Autofac、`RW.Common`、`RW.Icons`、DevExpress、HandyControl）。
3. **跨项目通用能力归全局**：与所有 RW 项目通用的技能（如 `maintain-inno-installer`、`wpf-mcp-setup`、`debug-wpf-performance`、`reference-timer`、`reference-wpf-parent-walk`、`write-commit-message`）归本机全局托管，不复制回项目内。
4. **先对齐再修改**：涉及规则结构调整或新增约束时，先说明修改范围再落地。

---

## 当前项目资产清单

- **核心规则**：根目录 `AGENTS.md`、`.editorconfig`
- **项目级 Skills（`.agents/skills/`）**：
  - `review-rules`（仅显式要求触发）：对照 `AGENTS.md` 与 `.editorconfig` 做代码合规审查
  - `update-rules-skills`（本 skill）：维护本项目 `AGENTS.md` 与 `.agents/skills/`

---

## 修改与校验流程

1. 修改前检查 `AGENTS.md` 与 `.agents/skills/` 避免重复定义。
2. `.agents/skills/<name>/SKILL.md` 与 `AGENTS.md` 统一采用 **UTF-8 无 BOM + CRLF**；frontmatter 仅保留 `name` 与 `description`，不写 Cursor 专属禁用字段。
3. 如涉及代码示例或构建命令，运行对应命令核验无误后向用户汇报变更清单。
