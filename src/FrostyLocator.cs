using System;
using System.Collections.Generic;
using System.IO;

namespace GW2RangeTool
{
    public static class FrostyLocator
    {
        public static bool IsValidDirectory(string directory)
        {
            if (string.IsNullOrEmpty(directory)) return false;
            try
            {
                return File.Exists(Path.Combine(directory, "FrostySdk.dll")) &&
                       File.Exists(Path.Combine(directory, "FrostyCore.dll")) &&
                       File.Exists(Path.Combine(directory, "Profiles", "PVZ2SDK.dll"));
            }
            catch { return false; }
        }

        public static string ResolveDirectory(string candidate)
        {
            if (string.IsNullOrEmpty(candidate)) return "";
            try
            {
                string full = Path.GetFullPath(candidate);
                if (File.Exists(full)) full = Path.GetDirectoryName(full);
                if (IsValidDirectory(full)) return full;
                string[] subfolders = new string[] { "FrostyModManager", "FrostyEditor" };
                foreach (string sub in subfolders)
                {
                    string child = Path.Combine(full, sub);
                    if (IsValidDirectory(child)) return child;
                }
            }
            catch { }
            return "";
        }

        public static string AutoDetect()
        {
            List<string> candidates = new List<string>();
            try
            {
                string exeDir = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                string d = exeDir;
                for (int i = 0; i < 3 && !string.IsNullOrEmpty(d); i++)
                {
                    candidates.Add(d);
                    candidates.Add(Path.Combine(d, "FrostyModManager"));
                    candidates.Add(Path.Combine(d, "FrostyEditor"));
                    d = Path.GetDirectoryName(d);
                }
                string pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
                string pf86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
                if (!string.IsNullOrEmpty(pf))
                {
                    candidates.Add(Path.Combine(pf, "FrostyModManager"));
                    candidates.Add(Path.Combine(pf, "FrostyEditor"));
                }
                if (!string.IsNullOrEmpty(pf86))
                {
                    candidates.Add(Path.Combine(pf86, "FrostyModManager"));
                    candidates.Add(Path.Combine(pf86, "FrostyEditor"));
                }
            }
            catch { }

            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                try
                {
                    if (!drive.IsReady || drive.DriveType != DriveType.Fixed) continue;
                    string root = drive.RootDirectory.FullName;
                    candidates.Add(Path.Combine(root, "FrostyModManager"));
                    candidates.Add(Path.Combine(root, "FrostyEditor"));
                    candidates.Add(Path.Combine(root, "frosty"));
                    candidates.Add(Path.Combine(root, "Frosty"));
                    candidates.Add(Path.Combine(root, "frosty", "FrostyModManager"));
                    candidates.Add(Path.Combine(root, "frosty", "FrostyEditor"));
                    candidates.Add(Path.Combine(root, "tools", "FrostyModManager"));
                    candidates.Add(Path.Combine(root, "tools", "FrostyEditor"));
                    try
                    {
                        foreach (string dir in Directory.EnumerateDirectories(root))
                        {
                            string name = Path.GetFileName(dir);
                            if (name == null) continue;
                            if (name.IndexOf("frosty", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                candidates.Add(dir);
                                candidates.Add(Path.Combine(dir, "FrostyModManager"));
                                candidates.Add(Path.Combine(dir, "FrostyEditor"));
                            }
                        }
                    }
                    catch { }
                }
                catch { }
            }

            foreach (string candidate in candidates)
            {
                string resolved = ResolveDirectory(candidate);
                if (!string.IsNullOrEmpty(resolved)) return resolved;
            }
            return "";
        }
    }
}
