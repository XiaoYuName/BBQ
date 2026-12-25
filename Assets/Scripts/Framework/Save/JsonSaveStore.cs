using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;

namespace XFramework
{
    [Serializable]
    public sealed class UserSaveSummary
    {
        public int UserID;
        public string UserName;
        public DateTime CreateTime;
        public UserSaveSummary Clone() => (UserSaveSummary)MemberwiseClone();
    }

    [Serializable]
    public sealed class SaveSlot
    {
        public UserSaveSummary Summary;
        public GameSaveData Data;
    }

    /// <summary>每个槽位单文件原子替换，摘要与正文一起提交；损坏文件不会自动覆盖。</summary>
    public sealed class JsonSaveStore
    {
        private readonly string directory;
        private readonly JsonSerializerSettings settings = new()
        {
            Formatting = Formatting.Indented,
            TypeNameHandling = TypeNameHandling.None,
            DateTimeZoneHandling = DateTimeZoneHandling.Utc
        };

        public JsonSaveStore(string directory)
        {
            if (string.IsNullOrWhiteSpace(directory)) throw new ArgumentException("存档目录不能为空。", nameof(directory));
            this.directory = Path.GetFullPath(directory);
        }

        public SaveSlot Read(int id)
        {
            var slot = JsonConvert.DeserializeObject<SaveSlot>(File.ReadAllText(PathFor(id)), settings);
            if (slot?.Summary == null || slot.Data == null || slot.Summary.UserID != id)
                throw new InvalidDataException($"存档槽 {id} 数据不完整。");
            if (slot.Data.Version != GameSaveData.SaveVersion)
                throw new InvalidDataException($"不支持存档版本 {slot.Data.Version}，当前版本 {GameSaveData.SaveVersion}。");
            return slot;
        }

        public bool Exists(int id) => File.Exists(PathFor(id));

        public List<UserSaveSummary> List()
        {
            if (!Directory.Exists(directory)) return new List<UserSaveSummary>();
            var result = new List<UserSaveSummary>();
            foreach (string path in Directory.GetFiles(directory, "slot-*.json"))
            {
                if (!int.TryParse(Path.GetFileNameWithoutExtension(path).Substring(5), out int id) || id < 0) continue;
                try { result.Add(Read(id).Summary); }
                catch (Exception error) when (error is JsonException || error is IOException)
                {
                    UnityEngine.Debug.LogWarning($"存档槽 {id} 无法读取，原文件保留：{error.Message}");
                }
            }
            return result.OrderBy(item => item.UserID).ToList();
        }

        public void Write(UserSaveSummary summary, GameSaveData data)
        {
            if (summary == null) throw new ArgumentNullException(nameof(summary));
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (data.Version != GameSaveData.SaveVersion) throw new InvalidDataException("存档版本不匹配。");
            string path = PathFor(summary.UserID);
            string json = JsonConvert.SerializeObject(new SaveSlot { Summary = summary, Data = data }, settings);
            Directory.CreateDirectory(directory);
            string temporary = path + ".tmp";
            try
            {
                using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    byte[] bytes = new UTF8Encoding(false).GetBytes(json);
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush(true);
                }
                if (File.Exists(path)) File.Replace(temporary, path, path + ".bak");
                else File.Move(temporary, path);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }

        public void Delete(int id)
        {
            string path = PathFor(id);
            File.Delete(path);
            File.Delete(path + ".bak");
        }

        private string PathFor(int id)
        {
            if (id < 0) throw new ArgumentOutOfRangeException(nameof(id));
            return Path.Combine(directory, $"slot-{id}.json");
        }
    }
}
