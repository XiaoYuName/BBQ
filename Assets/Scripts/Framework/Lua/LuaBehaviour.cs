using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using XLua;

namespace XFramework
{
    [Serializable]
    public sealed class LuaInjection
    {
        public string name;
        public UnityEngine.Object value;
    }

    /// <summary>将 Lua 类实例绑定到 GameObject；不为每个组件创建 LuaEnv。</summary>
    [DisallowMultipleComponent]
    public sealed class LuaBehaviour : MonoBehaviour
    {
        [SerializeField] private string moduleName;
        [SerializeField] private LuaInjection[] injections = Array.Empty<LuaInjection>();
        private LuaRuntime runtime;
        private LuaTable self;
        private Action<LuaTable> awake, start, onEnable, onDisable, onDestroy;
        private Action<LuaTable, float> update, fixedUpdate, lateUpdate;
        private bool started;
        private bool luaEnabled;
        private bool unbinding;
        public bool IsBound => self != null;

        private async UniTaskVoid Start()
        {
            started = true;
            if (IsBound) { start?.Invoke(self); return; }
            if (string.IsNullOrWhiteSpace(moduleName)) return;
            try
            {
                GameManager manager = GameManager.Instance;
                if (manager == null) throw new InvalidOperationException("LuaBehaviour requires the template GameManager, or an explicit Bind call.");
                await manager.Initialized().AttachExternalCancellation(this.GetCancellationTokenOnDestroy());
                if (this != null && !IsBound) Bind(LuaManager.Instance.Runtime, moduleName);
            }
            catch (OperationCanceledException) { }
            catch (Exception exception) { Debug.LogException(exception, this); }
        }

        public void Bind(LuaRuntime owner, string module)
        {
            if (owner == null) throw new ArgumentNullException(nameof(owner));
            Unbind();
            runtime = owner;
            self = runtime.CreateInstance(module, gameObject);
            runtime.Register(this);
            try
            {
                var names = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
                foreach (LuaInjection injection in injections)
                {
                    if (injection == null || string.IsNullOrWhiteSpace(injection.name) ||
                        injection.name == "gameObject" || injection.name == "transform" || !names.Add(injection.name))
                        throw new InvalidOperationException("Lua injection names must be non-empty, unique and not gameObject/transform.");
                    self.Set(injection.name, injection.value);
                }
                self.Get("Awake", out awake);
                self.Get("Start", out start);
                self.Get("OnEnable", out onEnable);
                self.Get("OnDisable", out onDisable);
                self.Get("OnDestroy", out onDestroy);
                self.Get("Update", out update);
                self.Get("FixedUpdate", out fixedUpdate);
                self.Get("LateUpdate", out lateUpdate);
                awake?.Invoke(self);
                if (isActiveAndEnabled) OnEnable();
                if (started) start?.Invoke(self);
            }
            catch { Unbind(); throw; }
        }

        private void OnEnable()
        {
            if (!IsBound || luaEnabled) return;
            luaEnabled = true;
            onEnable?.Invoke(self);
        }
        private void OnDisable()
        {
            if (!IsBound || !luaEnabled) return;
            luaEnabled = false;
            onDisable?.Invoke(self);
        }
        private void Update() { if (IsBound) update?.Invoke(self, Time.deltaTime); }
        private void FixedUpdate() { if (IsBound) fixedUpdate?.Invoke(self, Time.fixedDeltaTime); }
        private void LateUpdate() { if (IsBound) lateUpdate?.Invoke(self, Time.deltaTime); }
        private void OnDestroy() => Unbind();

        public void Unbind()
        {
            if (!IsBound || unbinding) return;
            unbinding = true;
            try
            {
                try { OnDisable(); } catch (Exception exception) { Debug.LogException(exception, this); }
                try { onDestroy?.Invoke(self); } catch (Exception exception) { Debug.LogException(exception, this); }
                awake = start = onEnable = onDisable = onDestroy = null;
                update = fixedUpdate = lateUpdate = null;
                self.Dispose();
                self = null;
                runtime?.Unregister(this);
                runtime = null;
            }
            finally { unbinding = false; }
        }
    }
}
