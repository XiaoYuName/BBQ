using System;
using System.Collections.Generic;
using UnityEngine;
using XLua;

namespace XFramework
{
    /// <summary>单个 LuaEnv 的所有者。先释放组件、监听与委托，再关闭虚拟机。</summary>
    public sealed class LuaRuntime : IDisposable
    {
        private readonly LuaFileLoader loader;
        private readonly HashSet<LuaBehaviour> behaviours = new();
        private LuaEnv environment;
        private LuaTable entry;
        private Action start;
        private Action shutdown;
        private Action<float> update;
        private Action<float> fixedUpdate;
        private Action<float> lateUpdate;
        private Action<string, int> message;
        private Func<string, GameObject, LuaTable> createInstance;
        private bool stopping;
        public bool IsStarted { get; private set; }
        public bool IsDisposed => environment == null;

        public LuaRuntime(LuaFileLoader loader)
        {
            this.loader = loader ?? throw new ArgumentNullException(nameof(loader));
            environment = new LuaEnv();
            environment.AddLoader(loader.Load);
        }

        public void Start(string entryModule = "Main")
        {
            if (IsDisposed || stopping) throw new ObjectDisposedException(nameof(LuaRuntime));
            if (IsStarted) return;
            string module = LuaPaths.NormalizeModule(entryModule);
            try
            {
                object[] result = environment.DoString($"return require('{module}')", "TemplateEntry");
                entry = result.Length > 0 ? result[0] as LuaTable : null;
                if (entry == null) throw new InvalidOperationException("Lua entry must return a module table.");
                entry.Get("Init", out start);
                entry.Get("Shutdown", out shutdown);
                entry.Get("Update", out update);
                entry.Get("FixedUpdate", out fixedUpdate);
                entry.Get("LateUpdate", out lateUpdate);
                entry.Get("OnMessage", out message);
                createInstance = environment.LoadString<Func<string, GameObject, LuaTable>>(
                    "local module, go = ...; return require(module)(go)", "CreateLuaBehaviour");
                IsStarted = true;
                start?.Invoke();
                start = null;
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        internal LuaTable CreateInstance(string module, GameObject gameObject)
        {
            if (!IsStarted || stopping) throw new InvalidOperationException("Lua runtime is not ready.");
            return createInstance(LuaPaths.NormalizeModule(module), gameObject);
        }

        internal void Register(LuaBehaviour behaviour) => behaviours.Add(behaviour);
        internal void Unregister(LuaBehaviour behaviour) => behaviours.Remove(behaviour);
        public void Update(float deltaTime) { if (IsStarted) update?.Invoke(deltaTime); }
        public void FixedUpdate(float deltaTime) { if (IsStarted) fixedUpdate?.Invoke(deltaTime); }
        public void LateUpdate(float deltaTime) { if (IsStarted) lateUpdate?.Invoke(deltaTime); }
        public void Tick() { if (!IsDisposed) environment.Tick(); }
        public void Publish(string topic, int value) { if (IsStarted) message?.Invoke(topic, value); }

        public void Dispose()
        {
            if (IsDisposed || stopping) return;
            stopping = true;
            IsStarted = false;
            try
            {
                foreach (LuaBehaviour behaviour in new List<LuaBehaviour>(behaviours))
                    if (behaviour != null) behaviour.Unbind();
                behaviours.Clear();
                try { shutdown?.Invoke(); }
                catch (Exception exception) { Debug.LogException(exception); }
                start = null;
                shutdown = null;
                update = fixedUpdate = lateUpdate = null;
                message = null;
                createInstance = null;
                entry?.Dispose();
                entry = null;
                // XLua checks for live C# callbacks; do not suppress that protection.
                environment.Dispose();
                environment = null;
                loader.Clear();
            }
            finally { stopping = false; }
        }
    }
}
