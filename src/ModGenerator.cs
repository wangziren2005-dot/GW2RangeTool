using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using Frosty.Core.Mod;
using FrostySdk;
using FrostySdk.Ebx;
using FrostySdk.IO;
using FrostySdk.Managers;

namespace GW2RangeTool
{
    public class GenerationOptions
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

        public uint GameVersion = 407422;
    }

    public static class ModGenerator
    {
        private static object GetProp(object obj, string name)
        {
            if (obj == null) throw new Exception("不能读取属性 " + name + "：对象为空。");
            PropertyInfo p = obj.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance);
            if (p == null) throw new Exception("对象 " + obj.GetType().FullName + " 缺少属性 " + name + "。");
            return p.GetValue(obj, null);
        }

        private static void SetSingle(object obj, string name, float value)
        {
            if (obj == null) throw new Exception("不能写入属性 " + name + "：对象为空。");
            PropertyInfo p = obj.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance);
            if (p == null) throw new Exception("对象 " + obj.GetType().FullName + " 缺少属性 " + name + "。");
            p.SetValue(obj, value, null);
        }

        private static float GetSingle(object obj, string name)
        {
            if (obj == null) throw new Exception("不能读取属性 " + name + "：对象为空。");
            PropertyInfo p = obj.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance);
            if (p == null) throw new Exception("对象 " + obj.GetType().FullName + " 缺少属性 " + name + "。");
            return Convert.ToSingle(p.GetValue(obj, null), CultureInfo.InvariantCulture);
        }

        private static object GetDataObject(EbxAsset asset)
        {
            object root = asset.RootObject;
            PointerRef dataRef = (PointerRef)GetProp(root, "Data");
            if (dataRef.Internal == null) throw new Exception("模板的 Data 指针为空。");
            return dataRef.Internal;
        }

        private static void ModifyHitbox(EbxAsset asset, double factor, bool modifyLength)
        {
            object data = GetDataObject(asset);
            IEnumerable bones = GetProp(data, "BoneCollisionData") as IEnumerable;
            if (bones == null) throw new Exception("模板不是 SkeletonCollisionData。");
            foreach (object bone in bones)
            {
                float radius = GetSingle(bone, "CapsuleRadius");
                SetSingle(bone, "CapsuleRadius", (float)(radius * factor));
                if (modifyLength)
                {
                    float length = GetSingle(bone, "CapsuleLength");
                    SetSingle(bone, "CapsuleLength", (float)(length * factor));
                }
            }
        }

        private static void ModifyAimAssist(EbxAsset asset, GenerationOptions options)
        {
            object data = GetDataObject(asset);
            string typeName = data.GetType().Name;
            if (typeName == "SoldierAimAssistData")
            {
                IEnumerable levels = GetProp(data, "Levels") as IEnumerable;
                if (levels == null) throw new Exception("辅助瞄准 Levels 为空。");
                foreach (object level in levels)
                {
                    SetSingle(level, "AttractSoftZone", (float)options.SoftZone);
                    SetSingle(level, "AttractYawStrength", (float)options.Yaw);
                    SetSingle(level, "AttractPitchStrength", (float)options.Pitch);
                    SetSingle(level, "AttractStartInputThreshold", (float)options.Threshold);
                    SetSingle(level, "AttractOwnSpeedInfluence", (float)options.OwnSpeedInfluence);
                    SetSingle(level, "AttractTargetSpeedInfluence", (float)options.TargetSpeedInfluence);
                }
            }
            else if (typeName == "SoldierAimingSimulationData")
            {
                SetSingle(data, "AimingRange", (float)options.AimingRange);
            }
            else
            {
                throw new Exception("未知的辅助瞄准模板类型: " + typeName);
            }
        }

        private static string FactorText(double factor)
        {
            return factor.ToString("0.###", CultureInfo.InvariantCulture);
        }

        private static string MakeAimAssistDescription(GenerationOptions options)
        {
            return string.Format(CultureInfo.InvariantCulture,
                "SoftZone={0:0.###}, Yaw={1:0.###}, Pitch={2:0.###}, Threshold={3:0.###}, Own={4:0.###}, Tgt={5:0.###}, AimingRange={6:0.###}",
                options.SoftZone, options.Yaw, options.Pitch, options.Threshold,
                options.OwnSpeedInfluence, options.TargetSpeedInfluence, options.AimingRange);
        }

        private static EbxAsset AddTemplate(AssetManager manager, FileSystem fileSystem, TemplateStore store,
            TemplateEntry entry, Action<EbxAsset> modifier)
        {
            byte[] bytes = store.GetFile(entry.FileName);
            EbxAsset asset = FrostyRuntime.ReadEbx(bytes, fileSystem);
            modifier(asset);
            manager.AddEbx(entry.AssetName, asset, new int[0]);
            return asset;
        }

        private static ModSettings CreateSettings(GenerationOptions options, string title, string description)
        {
            ModSettings settings = new ModSettings();
            settings.Title = title;
            settings.Author = string.IsNullOrEmpty(options.Author) ? "WANG" : options.Author;
            settings.Category = "Gameplay";
            settings.Version = "1.0";
            settings.Description = description;
            settings.Link = "";
            settings.Icon = new byte[0];
            return settings;
        }

        private static string WriteHitboxMod(string outputPath, string title, string description,
            GenerationOptions options, TemplateStore store, List<TemplateEntry> entries,
            double factor, bool modifyLength)
        {
            FileSystem fileSystem = FrostyRuntime.CreateFileSystem(options.GameVersion);
            ResourceManager resourceManager = new ResourceManager(fileSystem);
            AssetManager assetManager = new AssetManager(fileSystem, resourceManager);
            foreach (TemplateEntry entry in entries)
            {
                AddTemplate(assetManager, fileSystem, store, entry,
                    delegate(EbxAsset asset) { ModifyHitbox(asset, factor, modifyLength); });
            }
            ModSettings settings = CreateSettings(options, title, description);
            FrostyRuntime.WriteMod(outputPath, assetManager, fileSystem, settings);
            return outputPath;
        }

        private static string WriteAimAssistMod(string outputPath, string title, string description,
            GenerationOptions options, TemplateStore store, List<TemplateEntry> baseEntries)
        {
            TemplateEntry enhanced = options.EnhancedStickyBox ? store.GetEnhancedAimAssistEntry() : null;
            FileSystem fileSystem = FrostyRuntime.CreateFileSystem(options.GameVersion);
            ResourceManager resourceManager = new ResourceManager(fileSystem);
            AssetManager assetManager = new AssetManager(fileSystem, resourceManager);
            int fromEnhanced = 0;
            foreach (TemplateEntry entry in baseEntries)
            {
                TemplateEntry toUse = entry;
                if (enhanced != null &&
                    entry.AssetName.IndexOf("defaultsoldieraimassistdata", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    toUse = new TemplateEntry();
                    toUse.Category = entry.Category;
                    toUse.AssetName = entry.AssetName;
                    toUse.FileName = enhanced.FileName;
                    fromEnhanced++;
                }
                AddTemplate(assetManager, fileSystem, store, toUse,
                    delegate(EbxAsset asset) { ModifyAimAssist(asset, options); });
            }
            ModSettings settings = CreateSettings(options, title, description);
            FrostyRuntime.WriteMod(outputPath, assetManager, fileSystem, settings);
            if (options.EnhancedStickyBox && fromEnhanced == 0)
                throw new Exception("内嵌模板中没有找到 AimAssist4 吸附盒增强数据。");
            return outputPath;
        }

        public static List<string> Generate(GenerationOptions options)
        {
            if (options == null) throw new ArgumentNullException("options");
            if (!options.GenerateZombie && !options.GeneratePlant && !options.GenerateAimAssist)
                throw new Exception("至少选择一个要导出的 Mod。");
            if (string.IsNullOrEmpty(options.OutputDirectory))
                throw new Exception("未设置输出目录。");
            string outputDirectory = Path.GetFullPath(options.OutputDirectory);
            Directory.CreateDirectory(outputDirectory);

            TemplateStore store = new TemplateStore();
            FrostyRuntime.EnsureInitialized(options.FrostyDirectory);

            List<string> results = new List<string>();
            if (options.GenerateZombie)
            {
                double factor = options.ZombieFactor;
                if (factor <= 0 || double.IsNaN(factor) || double.IsInfinity(factor))
                    throw new Exception("僵尸英雄倍率无效。");
                string factorText = FactorText(factor);
                string path = Path.Combine(outputDirectory, "zombie_hero_hitbox_x" + factorText + ".fbmod");
                string title = "Zombie Hero Hitbox x" + factorText;
                string desc = "Playable zombie hero classes and forms; capsule radius x" + factorText +
                              (options.ModifyCapsuleLength ? ", capsule length too" : "") + ". Generated by GW2RangeTool.";
                results.Add(WriteHitboxMod(path, title, desc, options, store,
                    store.GetEntries("zombie_hero"), factor, options.ModifyCapsuleLength));
            }
            if (options.GeneratePlant)
            {
                double factor = options.PlantFactor;
                if (factor <= 0 || double.IsNaN(factor) || double.IsInfinity(factor))
                    throw new Exception("植物英雄倍率无效。");
                string factorText = FactorText(factor);
                string path = Path.Combine(outputDirectory, "plant_hero_hitbox_x" + factorText + ".fbmod");
                string title = "Plant Hero Hitbox x" + factorText;
                string desc = "Playable plant hero classes and forms; capsule radius x" + factorText +
                              (options.ModifyCapsuleLength ? ", capsule length too" : "") + ". Generated by GW2RangeTool.";
                results.Add(WriteHitboxMod(path, title, desc, options, store,
                    store.GetEntries("plant_hero"), factor, options.ModifyCapsuleLength));
            }
            if (options.GenerateAimAssist)
            {
                string path = Path.Combine(outputDirectory, "aimassist_custom.fbmod");
                results.Add(WriteAimAssistMod(path, "Aim Assist Custom",
                    MakeAimAssistDescription(options) + ". Generated by GW2RangeTool.", options, store,
                    store.GetEntries("aimassist")));
            }
            return results;
        }
    }
}
