=========================================================
《植物大战僵尸：花园战争2》范围 & 手柄辅助瞄准导出器
版本：1.0
适用游戏版本：407422
适用 Frosty Toolsuite：1.0.6.3
GitHub 项目：https://github.com/wangziren2005-dot/GW2RangeTool
=========================================================

本程序用于生成《植物大战僵尸：花园战争2》(PvZ Garden Warfare 2) 的本地 Mod（.fbmod）：
  1. 可玩僵尸英雄 / 植物英雄的骨骼胶囊半径倍率 Mod
  2. 手柄辅助瞄准 Mod（可调节各项参数）

程序内嵌了基础 EBX 资源模板，导出时不需要已有的源 .fbmod，也不需要游戏数据文件。
它只需要本机已安装的 Frosty Mod Manager（或 Frosty Editor）的运行时 DLL。


---------------------------------------------------------
一、运行要求
---------------------------------------------------------
- Windows 10 / 11
- 已安装 .NET Framework 4.8（Windows 10/11 通常自带）
- 已安装《植物大战僵尸：花园战争2》
- 已安装 Frosty Toolsuite 1.0.6.3（至少安装 Frosty Mod Manager）
  本程序不附带 Frosty 的 DLL。它会在导出时读取本机 Frosty 安装目录中的：
    FrostySdk.dll
    FrostyCore.dll
    Profiles\PVZ2SDK.dll
  以及同目录/ThirdParty/Profiles 下的依赖文件。
- 要使用导出的 .fbmod，本机本来也需要 Frosty Mod Manager 来 Apply Mod。

首次运行时如果 Windows 提示“未知发布者”，请选择“更多信息”→“仍要运行”。


---------------------------------------------------------
二、快速使用
---------------------------------------------------------
1. 把本压缩包解压到任意目录。
2. 运行 GW2RangeTool.exe。
3. 程序会自动查找 Frosty Mod Manager 目录；如果没找到，点“选择...”，选中 FrostyModManager 或 FrostyEditor 的安装目录。
   目录中应包含 FrostySdk.dll、FrostyCore.dll、Profiles\PVZ2SDK.dll。
4. 设置“命中体积”倍率和“手柄辅助瞄准”参数。
5. 选择输出目录。
6. 点“导出所选 Mod”。
7. 打开 Frosty Mod Manager：
   Add Mod(s) → 选择导出的 .fbmod → 勾选要用的 Mod → Apply Mod(s) → Launch。
8. 进游戏测试。

导出的文件：
  zombie_hero_hitbox_x<倍率>.fbmod   僵尸英雄命中体积
  plant_hero_hitbox_x<倍率>.fbmod    植物英雄命中体积
  aimassist_custom.fbmod             手柄辅助瞄准（自定义）
如果输出目录里有同名文件会被覆盖。


---------------------------------------------------------
三、命中体积 Mod 说明
---------------------------------------------------------
- 修改的是角色骨骼碰撞数据中的 CapsuleRadius（胶囊半径），按设置倍率放大/缩小。
- 可选“同时放大 CapsuleLength（胶囊长度）”，默认关闭。
- 僵尸英雄范围包含 8 个可玩僵尸职业及其形态：
  士兵、工程师、科学家、全明星、海盗、小鬼、超级大脑、Hover Goat-3000。
  包括：小鬼机甲形态、海盗桶/炮形态、工程师炮台形态等。
- 植物英雄范围包含 8 个可玩植物职业及其形态：
  豌豆射手、向日葵、大嘴花、仙人掌、玫瑰、香橼、玉米、火炬木。
  包括：Citron 球形态、Torchwood 护盾形态等。
- 不修改独立 AI、Boss、特殊模式角色资源（例如 Browncoat、Gargantuar、Zomboss、Laser Goat 等）。
- 如果某个 AI 僵尸/植物复用了同一个可玩职业的骨骼碰撞资源，它的判定也会一起变化。
- 修改的是“角色的受击判定体积”，不是子弹的飞行距离，也不是辅助瞄准的吸附范围。
- 如果同时勾选僵尸英雄和植物英雄，双方受击判定都会变化；只想更容易命中僵尸，就只勾选僵尸英雄。
- 生成僵尸英雄 Mod 后，不要同时启用旧的 zombie_hitbox_x2.fbmod 等改变同一资源的旧 Mod，否则可能冲突。


