using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace XFramework
{
    /// <summary>通用存档槽管理。创建/读取不会跳转界面或启动游戏。</summary>
    public class SaveGameManager : MonoSingleton<SaveGameManager>, IGameInitialized
    {
        public const string SaveFolderName = "GameSaveData";
        private readonly List<ISaveable> saveables = new();
        private JsonSaveStore store;
        private GameSaveData currentData;
        private Action<List<UserSaveSummary>> usersChanged;
        public List<UserSaveSummary> Users { get; private set; } = new();
        public UserSaveSummary CurUserSaveSummary { get; private set; }

        public UniTask Initialized()
        {
            if (store != null) return UniTask.CompletedTask;
            store = new JsonSaveStore(System.IO.Path.Combine(Application.persistentDataPath, SaveFolderName));
            Users = store.List();
            usersChanged?.Invoke(Users);
            return UniTask.CompletedTask;
        }

        public void RegisterSaveable(ISaveable saveable)
        {
            if (saveable == null) throw new ArgumentNullException(nameof(saveable));
            if (!saveables.Contains(saveable)) saveables.Add(saveable);
        }
        public void UnregisterSaveable(ISaveable saveable) => saveables.Remove(saveable);

        public void CreateUser(int id, string userName)
        {
            EnsureInitialized();
            if (store.Exists(id)) throw new InvalidOperationException($"存档槽 {id} 已存在，不能用新建操作覆盖。");
            var summary = new UserSaveSummary { UserID = id, UserName = userName, CreateTime = DateTime.UtcNow };
            var data = GameSaveData.Create();
            store.Write(summary, data);
            CurUserSaveSummary = summary;
            currentData = data;
            NotifyLoaded();
            RefreshUsers();
        }

        public void Load(UserSaveSummary summary)
        {
            EnsureInitialized();
            if (summary == null) throw new ArgumentNullException(nameof(summary));
            var slot = store.Read(summary.UserID);
            CurUserSaveSummary = slot.Summary;
            currentData = slot.Data;
            NotifyLoaded();
        }

        public void Save()
        {
            EnsureInitialized();
            if (CurUserSaveSummary == null || currentData == null)
                throw new InvalidOperationException("请先创建或读取存档槽。");
            CollectData();
            store.Write(CurUserSaveSummary, currentData);
            RefreshUsers();
        }

        public void SaveUser(int id, UserSaveSummary summary)
        {
            EnsureInitialized();
            if (summary == null) throw new ArgumentNullException(nameof(summary));
            if (currentData == null) throw new InvalidOperationException("请先创建或读取存档槽。");
            var target = summary.Clone();
            target.UserID = id;
            CollectData();
            store.Write(target, currentData);
            CurUserSaveSummary = target;
            RefreshUsers();
        }

        public void Delete(int id) => DeleteUser(id);
        public void DeleteUser(int id)
        {
            EnsureInitialized();
            store.Delete(id);
            if (CurUserSaveSummary?.UserID == id) { CurUserSaveSummary = null; currentData = null; }
            RefreshUsers();
        }

        public void RegisterUsersChange(Action<List<UserSaveSummary>> callback)
        {
            usersChanged += callback;
            callback?.Invoke(Users);
        }
        public void UnregisterUsersChange(Action<List<UserSaveSummary>> callback) => usersChanged -= callback;

        public UniTask Release()
        {
            store = null;
            currentData = null;
            CurUserSaveSummary = null;
            Users.Clear();
            saveables.Clear();
            usersChanged = null;
            return UniTask.CompletedTask;
        }

        private void EnsureInitialized()
        {
            if (store == null) throw new InvalidOperationException("SaveGameManager 尚未初始化。");
        }
        private void RefreshUsers() { Users = store.List(); usersChanged?.Invoke(Users); }
        private void CollectData() { foreach (var item in LiveSaveables()) item.SaveData(currentData); }
        private void NotifyLoaded() { foreach (var item in LiveSaveables()) item.LoadData(currentData); }
        private ISaveable[] LiveSaveables()
        {
            saveables.RemoveAll(item => item == null || item is UnityEngine.Object obj && obj == null);
            return saveables.ToArray();
        }
    }
}
