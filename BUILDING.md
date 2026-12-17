# 构建说明

## 为什么仓库里没有 `templates.zip`

生成 Mod 时，程序会用到一组从游戏本体提取的基础 EBX 模板。它们让工具可以做到：

- 不需要源 `.fbmod`
- 不需要游戏数据文件
- 离线生成 `.fbmod`

这些模板来自《植物大战僵尸：花园战争2》的游戏资源。为了避免在公开仓库中再分发游戏原始资源，本仓库**不包含**以下内容：

- `templates/` 目录中的提取出的 EBX 文件
- `templates.zip`

**Release 里的成品 EXE 已经内嵌了这些模板**，所以普通用户不需要自己准备模板，也不需要自己编译。

## 需要什么才能构建

- Windows 10 / 11
- .NET Framework 4.8 的 C# 编译器（`%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`）
- Frosty Toolsuite 1.0.6.3（Frosty Mod Manager 或 Frosty Editor）安装目录
- 一份自行准备的 `templates.zip`，放在仓库根目录

## `templates.zip` 的格式

`templates.zip` 根目录包含 `index.txt` 和对应的 EBX 文件。`index.txt` 每行格式为：

```text
category|assetName|fileName
```

`category` 取值：

| category | 内容 |
|---|---|
| `zombie_hero` | 可玩僵尸英雄的骨骼碰撞资源（SkeletonCollisionData） |
| `plant_hero` | 可玩植物英雄的骨骼碰撞资源（SkeletonCollisionData） |
| `aimassist` | `DefaultSoldierAimAssistData` 与三个瞄准控制器 |
| `aimassist_enhanced` | 带 AimAssist4 同款增强吸附盒参数的默认辅助瞄准数据 |

仓库里提供了 [docs/templates_index.example.txt](docs/templates_index.example.txt)，列出了本版本使用的 32 个基础资源和 1 个增强模板的文件名与资源路径，可作为自行提取模板时的清单。

> `templates.zip` 的 EBX 数据需要用 Frosty Editor 从你自己合法拥有的游戏副本中提取；本仓库不提供提取出的资源文件。

## 编译

在仓库根目录运行：

```powershell
.\build.ps1 -FrostyDir "D:\frosty\FrostyModManager"
```

如果不传 `-FrostyDir`，脚本会检查环境变量 `FROSTY_DIR` 和几个常见路径。

脚本会：

1. 检查 Frosty 运行时 DLL 和 `templates.zip`。
2. 用 `csc.exe` 编译 `src\*.cs`。
3. 把 `templates.zip` 作为嵌入资源写入 EXE。
4. 复制程序内 README 和截图到 `dist\`。
5. 生成 `dist\GW2RangeTool_v1.0.zip`。

输出：

```text
dist\GW2RangeTool.exe
dist\GW2RangeTool_v1.0.zip
```

## 可选的开发测试

`tools/TestGen.cs` 是生成核心的命令行测试代码，使用真实的 Frosty DLL 和 `templates.zip` 生成三种 Mod，可用于验证本地环境。它不包含在正式发布包中，也不是构建脚本的必需部分。

## 已知限制

- 程序按游戏版本 407422 / Frosty 1.0.6.3 构建；游戏或 Frosty 更新后模板与类型可能变化。
- 程序运行时依赖本机 Frosty 安装目录中的 DLL；这些 DLL 不随仓库分发。
- C# 源码使用 Windows 中文字符串；编译器参数需要 `/codepage:65001`，`build.ps1` 已设置。
