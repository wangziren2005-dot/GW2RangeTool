using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace GW2RangeTool
{
    public class MainForm : Form
    {
        private AppSettings settings;
        private TextBox txtFrosty;
        private TextBox txtOutput;
        private TextBox txtAuthor;
        private Label lblFrostyStatus;
        private Label lblStatus;
        private CheckBox chkZombie;
        private CheckBox chkPlant;
        private CheckBox chkLength;
        private CheckBox chkAim;
        private CheckBox chkSticky;
        private NumericUpDown nudZombie;
        private NumericUpDown nudPlant;
        private NumericUpDown nudSoftZone;
        private NumericUpDown nudYaw;
        private NumericUpDown nudPitch;
        private NumericUpDown nudThreshold;
        private NumericUpDown nudOwn;
        private NumericUpDown nudTgt;
        private NumericUpDown nudAimRange;
        private Button btnExport;

        public MainForm()
        {
            settings = AppSettings.Load();
            BuildUi();
            LoadValues();
            FormClosing += MainForm_FormClosing;
        }

        private static Font TitleFont()
        {
            return new Font("Microsoft YaHei UI", 14F, FontStyle.Bold);
        }

        private static Font NoteFont()
        {
            return new Font("Microsoft YaHei UI", 8.5F, FontStyle.Regular);
        }

        private static Label AddLabel(Control parent, string text, int x, int y, int w, int h, Font font, Color color)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(w, h);
            lbl.AutoSize = false;
            if (font != null) lbl.Font = font;
            if (!color.IsEmpty) lbl.ForeColor = color;
            parent.Controls.Add(lbl);
            return lbl;
        }

        private static Label AddLabel(Control parent, string text, int x, int y, int w, int h)
        {
            return AddLabel(parent, text, x, y, w, h, null, Color.Empty);
        }

        private static GroupBox AddGroup(Form form, string text, int x, int y, int w, int h)
        {
            GroupBox group = new GroupBox();
            group.Text = text;
            group.Location = new Point(x, y);
            group.Size = new Size(w, h);
            form.Controls.Add(group);
            return group;
        }

        private static CheckBox AddCheck(Control parent, string text, int x, int y, int w)
        {
            CheckBox c = new CheckBox();
            c.Text = text;
            c.Location = new Point(x, y);
            c.Size = new Size(w, 22);
            c.AutoSize = false;
            parent.Controls.Add(c);
            return c;
        }

        private static TextBox AddText(Control parent, int x, int y, int w)
        {
            TextBox t = new TextBox();
            t.Location = new Point(x, y);
            t.Size = new Size(w, 23);
            parent.Controls.Add(t);
            return t;
        }

        private static NumericUpDown AddNumeric(Control parent, int x, int y, int w,
            decimal min, decimal max, int decimals, decimal increment, decimal value)
        {
            NumericUpDown n = new NumericUpDown();
            n.Location = new Point(x, y);
            n.Size = new Size(w, 24);
            n.Minimum = min;
            n.Maximum = max;
            n.DecimalPlaces = decimals;
            n.Increment = increment;
            if (value < min) value = min;
            if (value > max) value = max;
            n.Value = value;
            parent.Controls.Add(n);
            return n;
        }

        private static Button AddButton(Control parent, string text, int x, int y, int w, int h, EventHandler click)
        {
            Button b = new Button();
            b.Text = text;
            b.Location = new Point(x, y);
            b.Size = new Size(w, h);
            if (click != null) b.Click += click;
            parent.Controls.Add(b);
            return b;
        }

        private void BuildUi()
        {
            this.Text = "GW2 范围与手柄辅助瞄准导出器";
            this.ClientSize = new Size(740, 684);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.AutoScaleMode = AutoScaleMode.None;
            this.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular);
            try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            Label title = AddLabel(this, "花园战争2：范围 / 手柄辅助瞄准 导出器", 16, 8, 700, 28, TitleFont(), Color.Empty);
            title.Font = TitleFont();
            AddLabel(this, "内嵌基础数据，不需要源 Mod 或游戏文件；需要本机安装 Frosty Mod Manager。", 18, 36, 700, 18,
                NoteFont(), Color.DimGray);

            GroupBox frostyGroup = AddGroup(this, "Frosty Mod Manager 目录", 16, 58, 708, 70);
            AddLabel(frostyGroup, "Frosty 目录:", 12, 24, 90, 20);
            txtFrosty = AddText(frostyGroup, 102, 21, 452);
            AddButton(frostyGroup, "选择...", 558, 19, 68, 25, BrowseFrosty);
            AddButton(frostyGroup, "自动检测", 630, 19, 66, 25, DetectFrosty);
            lblFrostyStatus = AddLabel(frostyGroup, "", 12, 47, 684, 18, NoteFont(), Color.DimGray);

            GroupBox hitGroup = AddGroup(this, "命中体积（角色骨骼胶囊）", 16, 134, 708, 130);
            chkZombie = AddCheck(hitGroup, "僵尸英雄（可玩僵尸职业）", 12, 22, 300);
            AddLabel(hitGroup, "半径倍率", 330, 24, 60, 20);
            nudZombie = AddNumeric(hitGroup, 392, 20, 70, 0.1M, 20.0M, 2, 0.1M, 3.0M);
            AddLabel(hitGroup, "倍", 466, 24, 20, 20);
            chkPlant = AddCheck(hitGroup, "植物英雄（可玩植物职业）", 12, 52, 300);
            AddLabel(hitGroup, "半径倍率", 330, 54, 60, 20);
            nudPlant = AddNumeric(hitGroup, 392, 50, 70, 0.1M, 20.0M, 2, 0.1M, 3.0M);
            AddLabel(hitGroup, "倍", 466, 54, 20, 20);
            chkLength = AddCheck(hitGroup, "同时放大 CapsuleLength（胶囊长度）", 12, 82, 400);
            AddLabel(hitGroup, "只包含可玩英雄及其形态，不包含独立的 AI、Boss、特殊模式角色。", 12, 104, 684, 18,
                NoteFont(), Color.DimGray);

            GroupBox aimGroup = AddGroup(this, "手柄辅助瞄准", 16, 270, 708, 216);
            chkAim = AddCheck(aimGroup, "生成辅助瞄准 Mod（只有手柄生效）", 12, 20, 330);
            AddLabel(aimGroup, "吸附范围 (SoftZone)", 12, 50, 160, 20);
            nudSoftZone = AddNumeric(aimGroup, 176, 46, 70, 0.0M, 50.0M, 3, 0.1M, 0.6M);
            AddLabel(aimGroup, "自身移动影响 (Own)", 372, 50, 150, 20);
            nudOwn = AddNumeric(aimGroup, 524, 46, 70, 0.0M, 5.0M, 3, 0.01M, 0.15M);

            AddLabel(aimGroup, "水平力度 (Yaw)", 12, 78, 160, 20);
            nudYaw = AddNumeric(aimGroup, 176, 74, 70, 0.0M, 50.0M, 3, 0.1M, 2.0M);
            AddLabel(aimGroup, "目标预判 (Target)", 372, 78, 150, 20);
            nudTgt = AddNumeric(aimGroup, 524, 74, 70, 0.0M, 5.0M, 3, 0.01M, 0.18M);

            AddLabel(aimGroup, "垂直力度 (Pitch)", 12, 106, 160, 20);
            nudPitch = AddNumeric(aimGroup, 176, 102, 70, 0.0M, 50.0M, 3, 0.1M, 2.0M);
            AddLabel(aimGroup, "瞄准距离 (AimingRange)", 372, 106, 150, 20);
            nudAimRange = AddNumeric(aimGroup, 524, 102, 70, 1.0M, 10000.0M, 2, 10M, 250.0M);

            AddLabel(aimGroup, "触发门槛 (Threshold)", 12, 134, 160, 20);
            nudThreshold = AddNumeric(aimGroup, 176, 130, 70, 0.0M, 1.0M, 3, 0.01M, 0.1M);

            chkSticky = AddCheck(aimGroup, "增强吸附盒（AimAssist4 同款）", 12, 164, 360);
            AddButton(aimGroup, "恢复 AimAssist4 默认", 500, 161, 196, 25, ResetAimDefaults);
            AddLabel(aimGroup, "默认值取自 AimAssist4；数值会同步写入三个辅助瞄准等级。", 12, 190, 684, 18,
                NoteFont(), Color.DimGray);

            GroupBox outputGroup = AddGroup(this, "导出设置", 16, 492, 708, 88);
            AddLabel(outputGroup, "输出目录:", 12, 20, 70, 20);
            txtOutput = AddText(outputGroup, 88, 17, 506);
            AddButton(outputGroup, "选择...", 602, 16, 92, 25, BrowseOutput);
            AddLabel(outputGroup, "作者:", 12, 50, 50, 20);
            txtAuthor = AddText(outputGroup, 70, 47, 200);
            AddLabel(outputGroup, "Mod 标题固定英文；作者建议使用英文或数字。", 280, 50, 414, 20,
                NoteFont(), Color.DimGray);

            btnExport = AddButton(this, "导出所选 Mod", 16, 586, 220, 38, ExportMods);
            btnExport.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            AddButton(this, "打开输出目录", 246, 586, 150, 38, OpenOutputFolder);
            AddButton(this, "使用说明", 406, 586, 120, 38, OpenReadme);
            AddLabel(this, "v1.0 · Game 407422", 560, 596, 160, 18, NoteFont(), Color.DimGray);

            lblStatus = AddLabel(this, "", 16, 632, 700, 44, null, Color.DarkGreen);
            lblStatus.AutoSize = false;
        }

        private void SetNumeric(NumericUpDown control, double value)
        {
            if (value < (double)control.Minimum) value = (double)control.Minimum;
            if (value > (double)control.Maximum) value = (double)control.Maximum;
            control.Value = (decimal)value;
        }

        private void LoadValues()
        {
            chkZombie.Checked = settings.GenerateZombie;
            SetNumeric(nudZombie, settings.ZombieFactor);
            chkPlant.Checked = settings.GeneratePlant;
            SetNumeric(nudPlant, settings.PlantFactor);
            chkLength.Checked = settings.ModifyCapsuleLength;
            chkAim.Checked = settings.GenerateAimAssist;
            chkSticky.Checked = settings.EnhancedStickyBox;
            SetNumeric(nudSoftZone, settings.SoftZone);
            SetNumeric(nudYaw, settings.Yaw);
            SetNumeric(nudPitch, settings.Pitch);
            SetNumeric(nudThreshold, settings.Threshold);
            SetNumeric(nudOwn, settings.OwnSpeedInfluence);
            SetNumeric(nudTgt, settings.TargetSpeedInfluence);
            SetNumeric(nudAimRange, settings.AimingRange);
            txtAuthor.Text = string.IsNullOrEmpty(settings.Author) ? "WANG" : settings.Author;
            txtOutput.Text = string.IsNullOrEmpty(settings.OutputDirectory) ? DefaultOutputDirectory() : settings.OutputDirectory;

            string frosty = settings.FrostyDirectory;
            string resolved = FrostyLocator.ResolveDirectory(frosty);
            if (string.IsNullOrEmpty(resolved)) resolved = FrostyLocator.AutoDetect();
            if (!string.IsNullOrEmpty(resolved))
            {
                txtFrosty.Text = resolved;
                Bootstrap.Install(resolved);
            }
            else
            {
                txtFrosty.Text = frosty;
            }
            UpdateFrostyStatus();
            lblStatus.Text = "就绪。设置参数后点“导出所选 Mod”，再把生成的 fbmod 添加到 Frosty Mod Manager。";
        }

        private string DefaultOutputDirectory()
        {
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            if (string.IsNullOrEmpty(desktop))
                desktop = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            if (string.IsNullOrEmpty(desktop))
                desktop = Path.GetDirectoryName(Application.ExecutablePath);
            return Path.Combine(desktop, "GW2RangeTool_Output");
        }

        private string CurrentFrostyDirectory()
        {
            string resolved = FrostyLocator.ResolveDirectory(txtFrosty.Text.Trim());
            if (string.IsNullOrEmpty(resolved))
            {
                resolved = FrostyLocator.AutoDetect();
            }
            if (!string.IsNullOrEmpty(resolved))
            {
                if (txtFrosty.Text != resolved) txtFrosty.Text = resolved;
                Bootstrap.Install(resolved);
            }
            return resolved;
        }

        private void UpdateFrostyStatus()
        {
            string resolved = FrostyLocator.ResolveDirectory(txtFrosty.Text.Trim());
            if (!string.IsNullOrEmpty(resolved))
            {
                lblFrostyStatus.Text = "已检测到 Frosty 运行库。";
                lblFrostyStatus.ForeColor = Color.DarkGreen;
            }
            else
            {
                lblFrostyStatus.Text = "未检测到 Frosty，请选择 FrostyModManager 或 FrostyEditor 目录。";
                lblFrostyStatus.ForeColor = Color.DarkOrange;
            }
        }

        private void CaptureUiToSettings()
        {
            settings.FrostyDirectory = string.IsNullOrEmpty(FrostyLocator.ResolveDirectory(txtFrosty.Text.Trim()))
                ? txtFrosty.Text.Trim() : FrostyLocator.ResolveDirectory(txtFrosty.Text.Trim());
            settings.OutputDirectory = txtOutput.Text.Trim();
            settings.Author = txtAuthor.Text.Trim();
            settings.GenerateZombie = chkZombie.Checked;
            settings.ZombieFactor = (double)nudZombie.Value;
            settings.GeneratePlant = chkPlant.Checked;
            settings.PlantFactor = (double)nudPlant.Value;
            settings.ModifyCapsuleLength = chkLength.Checked;
            settings.GenerateAimAssist = chkAim.Checked;
            settings.EnhancedStickyBox = chkSticky.Checked;
            settings.SoftZone = (double)nudSoftZone.Value;
            settings.Yaw = (double)nudYaw.Value;
            settings.Pitch = (double)nudPitch.Value;
            settings.Threshold = (double)nudThreshold.Value;
            settings.OwnSpeedInfluence = (double)nudOwn.Value;
            settings.TargetSpeedInfluence = (double)nudTgt.Value;
            settings.AimingRange = (double)nudAimRange.Value;
        }

        private GenerationOptions BuildOptions(string frostyDirectory, string outputDirectory)
        {
            GenerationOptions o = new GenerationOptions();
            o.FrostyDirectory = frostyDirectory;
            o.OutputDirectory = outputDirectory;
            o.Author = txtAuthor.Text.Trim();
            if (string.IsNullOrEmpty(o.Author)) o.Author = "WANG";
            o.GenerateZombie = chkZombie.Checked;
            o.ZombieFactor = (double)nudZombie.Value;
            o.GeneratePlant = chkPlant.Checked;
            o.PlantFactor = (double)nudPlant.Value;
            o.ModifyCapsuleLength = chkLength.Checked;
            o.GenerateAimAssist = chkAim.Checked;
            o.EnhancedStickyBox = chkSticky.Checked;
            o.SoftZone = (double)nudSoftZone.Value;
            o.Yaw = (double)nudYaw.Value;
            o.Pitch = (double)nudPitch.Value;
            o.Threshold = (double)nudThreshold.Value;
            o.OwnSpeedInfluence = (double)nudOwn.Value;
            o.TargetSpeedInfluence = (double)nudTgt.Value;
            o.AimingRange = (double)nudAimRange.Value;
            return o;
        }

        private void ExportMods(object sender, EventArgs e)
        {
            string frosty = CurrentFrostyDirectory();
            if (string.IsNullOrEmpty(frosty))
            {
                MessageBox.Show(this, "未找到 Frosty Mod Manager 目录。\n请点击“选择...”选中安装目录（里面应有 FrostySdk.dll、FrostyCore.dll 和 Profiles\\PVZ2SDK.dll）。",
                    "缺少 Frosty", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!chkZombie.Checked && !chkPlant.Checked && !chkAim.Checked)
            {
                MessageBox.Show(this, "请至少勾选一个要导出的 Mod。", "没有选择", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string output = txtOutput.Text.Trim();
            if (string.IsNullOrEmpty(output)) output = DefaultOutputDirectory();
            try { output = Path.GetFullPath(output); Directory.CreateDirectory(output); }
            catch (Exception ex)
            {
                MessageBox.Show(this, "输出目录无效：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            txtOutput.Text = output;
            CaptureUiToSettings();
            GenerationOptions options = BuildOptions(frosty, output);
            try
            {
                Bootstrap.Install(frosty);
                btnExport.Enabled = false;
                this.Cursor = Cursors.WaitCursor;
                lblStatus.ForeColor = Color.Black;
                lblStatus.Text = "正在导出，请稍候...";
                Application.DoEvents();
                List<string> files = ModGenerator.Generate(options);
                settings.Save();
                this.Cursor = Cursors.Default;
                btnExport.Enabled = true;
                lblStatus.ForeColor = Color.DarkGreen;
                lblStatus.Text = "导出成功，共 " + files.Count + " 个文件。";
                string message = "导出成功：\n\n";
                foreach (string f in files) message += f + "\n";
                message += "\n下一步：打开 Frosty Mod Manager → Add Mod(s) → 选择上面的文件 → 勾选你要用的 Mod → Apply Mod(s) → Launch。\n\n" +
                           "注意：同类的旧 Mod 不要同时启用（例如旧的 zombie_hitbox_x2.fbmod 或 AimAssist4.fbmod）。";
                MessageBox.Show(this, message, "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                btnExport.Enabled = true;
                lblStatus.ForeColor = Color.DarkRed;
                lblStatus.Text = "导出失败。";
                MessageBox.Show(this, "导出失败：\n" + ExceptionText(ex), "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string ExceptionText(Exception ex)
        {
            string text = ex.GetType().Name + ": " + ex.Message;
            Exception inner = ex.InnerException;
            while (inner != null)
            {
                text += "\n" + inner.GetType().Name + ": " + inner.Message;
                inner = inner.InnerException;
            }
            return text;
        }

        private void BrowseFrosty(object sender, EventArgs e)
        {
            FolderBrowserDialog d = new FolderBrowserDialog();
            d.Description = "选择 FrostyModManager 或 FrostyEditor 目录（包含 FrostySdk.dll）";
            d.ShowNewFolderButton = false;
            if (!string.IsNullOrEmpty(txtFrosty.Text) && Directory.Exists(txtFrosty.Text))
                d.SelectedPath = txtFrosty.Text;
            if (d.ShowDialog(this) != DialogResult.OK) return;
            string resolved = FrostyLocator.ResolveDirectory(d.SelectedPath);
            if (string.IsNullOrEmpty(resolved))
            {
                MessageBox.Show(this, "这个目录里没有找到完整的 Frosty 运行库。\n需要包含 FrostySdk.dll、FrostyCore.dll 和 Profiles\\PVZ2SDK.dll。",
                    "目录无效", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            txtFrosty.Text = resolved;
            Bootstrap.Install(resolved);
            UpdateFrostyStatus();
        }

        private void DetectFrosty(object sender, EventArgs e)
        {
            string detected = FrostyLocator.AutoDetect();
            if (string.IsNullOrEmpty(detected))
            {
                MessageBox.Show(this, "没有自动找到 Frosty Mod Manager 目录，请手动选择。", "未找到", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtFrosty.Text = detected;
            Bootstrap.Install(detected);
            UpdateFrostyStatus();
        }

        private void BrowseOutput(object sender, EventArgs e)
        {
            FolderBrowserDialog d = new FolderBrowserDialog();
            d.Description = "选择导出目录";
            d.ShowNewFolderButton = true;
            string current = txtOutput.Text.Trim();
            if (!string.IsNullOrEmpty(current) && Directory.Exists(current)) d.SelectedPath = current;
            if (d.ShowDialog(this) == DialogResult.OK) txtOutput.Text = d.SelectedPath;
        }

        private void ResetAimDefaults(object sender, EventArgs e)
        {
            nudSoftZone.Value = 0.6M;
            nudYaw.Value = 2.0M;
            nudPitch.Value = 2.0M;
            nudThreshold.Value = 0.1M;
            nudOwn.Value = 0.15M;
            nudTgt.Value = 0.18M;
            nudAimRange.Value = 250.0M;
            chkSticky.Checked = true;
            chkAim.Checked = true;
        }

        private void OpenOutputFolder(object sender, EventArgs e)
        {
            string path = txtOutput.Text.Trim();
            if (string.IsNullOrEmpty(path)) path = DefaultOutputDirectory();
            try
            {
                path = Path.GetFullPath(path);
                Directory.CreateDirectory(path);
                System.Diagnostics.Process.Start(path);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "无法打开输出目录：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenReadme(object sender, EventArgs e)
        {
            string dir = Path.GetDirectoryName(Application.ExecutablePath);
            string[] candidates = new string[] { "README.txt", "使用说明.txt", "README.md" };
            foreach (string name in candidates)
            {
                string file = Path.Combine(dir, name);
                if (File.Exists(file))
                {
                    try { System.Diagnostics.Process.Start(file); }
                    catch (Exception ex) { MessageBox.Show(this, "无法打开说明：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    return;
                }
            }
            MessageBox.Show(this, "没有在当前目录找到 README.txt。", "找不到说明", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            CaptureUiToSettings();
            settings.Save();
        }
    }
}
