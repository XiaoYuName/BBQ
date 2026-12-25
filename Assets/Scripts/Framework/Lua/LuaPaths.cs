using System;
using System.Text.RegularExpressions;

namespace XFramework
{
    public static class LuaPaths
    {
        public const string SourceRoot = "Assets/Scripts/Lua";
        public const string OutputRoot = "Assets/AddressableAssets/Local/Lua";
        public const string Label = "lua";
        public const string Extension = ".lua.txt";
        private static readonly Regex ModulePattern = new Regex(
            @"^[A-Za-z_][A-Za-z0-9_]*(\.[A-Za-z_][A-Za-z0-9_]*)*$");

        public static string NormalizeModule(string module)
        {
            string name = module?.Replace('/', '.');
            if (string.IsNullOrEmpty(name) || !ModulePattern.IsMatch(name))
                throw new ArgumentException($"Invalid Lua module name: {module}");
            return name;
        }

        public static string RelativePath(string module) => NormalizeModule(module).Replace('.', '/');
    }
}
