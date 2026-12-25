using System;
using UnityEngine;

namespace XFramework
{
    /// <summary>小型、明确的 Lua → C# 入口；新业务在 Game 中增加自己的桥接。</summary>
    public static class LuaBridge
    {
        public static bool IsNull(UnityEngine.Object value) => value == null;
        public static void Log(string message) => Debug.Log("[Lua] " + message);
        public static LuaBehaviour Bind(GameObject target, string module)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));
            if (LuaManager.Instance == null || !LuaManager.Instance.IsReady)
                throw new InvalidOperationException("LuaManager is not ready.");
            LuaBehaviour behaviour = target.GetComponent<LuaBehaviour>() ?? target.AddComponent<LuaBehaviour>();
            behaviour.Bind(LuaManager.Instance.Runtime, module);
            return behaviour;
        }
    }
}
