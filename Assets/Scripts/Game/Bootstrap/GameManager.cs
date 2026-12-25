using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace XFramework
{
    /// <summary>模板装配入口。新项目在 Ready 后接入自己的业务流程。</summary>
    public sealed class GameManager : MonoOdinSingleton<GameManager>
    {
        [SerializeField] private AssetsLoadMode assetsLoadMode = AssetsLoadMode.LocalAssetDatabase;
        private readonly List<IGameInitialized> initializedServices = new();
        private CancellationTokenSource lifetime;
        private AsyncLazy initialization;
        private bool started;
        private bool released;
        public bool IsReady { get; private set; }
        public string InitializationError { get; private set; }
        public event Action Ready;

        protected override void Awake()
        {
            base.Awake();
            if (Instance != this) return;
            DontDestroyOnLoad(gameObject);
            lifetime = new CancellationTokenSource();
        }

        private void Start()
        {
            if (Instance == this) Initialized().Forget(Debug.LogException);
        }

        public UniTask Initialized()
        {
            if (released) throw new ObjectDisposedException(nameof(GameManager));
            if (!started)
            {
                started = true;
                initialization = new AsyncLazy(() => InitializeCore(lifetime.Token));
            }
            return initialization.Task;
        }

        private async UniTask InitializeCore(CancellationToken token)
        {
            try
            {
                AssetsManager.Instance.SetLoadMode(assetsLoadMode);
                await Addressables.InitializeAsync().ToUniTask(cancellationToken: token);
                await InitializeService(LanguageManager.Instance, token);
                await InitializeService(ResolutionManager.Instance, token);
                await InitializeService(AudioManager.Instance, token);
                await InitializeService(LubanManager.Instance, token);
                await InitializeService(UISystem.Instance, token);
                await InitializeService(SaveGameManager.Instance, token);
                await InitializeService(PlayerInputManager.Instance, token);
                await InitializeService(LuaManager.Instance, token);
                token.ThrowIfCancellationRequested();
                IsReady = true;
                Debug.Log("[UnityFramework] Ready");
                Ready?.Invoke();
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { }
            catch (Exception exception)
            {
                InitializationError = exception.Message;
                await Release();
                throw;
            }
        }

        private async UniTask InitializeService(IGameInitialized service, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (service == null) throw new InvalidOperationException("Root 场景缺少框架管理器。");
            initializedServices.Add(service);
            await service.Initialized();
            token.ThrowIfCancellationRequested();
        }

        public async UniTask Release()
        {
            if (released) return;
            released = true;
            IsReady = false;
            lifetime?.Cancel();
            for (int i = initializedServices.Count - 1; i >= 0; i--)
            {
                var service = initializedServices[i];
                if (service is UnityEngine.Object obj && obj == null) continue;
                try { await service.Release(); }
                catch (Exception exception) { Debug.LogException(exception); }
            }
            initializedServices.Clear();
            if (AssetsManager.HasInstance) AssetsManager.Instance.ReleaseAll();
            Ready = null;
        }

        private void OnApplicationQuit()
        {
            if (Instance == this) Release().Forget(Debug.LogException);
        }

        protected override void OnDestroy()
        {
            if (Instance == this)
            {
                Release().Forget(Debug.LogException);
                lifetime?.Dispose();
            }
            base.OnDestroy();
        }
    }
}
