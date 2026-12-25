using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using CSObjectWrapEditor;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using XLua;

namespace XFramework.Editor
{
    public static class LuaProjectTools
    {
        private const string GeneratedRoot = "Assets/Scripts/Game/Generated/XLua";

        [MenuItem("Tools/UnityFramework/Lua/Check Lua Syntax")]
        public static void CheckSyntax()
        {
            Dictionary<string, string> sources = CollectSources();
            using (var environment = new LuaEnv())
            using (LuaFunction validate = environment.LoadString(
                "local source, name = ...; local f, err = load(source, '@' .. name); return err", "CheckSyntax"))
            {
                foreach (var pair in sources)
                {
                    object[] result = validate.Call(File.ReadAllText(pair.Value, Encoding.UTF8), pair.Value);
                    if (result.Length > 0 && result[0] != null)
                        throw new BuildFailedException(result[0].ToString());
                }
            }
            Debug.Log($"[Lua] Syntax checked: {sources.Count} modules.");
        }

        [MenuItem("Tools/UnityFramework/Lua/Export Lua Sources")]
        public static void ExportSources()
        {
            CheckSyntax();
            Dictionary<string, string> sources = CollectSources();
            string outputFullPath = Path.GetFullPath(LuaPaths.OutputRoot);
            string projectRoot = Path.GetFullPath(".") + Path.DirectorySeparatorChar;
            if (!outputFullPath.StartsWith(projectRoot, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Lua output must stay inside the current project.");
            Directory.CreateDirectory(outputFullPath);
            var outputs = new HashSet<string>(StringComparer.Ordinal);
            foreach (var pair in sources)
            {
                string target = LuaPaths.OutputRoot + "/" + LuaPaths.RelativePath(pair.Key) + LuaPaths.Extension;
                outputs.Add(target);
                string source = File.ReadAllText(pair.Value, Encoding.UTF8);
                Directory.CreateDirectory(Path.GetDirectoryName(target));
                if (!File.Exists(target) || File.ReadAllText(target, Encoding.UTF8) != source)
                    File.WriteAllText(target, source, new UTF8Encoding(false));
            }
            // Only stale generated Lua files in the owned output directory are removed.
            foreach (string path in Directory.GetFiles(outputFullPath, "*.lua.txt", SearchOption.AllDirectories))
            {
                string assetPath = "Assets/" + Path.GetRelativePath(Application.dataPath, path).Replace('\\', '/');
                if (!outputs.Contains(assetPath)) AssetDatabase.DeleteAsset(assetPath);
            }
            AssetDatabase.Refresh();
            var settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings == null || settings.DefaultGroup == null)
                throw new BuildFailedException("Addressables settings/default group are missing.");
            settings.AddLabel(LuaPaths.Label);
            foreach (string output in outputs)
            {
                var entry = settings.CreateOrMoveEntry(AssetDatabase.AssetPathToGUID(output), settings.DefaultGroup);
                entry.address = output;
                entry.SetLabel(LuaPaths.Label, true, true);
            }
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Lua] Exported {sources.Count} modules to {LuaPaths.OutputRoot}.");
        }

        [MenuItem("Tools/UnityFramework/Lua/Generate CSharp Bindings")]
        public static void GenerateBindings() => Generator.GenAll();

        public static void ValidateExport()
        {
            foreach (var source in CollectSources())
            {
                string output = LuaPaths.OutputRoot + "/" + LuaPaths.RelativePath(source.Key) + LuaPaths.Extension;
                if (!File.Exists(output) || File.ReadAllText(source.Value, Encoding.UTF8) != File.ReadAllText(output, Encoding.UTF8))
                    throw new BuildFailedException("Lua export is stale. Run Tools/UnityFramework/Lua/Export Lua Sources.");
            }
            if (!File.Exists(GeneratedRoot + "/DelegatesGensBridge.cs") || !File.Exists(GeneratedRoot + "/link.xml"))
                throw new BuildFailedException("XLua bindings are missing. Generate CSharp Bindings and wait for compilation before building.");
        }

        private static Dictionary<string, string> CollectSources()
        {
            var modules = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string file in Directory.GetFiles(LuaPaths.SourceRoot, "*.lua", SearchOption.AllDirectories).OrderBy(p => p, StringComparer.Ordinal))
            {
                string relative = Path.GetRelativePath(LuaPaths.SourceRoot, file).Replace('\\', '/');
                string module = LuaPaths.NormalizeModule(relative.Substring(0, relative.Length - 4));
                if (modules.ContainsKey(module)) throw new BuildFailedException($"Duplicate Lua module (including case): {module}");
                modules.Add(module, file);
            }
            if (!modules.ContainsKey("Main")) throw new BuildFailedException("Lua Main.lua is missing.");
            return modules;
        }
    }

    // Builds fail clearly when Lua sources were edited without exporting. This never starts a build.
    public sealed class LuaBuildPreprocessor : IPreprocessBuildWithReport
    {
        public int callbackOrder => -1000;
        public void OnPreprocessBuild(BuildReport report) => LuaProjectTools.ValidateExport();
    }
}
