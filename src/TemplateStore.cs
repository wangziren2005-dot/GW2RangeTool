using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Reflection;

namespace GW2RangeTool
{
    public class TemplateEntry
    {
        public string Category;
        public string AssetName;
        public string FileName;
    }

    /// <summary>
    /// Loads the base EBX templates embedded in this executable.
    /// </summary>
    public class TemplateStore
    {
        private readonly Dictionary<string, byte[]> files = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        private readonly List<TemplateEntry> entries = new List<TemplateEntry>();

        public TemplateStore()
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            string resourceName = null;
            foreach (string name in asm.GetManifestResourceNames())
            {
                if (name.EndsWith("templates.zip", StringComparison.OrdinalIgnoreCase))
                {
                    resourceName = name;
                    break;
                }
            }
            if (resourceName == null) throw new Exception("内嵌模板资源不存在。");
            using (Stream resourceStream = asm.GetManifestResourceStream(resourceName))
            using (ZipArchive archive = new ZipArchive(resourceStream, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry zipEntry in archive.Entries)
                {
                    if (string.IsNullOrEmpty(zipEntry.Name)) continue;
                    using (Stream es = zipEntry.Open())
                    using (MemoryStream ms = new MemoryStream())
                    {
                        es.CopyTo(ms);
                        files[zipEntry.FullName.Replace('\\', '/')] = ms.ToArray();
                    }
                }
            }

            byte[] indexBytes;
            if (!files.TryGetValue("index.txt", out indexBytes))
                throw new Exception("内嵌模板索引不存在。");
            string indexText;
            using (MemoryStream ms = new MemoryStream(indexBytes))
            using (StreamReader sr = new StreamReader(ms))
                indexText = sr.ReadToEnd();

            string[] lines = indexText.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                if (parts.Length != 3) continue;
                TemplateEntry e = new TemplateEntry();
                e.Category = parts[0].Trim();
                e.AssetName = parts[1].Trim();
                e.FileName = parts[2].Trim();
                entries.Add(e);
            }
        }

        public List<TemplateEntry> GetEntries(string category)
        {
            List<TemplateEntry> result = new List<TemplateEntry>();
            foreach (TemplateEntry e in entries)
            {
                if (string.Equals(e.Category, category, StringComparison.OrdinalIgnoreCase))
                    result.Add(e);
            }
            return result;
        }

        public TemplateEntry GetEnhancedAimAssistEntry()
        {
            List<TemplateEntry> list = GetEntries("aimassist_enhanced");
            foreach (TemplateEntry e in list)
            {
                if (e.AssetName.IndexOf("defaultsoldieraimassistdata", StringComparison.OrdinalIgnoreCase) >= 0)
                    return e;
            }
            return null;
        }

        public byte[] GetFile(string fileName)
        {
            byte[] data;
            if (!files.TryGetValue(fileName, out data))
                throw new Exception("找不到模板文件: " + fileName);
            return data;
        }
    }
}
