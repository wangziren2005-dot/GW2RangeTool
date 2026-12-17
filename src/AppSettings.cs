using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace GW2RangeTool
{
    public class AppSettings
    {
        public string FrostyDirectory = "";
        public string OutputDirectory = "";
        public string Author = "WANG";
        public bool GenerateZombie = true;
        public double ZombieFactor = 3.0;
        public bool GeneratePlant = true;
        public double PlantFactor = 3.0;
        public bool ModifyCapsuleLength = false;
        public bool GenerateAimAssist = true;
        public bool EnhancedStickyBox = true;
        public double SoftZone = 0.6;
        public double Yaw = 2.0;
        public double Pitch = 2.0;
        public double Threshold = 0.1;
        public double OwnSpeedInfluence = 0.15;
        public double TargetSpeedInfluence = 0.18;
        public double AimingRange = 250.0;

        public static string SettingsPath
        {
            get
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GW2RangeTool");
                return Path.Combine(dir, "settings.ini");
            }
        }

        public static string FallbackSettingsPath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "GW2RangeTool.settings.ini"); }
        }

        public static AppSettings Load()
        {
            AppSettings s = new AppSettings();
            string path = null;
            try
            {
                if (File.Exists(SettingsPath)) path = SettingsPath;
                else if (File.Exists(FallbackSettingsPath)) path = FallbackSettingsPath;
                if (path == null) return s;
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                foreach (string line in lines)
                {
                    string cleanLine = line.TrimStart('\uFEFF');
                    int idx = cleanLine.IndexOf('=');
                    if (idx < 0) continue;
                    string key = cleanLine.Substring(0, idx).Trim();
                    string value = cleanLine.Substring(idx + 1).Trim();
                    SetValue(s, key, value);
                }
            }
            catch { }
            return s;
        }

        private static void SetValue(AppSettings s, string key, string value)
        {
            switch (key)
            {
                case "FrostyDirectory": s.FrostyDirectory = value; break;
                case "OutputDirectory": s.OutputDirectory = value; break;
                case "Author": s.Author = value; break;
                case "GenerateZombie": s.GenerateZombie = ParseBool(value, s.GenerateZombie); break;
                case "ZombieFactor": s.ZombieFactor = ParseDouble(value, s.ZombieFactor); break;
                case "GeneratePlant": s.GeneratePlant = ParseBool(value, s.GeneratePlant); break;
                case "PlantFactor": s.PlantFactor = ParseDouble(value, s.PlantFactor); break;
                case "ModifyCapsuleLength": s.ModifyCapsuleLength = ParseBool(value, s.ModifyCapsuleLength); break;
                case "GenerateAimAssist": s.GenerateAimAssist = ParseBool(value, s.GenerateAimAssist); break;
                case "EnhancedStickyBox": s.EnhancedStickyBox = ParseBool(value, s.EnhancedStickyBox); break;
                case "SoftZone": s.SoftZone = ParseDouble(value, s.SoftZone); break;
                case "Yaw": s.Yaw = ParseDouble(value, s.Yaw); break;
                case "Pitch": s.Pitch = ParseDouble(value, s.Pitch); break;
                case "Threshold": s.Threshold = ParseDouble(value, s.Threshold); break;
                case "OwnSpeedInfluence": s.OwnSpeedInfluence = ParseDouble(value, s.OwnSpeedInfluence); break;
                case "TargetSpeedInfluence": s.TargetSpeedInfluence = ParseDouble(value, s.TargetSpeedInfluence); break;
                case "AimingRange": s.AimingRange = ParseDouble(value, s.AimingRange); break;
            }
        }

        private static bool ParseBool(string value, bool fallback)
        {
            bool result;
            if (bool.TryParse(value, out result)) return result;
            if (value == "1") return true;
            if (value == "0") return false;
            return fallback;
        }

        private static double ParseDouble(string value, double fallback)
        {
            double result;
            if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result)) return result;
            return fallback;
        }

        public void Save()
        {
            StringBuilder sb = new StringBuilder();
            Add(sb, "FrostyDirectory", FrostyDirectory);
            Add(sb, "OutputDirectory", OutputDirectory);
            Add(sb, "Author", Author);
            Add(sb, "GenerateZombie", GenerateZombie.ToString());
            Add(sb, "ZombieFactor", ZombieFactor.ToString(CultureInfo.InvariantCulture));
            Add(sb, "GeneratePlant", GeneratePlant.ToString());
            Add(sb, "PlantFactor", PlantFactor.ToString(CultureInfo.InvariantCulture));
            Add(sb, "ModifyCapsuleLength", ModifyCapsuleLength.ToString());
            Add(sb, "GenerateAimAssist", GenerateAimAssist.ToString());
            Add(sb, "EnhancedStickyBox", EnhancedStickyBox.ToString());
            Add(sb, "SoftZone", SoftZone.ToString(CultureInfo.InvariantCulture));
            Add(sb, "Yaw", Yaw.ToString(CultureInfo.InvariantCulture));
            Add(sb, "Pitch", Pitch.ToString(CultureInfo.InvariantCulture));
            Add(sb, "Threshold", Threshold.ToString(CultureInfo.InvariantCulture));
            Add(sb, "OwnSpeedInfluence", OwnSpeedInfluence.ToString(CultureInfo.InvariantCulture));
            Add(sb, "TargetSpeedInfluence", TargetSpeedInfluence.ToString(CultureInfo.InvariantCulture));
            Add(sb, "AimingRange", AimingRange.ToString(CultureInfo.InvariantCulture));
            string content = sb.ToString();
            try
            {
                string path = SettingsPath;
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, content, new UTF8Encoding(false));
                return;
            }
            catch { }
            try
            {
                File.WriteAllText(FallbackSettingsPath, content, new UTF8Encoding(false));
            }
            catch { }
        }

        private static void Add(StringBuilder sb, string key, string value)
        {
            sb.AppendLine(key + "=" + value);
        }
    }
}
