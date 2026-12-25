using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace XFramework
{
    public sealed class LuaManager : MonoSingleton<LuaManager>, IGameInitialized
    {
        [SerializeField] private bool useEditorSources = true;
        [SerializeField] private string entryModule = "Main";
        private readonly CancellationTokenSource lifetime = new();
        private AsyncLazy initialization;
        private bool initializing;
        private bool released;
        private float nextTick;
        public LuaRuntime Runtime { get; private set; }
        public bool IsReady => Runtime != null && Runtime.IsStarted;

        public UniTask Initialized()
        {
            if (released) throw new ObjectDisposedException(nameof(LuaManager));
            if (!initializing)
            {
                initializing = true;
                initialization = new AsyncLazy(() => InitializeCore(lifetime.Token));
            }
            return initialization.Task;
        }

        private async UniTask InitializeCore(CancellationToken token)
        {
            bool fromSource = false;
#if UNITY_EDITOR
            fromSource = useEditorSources;
#endif
            Dictionary<string, byte[]> modules = fromSource ? null : await LoadModules(token);
            token.ThrowIfCancellationRequested();
            Runtime = new LuaRuntime(new LuaFileLoader(fromSource, modules));
            Runtime.Start(entryModule);
        }

        private static async UniTask<Dictionary<string, byte[]>> LoadModules(CancellationToken token)
        {
            var modules = new Dictionary<string, byte[]>(StringComparer.Ordinal);
            AsyncOperationHandle<IList<IResourceLocation>> locations =
                Addressables.LoadResourceLocationsAsync(LuaPaths.Label, typeof(TextAsset));
            try
            {
                await locations.ToUniTask();
                token.ThrowIfCancellationRequested();
                string prefix = LuaPaths.OutputRoot + "/";
                foreach (IResourceLocation location in locations.Result)
                {
                    string key = location.PrimaryKey;
                    if (!key.StartsWith(prefix, StringComparison.Ordinal) || !key.EndsWith(LuaPaths.Extension, StringComparison.Ordinal))
                        throw new InvalidOperationException($"Unexpected Lua address: {key}. Export Lua sources again.");
                    string module = LuaPaths.NormalizeModule(key.Substring(prefix.Length, key.Length - prefix.Length - LuaPaths.Extension.Length));
                    AsyncOperationHandle<TextAsset> handle = Addressables.LoadAssetAsync<TextAsset>(location);
                    try
                    {
                        TextAsset asset = await handle.ToUniTask();
                        token.ThrowIfCancellationRequested();
                        modules.Add(module, asset.bytes);
                    }
                    finally { if (handle.IsValid()) Addressables.Release(handle); }
                }
                if (modules.Count == 0) throw new InvalidOperationException("No Lua modules found. Run Tools/UnityFramework/Lua/Export Lua Sources.");
                return modules;
            }
            finally { if (locations.IsValid()) Addressables.Release(locations); }
        }

        private void Update()
        {
            if (!IsReady) return;
            Runtime.Update(Time.deltaTime);
            if (Time.unscaledTime < nextTick) return;
            nextTick = Time.unscaledTime + 1f;
            Runtime.Tick();
        }
        private void FixedUpdate() { if (IsReady) Runtime.FixedUpdate(Time.fixedDeltaTime); }
        private void LateUpdate() { if (IsReady) Runtime.LateUpdate(Time.deltaTime); }
        public void Publish(string topic, int value) => Runtime?.Publish(topic, value);

        public UniTask Release()
        {
            released = true;
            lifetime.Cancel();
            Runtime?.Dispose();
            Runtime = null;
            return UniTask.CompletedTask;
        }

        protected override void OnDestroy()
        {
            try { Release(); }
            finally { lifetime.Dispose(); base.OnDestroy(); }
        }
    }
}
