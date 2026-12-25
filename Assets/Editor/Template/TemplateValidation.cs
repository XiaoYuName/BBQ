using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;
using XFramework;
using AudioConfiguration = XFramework.AudioConfiguration;

/// <summary>在 Unity 的实际运行时执行回归检查，结果写入 Logs，不操作正式存档。</summary>
public static class TemplateValidation
{
    [Serializable]
    public sealed class Report
    {
        public string mode;
        public string utc;
        public int passed;
        public List<string> checks = new();
    }

    [MenuItem("Tools/UnityFramework/Run Edit Checks")]
    public static void RunEditMenu() => Debug.Log(JsonConvert.SerializeObject(RunEditChecks(), Formatting.Indented));

    public static Report RunEditChecks()
    {
        if (Application.isPlaying) throw new InvalidOperationException("请先退出 Play Mode。");
        var report = new Report { mode = "EditMode", utc = DateTime.UtcNow.ToString("O") };
        string directory = Path.Combine(Path.GetFullPath("Temp"), "FrameworkSaveTests-" + Guid.NewGuid().ToString("N"));
        try
        {
            var store = new JsonSaveStore(directory);
            Check(store.List().Count == 0 && !Directory.Exists(directory), "empty store does not create files", report);
            var summary = new UserSaveSummary { UserID = 3, UserName = "测试槽", CreateTime = DateTime.UtcNow };
            store.Write(summary, GameSaveData.Create());
            var slot = store.Read(3);
            Check(slot.Summary.UserName == "测试槽" && slot.Data.Version == GameSaveData.SaveVersion, "save round trip", report);
            summary.UserName = "updated";
            store.Write(summary, GameSaveData.Create());
            Check(store.Read(3).Summary.UserName == "updated" && File.Exists(Path.Combine(directory, "slot-3.json.bak")), "atomic replacement retains previous save", report);
            var clone = summary.Clone();
            clone.UserID = 1;
            store.Write(clone, GameSaveData.Create());
            Check(summary.UserID == 3 && store.List().Select(s => s.UserID).SequenceEqual(new[] { 1, 3 }), "save-as keeps source slot and sorted index", report);
            Expect<ArgumentOutOfRangeException>(() => store.Read(-1), "negative slot rejected", report);
            Expect<FileNotFoundException>(() => store.Read(42), "missing save rejected", report);
            string badPath = Path.Combine(directory, "slot-8.json");
            File.WriteAllText(badPath, "{bad json");
            Expect<JsonException>(() => store.Read(8), "corrupt save rejected", report);
            Check(File.ReadAllText(badPath) == "{bad json", "corrupt save remains untouched", report);
            File.Delete(badPath);
            string future = Path.Combine(directory, "slot-9.json");
            File.WriteAllText(future, "{\"Summary\":{\"UserID\":9},\"Data\":{\"Version\":999}}");
            Expect<InvalidDataException>(() => store.Read(9), "future save version rejected", report);
            store.Delete(3);
            Check(!File.Exists(Path.Combine(directory, "slot-3.json")) && !File.Exists(Path.Combine(directory, "slot-3.json.bak")), "delete removes slot and recovery file", report);
            Check(RandomWeightUtility.GetRandomByWeight(new[] { 0, int.MaxValue, 0 }, x => x) == int.MaxValue, "zero weights excluded", report);
            Check(RandomWeightUtility.GetRandomListByWeightNoRepeat(new[] { 1, 2, 3 }, 10, x => int.MaxValue).Distinct().Count() == 3, "large weights and draw without replacement", report);
            ValidateProject(report);
            return SaveReport(report);
        }
        finally
        {
            // This path is constructed under this project's Temp with a unique test-only name.
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }
    }

