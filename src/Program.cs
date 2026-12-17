using System;
using System.Text;
using System.IO;
using System.Windows.Forms;

namespace GW2RangeTool
{
    public static class Program
    {
        [STAThread]
        public static int Main(string[] args)
        {
            if (args.Length >= 3 && string.Equals(args[0], "--selftest", StringComparison.OrdinalIgnoreCase))
            {
                return SelfTest.Run(args[1], args[2]);
            }
            if (args.Length >= 1 && string.Equals(args[0], "--help", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("GUI 模式直接运行本程序。\n开发测试：--selftest <Frosty目录> <输出目录>", "GW2 Range Tool",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return 0;
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
            return 0;
        }
    }

    public static class SelfTest
    {
        public static int Run(string frostyDirectory, string outputDirectory)
        {
            try
            {
                Directory.CreateDirectory(outputDirectory);
                Bootstrap.Install(frostyDirectory);
                GenerationOptions o = new GenerationOptions();
                o.FrostyDirectory = frostyDirectory;
                o.OutputDirectory = outputDirectory;
                o.Author = "WANG";
                System.Collections.Generic.List<string> files = ModGenerator.Generate(o);
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("OK");
                foreach (string f in files) sb.AppendLine(f);
                File.WriteAllText(Path.Combine(outputDirectory, "selftest_result.txt"), sb.ToString(), Encoding.UTF8);
                return 0;
            }
            catch (Exception ex)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("ERROR");
                sb.AppendLine(ex.GetType().FullName + ": " + ex.Message);
                Exception inner = ex.InnerException;
                while (inner != null)
                {
                    sb.AppendLine(inner.GetType().FullName + ": " + inner.Message);
                    inner = inner.InnerException;
                }
                try { File.WriteAllText(Path.Combine(outputDirectory, "selftest_result.txt"), sb.ToString(), Encoding.UTF8); } catch { }
                return 2;
            }
        }
    }
}
