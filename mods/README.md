# 历史 Mod

这个目录整理了本项目之前生成的 Mod。所有文件都验证为有效 FBMod，目标游戏版本为 **407422**。

> **仅供单人、私服、好友本地娱乐使用，请勿用于官方线上模式。**
> 这些 Mod 是历史产物；使用前请确认游戏 / Frosty Toolsuite 版本与 `Rules` 一致，并避免多个 Mod 修改同一资源。

## `current/` — 当前推荐文件

| 文件 | 说明 |
|---|---|
| `x2dmg4.fbmod` | 当前伤害调整版（6 把武器；取代 `x2dmg` / `x2dmg2` / `x2dmg3`） |
| `AimAssist4.fbmod` | 当前手柄辅助瞄准增强版；本工具辅助瞄准默认值即参考此文件 |
| `zombie_hero_hitbox_x3.fbmod` | 可玩僵尸英雄及形态的骨骼胶囊半径 ×3 |
| `plant_hero_hitbox_x3.fbmod` | 可玩植物英雄及形态的骨骼胶囊半径 ×3 |

## `archive/` — 旧版本

| 文件 | 说明 |
|---|---|
| `x2dmg.fbmod` | 早期伤害调整版 |
| `x2dmg2.fbmod` | 早期伤害调整版 |
| `x2dmg3.fbmod` | 早期伤害调整版 |
| `AimAssist.fbmod` | 早期辅助瞄准 |
| `aim2.fbmod` | 早期辅助瞄准 |
| `AimAssist3.fbmod` | 早期辅助瞄准 |
| `zombie_hitbox_x2.fbmod` | 早期「所有僵尸 ×2」范围版；已被英雄专用 ×3 版本取代，不建议混用 |

这些文件主要用于留档 / 对比，通常应优先使用 `current/` 中的版本。

## `other/` — 其他历史文件

| 文件 | 内部标题 |
|---|---|
| `sun.fbmod` | `sun`（向日葵相关变体，早期文件） |
| `sanbing.fbmod` | `sb` |
| `fljq.fbmod` | `fljq` |
| `jpjq.fbmod` | `jbjq` |
| `jzjq.fbmod` | `jzjq` |

这些是更早期的其他改动文件，本项目未逐一整理功能说明；请只在确认其用途和兼容性后使用。

## 冲突提示

- 不要同时启用修改同一资源的多个 Mod。
- 不要同时启用 `zombie_hitbox_x2.fbmod` 和 `zombie_hero_hitbox_x3.fbmod` / `plant_hero_hitbox_x3.fbmod`。
- 不要同时启用 `AimAssist4.fbmod` 和本工具生成的 `aimassist_custom.fbmod`。
- 辅助瞄准仅对手柄生效。
- 旧版本文件可能包含旧数值；当前数值以 `current/` 为准。