---------------------------------------------------------
四、手柄辅助瞄准 Mod 说明
---------------------------------------------------------
- 只对手柄生效；键鼠不触发。
- 可调参数：
    SoftZone   吸附范围（AttractSoftZone）
    Yaw        水平吸附力度（AttractYawStrength）
    Pitch      垂直吸附力度（AttractPitchStrength）
    Threshold  触发门槛（AttractStartInputThreshold）
    Own        自身移动影响（AttractOwnSpeedInfluence）
    Target     目标预判（AttractTargetSpeedInfluence）
    AimingRange 瞄准距离（三份瞄准控制器同步修改）
- 默认值取自 AimAssist4：
    SoftZone=0.6, Yaw=2, Pitch=2, Threshold=0.1,
    Own=0.15, Target=0.18, AimingRange=250
- “增强吸附盒（AimAssist4 同款）”默认开启：
    使用 AimAssist4 的 StickyBoxScale / StickyDistanceScale 配置；
    取消勾选则使用游戏原版吸附盒数值。
- 这些数值会同步写入三个辅助瞄准等级。
- 如果 Mod Manager 里已经启用了 AimAssist4.fbmod，请只保留一个辅助瞄准 Mod；
  本程序和 AimAssist4.fbmod 修改的是同一组辅助瞄准资源，同时启用会冲突。
- 修改后的辅助瞄准仍然需要进入游戏后在控制设置里开启。


---------------------------------------------------------
五、常见问题
---------------------------------------------------------
Q：提示找不到 Frosty 或无法加载 DLL？
A：确认选择的是包含 FrostySdk.dll、FrostyCore.dll、Profiles\PVZ2SDK.dll 的目录；
   确认 Frosty Toolsuite 版本为 1.0.6.3，且这些 DLL 的版本与程序编译版本一致。

Q：导出成功，但游戏里没有效果？
A：确认 Mod Manager 中已勾选新导出的 .fbmod，点了 Apply Mod(s)，然后重新 Launch 游戏；
   确认没有同时启用修改同一资源的旧 Mod。

Q：为什么 Mod 标题是英文的？
A：Frosty 的 Mod 元数据会使用 Windows 系统代码页编码字符串。固定使用英文标题可以避免
   在中文/英文/其它语言系统之间分享时出现乱码。界面和说明仍然是中文。

Q：可以只导出其中一种吗？
A：可以。主界面上有三个勾选框：僵尸英雄、植物英雄、手柄辅助瞄准，取消勾选就不会生成对应文件。

Q：输出目录里已经有同名文件怎么办？
A：会直接覆盖同名 fbmod。需要保留旧版本时，请先改倍率或把旧文件改名。

设置保存位置：默认保存到 %AppData%\GW2RangeTool\settings.ini；如果该位置不可写，
会在程序同目录保存 GW2RangeTool.settings.ini。


---------------------------------------------------------
六、免责声明 / 分享
---------------------------------------------------------
- 本程序只导出本地 .fbmod 文件，不会自动安装 Mod，也不会修改游戏安装目录。
- 仅供单人、好友私服和本地娱乐使用；在官方联机模式使用修改内容可能有风险。
- 程序使用了本机 Frosty Toolsuite 的库来读写 EBX / 写入 .fbmod。
  Frosty Toolsuite 归原作者 CadeEvs 及贡献者所有。
- 本程序由 WANG 制作，可自由分享给朋友；转载请注明来源。
- 如果游戏或 Frosty Toolsuite 更新导致模板不兼容，本版本可能需要更新。

界面预览见同目录截图：screenshot.png

程序内嵌模板来自当前游戏版本，文件版本：v1.0
