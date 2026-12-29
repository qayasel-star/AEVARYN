using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace AEVARYN.Save
{
    public sealed class LocalSaveService
    {
        private const string SaveFileName = "aevaryn_save.json";
        private const string BackupFileName = "aevaryn_save.backup.json";
        private const string TempFileName = "aevaryn_save.tmp";
        private const string HashFileName = "aevaryn_save.sha256";

        private string Root => Application.persistentDataPath;
        private string SavePath => Path.Combine(Root, SaveFileName);
        private string BackupPath => Path.Combine(Root, BackupFileName);
        private string TempPath => Path.Combine(Root, TempFileName);
        private string HashPath => Path.Combine(Root, HashFileName);

        public bool TrySave(GameSaveData data, out string error)
        {
            error = null;
            if (data == null) { error = "Save data is null."; return false; }

            try
            {
                Directory.CreateDirectory(Root);
                data.SchemaVersion = GameSaveData.CurrentSchemaVersion;
                data.SavedAtUtcTicks = DateTime.UtcNow.Ticks;
                if (string.IsNullOrWhiteSpace(data.SaveId)) data.SaveId = Guid.NewGuid().ToString("N");

                string json = JsonUtility.ToJson(data, true);
                string hash = ComputeHash(json);
                File.WriteAllText(TempPath, json, Encoding.UTF8);

                if (File.Exists(SavePath))
                    File.Copy(SavePath, BackupPath, true);

                if (File.Exists(SavePath)) File.Delete(SavePath);
                File.Move(TempPath, SavePath);
                File.WriteAllText(HashPath, hash, Encoding.UTF8);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                TryDelete(TempPath);
                return false;
            }
        }

        public bool TryLoad(out GameSaveData data, out string error)
        {
            data = null;
            error = null;
            try
            {
                if (!File.Exists(SavePath))
                {
                    if (!File.Exists(BackupPath)) { error = "No save file exists."; return false; }
                    return TryLoadBackup(out data, out error);
                }

                string json = File.ReadAllText(SavePath, Encoding.UTF8);
                if (!File.Exists(HashPath) ||
                    !string.Equals(File.ReadAllText(HashPath, Encoding.UTF8).Trim(), ComputeHash(json), StringComparison.Ordinal))
                    return TryLoadBackup(out data, out error);

                data = JsonUtility.FromJson<GameSaveData>(json);
                if (data == null || data.SchemaVersion > GameSaveData.CurrentSchemaVersion)
                {
                    data = null;
                    error = "Save schema is invalid or newer than this game version.";
                    return false;
                }
                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }

        private bool TryLoadBackup(out GameSaveData data, out string error)
        {
            data = null;
            error = null;
            try
            {
                if (!File.Exists(BackupPath)) { error = "Save is damaged and no backup exists."; return false; }
                data = JsonUtility.FromJson<GameSaveData>(File.ReadAllText(BackupPath, Encoding.UTF8));
                if (data == null || data.SchemaVersion > GameSaveData.CurrentSchemaVersion)
                {
                    data = null;
                    error = "Backup schema is invalid.";
                    return false;
                }
                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }

        private static string ComputeHash(string value)
        {
            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(value));
                var builder = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash) builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        private static void TryDelete(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); }
            catch { /* Preserve the original save error. */ }
        }
    }
}
