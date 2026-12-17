# GW2RangeTool

《植物大战僵尸：花园战争2》（Plants vs. Zombies: Garden Warfare 2）的**命中范围**与**手柄辅助瞄准** Mod 导出器。

> [!WARNING]
> **请勿在官方线上模式使用本工具或它生成的 Mod。**
> 仅供单人模式、私服和好友本地娱乐使用；可能违反游戏规则并带来账号风险，请自行评估。
>
> **Do not use this tool or its generated mods in official online modes.**
> For single-player/private use only. Use at your own risk.

![GW2RangeTool 界面](docs/screenshot.png)

## 这是什么

一个 Windows 桌面程序：设置数值后，一键生成可用的 `.fbmod`。

- **不需要源 Mod**：程序内嵌了生成 Mod 所需的基础 EBX 模板。
- **不需要游戏数据文件**：只需要本机安装的 Frosty Mod Manager 运行时 DLL（写 fbmod 以及 Apply Mod 本来就需要它）。
- **参数可调**：不是固定倍率或固定辅助瞄准数值；每次可以重新生成。
- **可分享**：输出目录可自选，作者字段可改。

## 下载

| 内容 | 下载 |
|---|---|
| 程序压缩包（EXE + 中文 README + 截图） | [GW2RangeTool_v1.0.zip](https://github.com/wangziren2005-dot/GW2RangeTool/releases/latest/download/GW2RangeTool_v1.0.zip) |
| 历史 Mod 压缩包 | [GW2RangeTool_Mods_v1.0.zip](https://github.com/wangziren2005-dot/GW2RangeTool/releases/latest/download/GW2RangeTool_Mods_v1.0.zip) |
| 视频介绍 PPT | [GW2RangeTool_Video_Intro_CN.pptx](https://github.com/wangziren2005-dot/GW2RangeTool/releases/latest/download/GW2RangeTool_Video_Intro_CN.pptx) |
| 全部 Release | [Releases](https://github.com/wangziren2005-dot/GW2RangeTool/releases) |

> Release 成品 EXE 内嵌游戏基础模板，所以可以脱离游戏文件生成 Mod。
> 为了降低游戏原始资源公开发布的版权风险，**源码仓库不包含提取出的 EBX 模板**；从源码构建需要自备 `templates.zip`，见 [BUILDING.md](BUILDING.md)。

## 主要功能

### 1. 命中范围（可玩僵尸 / 植物英雄）

- 分别勾选**僵尸英雄**和**植物英雄**。
- 骨骼胶囊半径 `CapsuleRadius` 按倍率缩放，范围 `×0.10 – ×20.00`，默认 `×3.00`。
- 可选同时放大 `CapsuleLength`（默认关闭）。
- 只修改可玩职业及其变形形态：8 个可玩僵尸职业、8 个可玩植物职业。
- 不修改独立 AI、Boss、特殊模式角色；但如果 AI 复用了同一个碰撞资源，会一起变化。

### 2. 手柄辅助瞄准

- 7 个参数可调：SoftZone、Yaw、Pitch、Threshold、Own、Target、AimingRange。
- 默认值参考 AimAssist4：`0.6 / 2 / 2 / 0.1 / 0.15 / 0.18 / 250`。
- 三个辅助瞄准等级同步写入。
- 「增强吸附盒」默认开启（AimAssist4 同款 StickyBox 配置），可以关闭。
- **只有手柄生效**；键鼠不会触发辅助瞄准。

### 3. 输出与使用

- 输出三类文件：

| 文件 | 内容 |
|---|---|
| `zombie_hero_hitbox_x<倍率>.fbmod` | 僵尸英雄命中体积 |
| `plant_hero_hitbox_x<倍率>.fbmod` | 植物英雄命中体积 |
| `aimassist_custom.fbmod` | 手柄辅助瞄准 |

程序截图中的默认输出目录是桌面 `GW2RangeTool_Output`，可以在界面里修改；会记住上次设置。

## 快速开始

1. 解压 Release 压缩包，运行 `GW2RangeTool.exe`。
2. 自动检测 Frosty 目录，或手动选择包含 `FrostySdk.dll`、`FrostyCore.dll`、`Profiles\PVZ2SDK.dll` 的 Frosty Mod Manager / Editor 目录。
3. 勾选要导出的功能，设置倍率 / 辅助瞄准参数。
4. 选择输出目录，点「导出所选 Mod」。
5. 打开 **Frosty Mod Manager** → **Add Mod(s)** → 选择导出的 `.fbmod` → 勾选 → **Apply Mod(s)** → **Launch**。

## 运行要求

- Windows 10 / 11
- .NET Framework 4.8（Windows 10/11 通常自带）
- 已安装《植物大战僵尸：花园战争2》，游戏版本 407422
- Frosty Toolsuite **1.0.6.3**（至少安装 Frosty Mod Manager）
- 本程序不附带 Frosty 的运行库 DLL，会从本机 Frosty 目录读取。

## 历史 Mod

`mods/` 目录包含本项目之前生成的伤害、范围、辅助瞄准 Mod 以及一些早期实验文件：

- `mods/current/`：当前推荐文件
  - `x2dmg4.fbmod` — 伤害调整当前版
  - `AimAssist4.fbmod` — 辅助瞄准当前版
  - `zombie_hero_hitbox_x3.fbmod` — 僵尸英雄范围 ×3
  - `plant_hero_hitbox_x3.fbmod` — 植物英雄范围 ×3
- `mods/archive/`：旧版本与早期实验版本
- `mods/other/`：其他历史文件（未在本项目中逐一整理说明）

详细说明、冲突提示与文件列表见 [mods/README.md](mods/README.md)。

## 目录结构

```text
src/            C# 源码（WinForms 界面 + Mod 生成核心）
docs/           程序内 README、界面截图、视频介绍 PPT
mods/           current / archive / other 历史 Mod
tools/TestGen.cs 可选的命令行生成测试代码
build.ps1       从源码构建（需要 templates.zip）
BUILDING.md     构建说明
```

## 注意事项

- **不要同时启用修改同一资源的旧 Mod**：例如不要同时启用多个范围 Mod，或把 `AimAssist4.fbmod` 和本工具生成的辅助瞄准 Mod 同时开启。
- `zombie_hitbox_x2.fbmod` 是早期「所有僵尸 ×2」版本，已被 `zombie_hero_hitbox_x3.fbmod` 取代；不建议混用。
- 本工具只生成 `.fbmod`，不会自动安装 Mod，也不会启动游戏。
- 游戏或 Frosty Toolsuite 大版本更新后，内嵌模板可能失效，需要更新。
- 本工具和 Mod 仅供本地娱乐；请勿用于官方线上/排位模式。

## 版权与许可

- 本仓库的代码、文档和发布包由 **WANG** 制作；未声明开源许可证，默认保留权利。第三方使用、修改或再分发前请先通过 GitHub Issues 联系。
- 《植物大战僵尸：花园战争2》及相关游戏资源、商标归 EA / PopCap 所有。本工具与 EA / PopCap 无关联。
- Frosty Toolsuite 归 CadeEvs 及贡献者所有。
- 发布包中的 Mod 与模板修改基于游戏本体资源；请自行确认所在地区和使用场景下的规则。

## 反馈

遇到 Bug 或有建议，欢迎提 [Issue](https://github.com/wangziren2005-dot/GW2RangeTool/issues)。
