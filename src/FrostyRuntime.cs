using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using Frosty.Core;
using Frosty.Core.IO;
using Frosty.Core.Mod;
using FrostySdk;
using FrostySdk.Managers;
using FrostySdk.IO;

namespace GW2RangeTool
{
    /// <summary>
    /// Initializes only the Frosty SDK pieces that are needed to serialize EBX and write an .fbmod.
    /// The game installation is intentionally not required.
    /// </summary>
    public static class FrostyRuntime
    {
        private static bool initialized;
        private static bool appStaticsSet;
        private static string frostyDirectory = "";

        public static void EnsureInitialized(string directory)
        {
            if (string.IsNullOrEmpty(directory)) throw new Exception("未选择 Frosty Mod Manager 目录。");
            string full = Path.GetFullPath(directory);
            if (!File.Exists(Path.Combine(full, "FrostySdk.dll")) ||
                !File.Exists(Path.Combine(full, "FrostyCore.dll")) ||
                !File.Exists(Path.Combine(full, "Profiles", "PVZ2SDK.dll")))
            {
                throw new Exception("所选目录不是有效的 Frosty Mod Manager/Editor 目录（缺少 FrostySdk.dll、FrostyCore.dll 或 Profiles\\PVZ2SDK.dll）。");
            }
            if (initialized) return;

            frostyDirectory = full;
            Environment.CurrentDirectory = full;

            List<Profile> profiles = new List<Profile>();
            ProfilesLibrary.Initialize(profiles);
            if (!ProfilesLibrary.HasProfile("GW2.Main_Win64_Retail"))
                throw new Exception("当前 Frosty 安装中没有找到 GW2.Main_Win64_Retail 配置。");
            if (!ProfilesLibrary.Initialize("GW2.Main_Win64_Retail"))
                throw new Exception("无法加载 GW2.Main_Win64_Retail 配置。");

            Assembly sdkAssembly = Assembly.LoadFrom(Path.Combine(full, "Profiles", "PVZ2SDK.dll"));
            TypeLibrary.Initialize(false);
            FieldInfo existingAssemblyField = typeof(TypeLibrary).GetField("existingAssembly", BindingFlags.NonPublic | BindingFlags.Static);
            if (existingAssemblyField == null) throw new Exception("无法在 TypeLibrary 中注入 PVZ2SDK。");
            existingAssemblyField.SetValue(null, sdkAssembly);

            initialized = true;
        }

        private static void SetStaticField(Type type, string fieldName, object value)
        {
            FieldInfo field = type.GetField(fieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            if (field == null) throw new Exception("找不到静态字段: " + type.FullName + "." + fieldName);
            field.SetValue(null, value);
        }

        private static void SetStaticPropertyBackingField(Type type, string propertyName, object value)
        {
            FieldInfo field = type.GetField("<" + propertyName + ">k__BackingField", BindingFlags.NonPublic | BindingFlags.Static);
            if (field == null) throw new Exception("找不到属性后备字段: " + type.FullName + "." + propertyName);
            field.SetValue(null, value);
        }

        private static void EnsureAppStatics()
        {
            if (appStaticsSet) return;
            PluginManager pluginManager = new PluginManager(null, PluginManagerType.Editor);
            SetStaticField(typeof(App), "PluginManager", pluginManager);
            Config config = new Config();
            SetStaticPropertyBackingField(typeof(Config), "Current", config);
            appStaticsSet = true;
        }

        public static void SetAppGlobals(AssetManager assetManager, FileSystem fileSystem)
        {
            EnsureAppStatics();
            SetStaticField(typeof(App), "AssetManager", assetManager);
            SetStaticField(typeof(App), "FileSystem", fileSystem);
        }

        public static FileSystem CreateFileSystem(uint head)
        {
            FileSystem fileSystem = new FileSystem(frostyDirectory);
            PropertyInfo headProperty = typeof(FileSystem).GetProperty("Head");
            if (headProperty != null && headProperty.CanWrite)
            {
                headProperty.SetValue(fileSystem, head, null);
            }
            else
            {
                FieldInfo headField = typeof(FileSystem).GetField("<Head>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance);
                if (headField == null) throw new Exception("无法设置 FileSystem.Head。");
                headField.SetValue(fileSystem, head);
            }
            return fileSystem;
        }

        public static EbxAsset ReadEbx(byte[] bytes, FileSystem fileSystem)
        {
            using (MemoryStream ms = new MemoryStream(bytes, false))
            {
                EbxReader reader = EbxReader.CreateReader(ms, fileSystem, false);
                return reader.ReadAsset<EbxAsset>();
            }
        }

        public static void WriteMod(string outputPath, AssetManager assetManager, FileSystem fileSystem,
            ModSettings settings)
        {
            SetAppGlobals(assetManager, fileSystem);
            using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.ReadWrite, FileShare.None))
            {
                FrostyModWriter writer = new FrostyModWriter(output, settings);
                writer.WriteProject(null, false, CancellationToken.None);
            }
        }
    }
}
