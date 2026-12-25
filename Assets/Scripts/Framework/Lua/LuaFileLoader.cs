using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace XFramework
{
    /// <summary>编辑器读取源文件；Player 读取初始化时异步预载的字节，不在 require 内等待资源。</summary>
    public sealed class LuaFileLoader
    {
        private readonly Dictionary<string, byte[]> modules;
        private readonly bool useEditorSources;

        public LuaFileLoader(bool useEditorSources, Dictionary<string, byte[]> modules = null)
        {
#if UNITY_EDITOR
            this.useEditorSources = useEditorSources;
#else
            this.useEditorSources = false;
#endif
            this.modules = modules ?? new Dictionary<string, byte[]>(StringComparer.Ordinal);
        }

        public byte[] Load(ref string module)
        {
            string canonical = LuaPaths.NormalizeModule(module);
#if UNITY_EDITOR
            if (useEditorSources)
            {
                string path = Path.Combine(Application.dataPath, "Scripts/Lua", LuaPaths.RelativePath(canonical) + ".lua");
                if (!File.Exists(path)) return null;
                module = path;
                return File.ReadAllBytes(path);
            }
#endif
            if (!modules.TryGetValue(canonical, out byte[] bytes)) return null;
            module = LuaPaths.OutputRoot + "/" + LuaPaths.RelativePath(canonical) + LuaPaths.Extension;
            return bytes;
        }

        public void Clear() => modules.Clear();
    }
}
