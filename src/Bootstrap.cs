using System;
using System.IO;
using System.Reflection;

namespace GW2RangeTool
{
    /// <summary>
    /// Resolves the Frosty assemblies from the user's Frosty installation.
    /// This class deliberately does not reference any Frosty type.
    /// </summary>
    public static class Bootstrap
    {
        private static bool installed;
        private static string frostyDirectory = "";

        public static string FrostyDirectory
        {
            get { return frostyDirectory; }
        }

        public static void Install(string directory)
        {
            frostyDirectory = directory ?? "";
            if (!installed)
            {
                AppDomain.CurrentDomain.AssemblyResolve += ResolveAssembly;
                installed = true;
            }
        }

        private static Assembly ResolveAssembly(object sender, ResolveEventArgs args)
        {
            string name = new AssemblyName(args.Name).Name;
            if (string.IsNullOrEmpty(frostyDirectory)) return null;

            string[] directories = new string[]
            {
                frostyDirectory,
                Path.Combine(frostyDirectory, "ThirdParty"),
                Path.Combine(frostyDirectory, "Profiles")
            };

            foreach (string dir in directories)
            {
                string file = Path.Combine(dir, name + ".dll");
                if (File.Exists(file))
                {
                    try { return Assembly.LoadFrom(file); }
                    catch { }
                }
            }

            if (name == "EbxClasses")
            {
                string sdk = Path.Combine(frostyDirectory, "Profiles", "PVZ2SDK.dll");
                if (File.Exists(sdk))
                {
                    try { return Assembly.LoadFrom(sdk); }
                    catch { }
                }
            }
            return null;
        }
    }
}