    public static async UniTask<Report> RunPlayChecks()
    {
        if (!Application.isPlaying) throw new InvalidOperationException("请先进入 Play Mode。");
        var report = new Report { mode = "PlayMode", utc = DateTime.UtcNow.ToString("O") };
        var manager = GameManager.Instance;
        await manager.Initialized();
        Check(manager.IsReady && manager.InitializationError == null, "framework initialized", report);
        await manager.Initialized();
        await PlayerInputManager.Instance.Initialized();
        Check(UnityEngine.Object.FindObjectsByType<GameManager>().Length == 1, "repeated initialization keeps one manager", report);
        var input = PlayerInputManager.Instance;
        var field = typeof(PlayerInputManager).GetField("OnEsc", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        Check(((Delegate)field.GetValue(input)).GetInvocationList().Count(d => d.Method.Name == "CloseTopUIOnCancelInput") == 1, "cancel input subscribed once", report);
        var loader = AssetsManager.Instance;
        const string configPath = "Assets/AddressableAssets/Remote/Configs/Audio/AudioConfiguration.asset";
        AudioConfiguration first = null;
        loader.LoadAssetsAsync<AudioConfiguration>(configPath, value => { first = value; loader.FreeAsset(configPath); });
        await UniTask.WaitUntil(() => first != null).Timeout(TimeSpan.FromSeconds(10));
        var second = await loader.LoadAssetsUniTask<AudioConfiguration>(configPath);
        Check(second == first, "load callback may release its own reference", report);
        loader.FreeAsset(configPath);
        const string prefabPath = "Assets/AddressableAssets/Remote/Prefabs/AudioItem/MusicSource.prefab";
        var a = loader.Instantiate(prefabPath);
        loader.FreeGameObject(a);
        var b = loader.Instantiate(prefabPath);
        Check(a == b && b.activeSelf, "object pool reuses live instance", report);
        loader.ReleaseGameObject(b);
        var parent = new GameObject("RegressionParent");
        var direct = new GameObjectLoader(prefabPath);
        var child = direct.Instantiate(parent.transform);
        Check(child != null && child.transform.parent == parent.transform, "first parented instantiate loads prefab", report);
        direct.ReleaseInstance(child);
        UnityEngine.Object.Destroy(parent);
        var ui = UnityEngine.Object.FindAnyObjectByType<TemplateWelcomeUI>();
        var button = ui.GetComponentInChildren<UnityEngine.UI.Button>();
        button.onClick.Invoke();
        Check(ui.GetComponentsInChildren<TMPro.TMP_Text>().Any(t => t.text.Contains("Clicks: 1")), "welcome button updates UI", report);
        ValidateProject(report);
        return SaveReport(report);
    }

    public static void StartPlayChecks() => RunPlayChecks().Forget(Debug.LogException);

    private static void ValidateProject(Report report)
    {
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).ToArray();
        Check(scenes.Length == 1 && scenes[0].path == "Assets/Scenes/Root/Root.unity", "single template build scene", report);
        var ui = AssetDatabase.LoadAssetAtPath<TextAsset>(UISystem.ConfigPath);
        Check(ui != null && new TbUIPageData(Newtonsoft.Json.Linq.JArray.Parse(ui.text)).DataList.Count == 0, "UI Luban table has no old game pages", report);
        var audio = AssetDatabase.LoadAssetAtPath<AudioConfiguration>("Assets/AddressableAssets/Remote/Configs/Audio/AudioConfiguration.asset");
        Check(audio != null && audio.DataList.Count == 0 && audio.XMixer != null, "audio configuration is empty with mixer preserved", report);
        foreach (string path in new[] { UISystem.ConfigPath, "Assets/AddressableAssets/Remote/Configs/Audio/AudioConfiguration.asset", "Assets/AddressableAssets/Remote/Prefabs/AudioItem/MusicSource.prefab", "Assets/AddressableAssets/Remote/Configs/LubanJson/tbexampleconfig.json" })
        {
            string guid = AssetDatabase.AssetPathToGUID(path);
            var entry = UnityEditor.AddressableAssets.AddressableAssetSettingsDefaultObject.Settings.FindAssetEntry(guid);
            Check(entry != null && entry.address == path, "Addressables entry: " + Path.GetFileName(path), report);
        }
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        Check(scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).All(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) == 0), "scene has no missing scripts", report);
    }

    private static void Check(bool condition, string name, Report report)
    {
        if (!condition) throw new InvalidOperationException("Regression failed: " + name);
        report.passed++;
        report.checks.Add(name);
    }

    private static void Expect<T>(Action action, string name, Report report) where T : Exception
    {
        try { action(); }
        catch (T) { Check(true, name, report); return; }
        throw new InvalidOperationException("Expected " + typeof(T).Name + ": " + name);
    }

    private static Report SaveReport(Report report)
    {
        Directory.CreateDirectory("Logs");
        File.WriteAllText("Logs/TemplateValidation-" + report.mode + ".json", JsonConvert.SerializeObject(report, Formatting.Indented));
        Debug.Log($"[TemplateValidation] {report.mode}: {report.passed} passed");
        return report;
    }
}
