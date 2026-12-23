using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace HorrorFramework.Core
{
    [Serializable]
    public class GameSaveData
    {
        public int saveSchemaVersion = GameVersion.SaveSchemaVersion;
        public string gameVersion = GameVersion.SemanticVersion;
        public string sceneName;
        public string timestampUtc;
        public string checkpointName;

        // Integrity checksum (SHA-256 hex of canonical core payload)
        public string integrityHash;

        // Player state
        public Vector3 playerPosition;
        public float playerYaw;
        public int playerHealth = 3;
        public float playerStamina = 100f;
        public float flashlightBattery = 100f;
        public bool flashlightOn = true;

        // Inventory & Notes
        public List<string> inventoryItemIds = new List<string>();
        public List<string> collectedPickupIds = new List<string>();
        public List<string> collectedNoteIds = new List<string>();
        public List<string> triggeredCheckpointIds = new List<string>();

        // World objectives
        public int insertedFuses = 0;
        public bool generatorActivated = false;
        public List<string> openedDoorIds = new List<string>();

        // AI state
        public bool hasAiState = false;
        public Vector3 stalkerPosition;
        public float directorMenace = 20f;
    }

    public enum SaveReadStatus
    {
        None,
        SuccessPrimary,
        RecoveredFromBackup,
        CorruptedAll
    }

    /// <summary>
    /// Hardened JSON checkpoint persistence with:
    /// - Atomic write (.tmp -> rotate primary to .bak -> promote .tmp to primary)
    /// - SHA-256 integrity hash + coordinate/stat sanity validation
    /// - Automatic corruption recovery from .bak backup file
    /// - Forward schema migration (v1 -> v2) without losing player progress
    /// </summary>
    public static class SaveSystem
    {
        private const string SaveFileName = "horror_checkpoint_save.json";
        private const string BackupFileName = "horror_checkpoint_save.json.bak";
        private const string TempFileName = "horror_checkpoint_save.json.tmp";

        public static string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);
        public static string BackupPath => Path.Combine(Application.persistentDataPath, BackupFileName);
        private static string TempPath => Path.Combine(Application.persistentDataPath, TempFileName);

        public static SaveReadStatus LastReadStatus { get; private set; } = SaveReadStatus.None;
        public static bool LastLoadRecoveredFromBackup => LastReadStatus == SaveReadStatus.RecoveredFromBackup;

        public static bool HasSave()
        {
            return File.Exists(SavePath) || File.Exists(BackupPath);
        }

        public static bool WriteSave(GameSaveData data)
        {
            if (data == null) return false;

            try
            {
                string dir = Path.GetDirectoryName(SavePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                SanitizeAndStamp(data);
                string json = JsonUtility.ToJson(data, true);
                if (string.IsNullOrWhiteSpace(json))
                {
                    Debug.LogError("[SaveSystem] Serialization produced empty JSON; aborting write.");
                    return false;
                }

                // 1. Write to temporary file first so a mid-write crash/power loss never corrupts the main save
                File.WriteAllText(TempPath, json, Encoding.UTF8);

                // 2. Verify temporary file is readable & passes validation before touching main/backup
                if (!TryParseAndValidate(File.ReadAllText(TempPath, Encoding.UTF8), out _, out string verifyErr))
                {
                    Debug.LogError($"[SaveSystem] Temp file verification failed ({verifyErr}); aborting write.");
                    SafeDeleteFile(TempPath);
                    return false;
                }

                // 3. Rotate existing valid primary save to .bak before replacing
                if (File.Exists(SavePath))
                {
                    if (TryParseAndValidate(File.ReadAllText(SavePath, Encoding.UTF8), out _, out _))
                    {
                        File.Copy(SavePath, BackupPath, overwrite: true);
                    }
                }

                // 4. Atomically promote .tmp -> primary .json
                if (File.Exists(SavePath))
                {
                    File.Delete(SavePath);
                }
                File.Move(TempPath, SavePath);

                // 5. Ensure at least one .bak exists even on the very first save
                if (!File.Exists(BackupPath))
                {
                    File.Copy(SavePath, BackupPath, overwrite: true);
                }

                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveSystem] Failed to write save file: {ex.Message}");
                SafeDeleteFile(TempPath);
                return false;
            }
        }

        public static GameSaveData ReadSave()
        {
            LastReadStatus = SaveReadStatus.None;
            if (!HasSave()) return null;

            // Attempt 1: Primary save file
            if (File.Exists(SavePath))
            {
                try
                {
                    string json = File.ReadAllText(SavePath, Encoding.UTF8);
                    if (TryParseAndValidate(json, out GameSaveData primaryData, out string err))
                    {
                        bool migrated = MigrateIfNeeded(primaryData);
                        if (migrated)
                        {
                            WriteSave(primaryData);
                        }
                        LastReadStatus = SaveReadStatus.SuccessPrimary;
                        return primaryData;
                    }
                    Debug.LogWarning($"[SaveSystem] Primary save corrupted ({err}). Attempting .bak recovery...");
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[SaveSystem] Exception reading primary save ({ex.Message}). Attempting .bak recovery...");
                }
            }

            // Attempt 2: Anti-corruption .bak fallback
            if (File.Exists(BackupPath))
            {
                try
                {
                    string bakJson = File.ReadAllText(BackupPath, Encoding.UTF8);
                    if (TryParseAndValidate(bakJson, out GameSaveData backupData, out string bakErr))
                    {
                        MigrateIfNeeded(backupData);
                        // Self-heal primary save from verified backup
                        try
                        {
                            SanitizeAndStamp(backupData);
                            File.WriteAllText(SavePath, JsonUtility.ToJson(backupData, true), Encoding.UTF8);
                        }
                        catch (Exception healEx)
                        {
                            Debug.LogWarning($"[SaveSystem] Loaded .bak but could not rewrite primary: {healEx.Message}");
                        }

                        Debug.LogWarning("[SaveSystem] Successfully recovered checkpoint from backup (.bak)!");
                        LastReadStatus = SaveReadStatus.RecoveredFromBackup;
                        return backupData;
                    }
                    Debug.LogError($"[SaveSystem] Backup save (.bak) also failed validation: {bakErr}");
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[SaveSystem] Exception reading backup save (.bak): {ex.Message}");
                }
            }

            LastReadStatus = SaveReadStatus.CorruptedAll;
            return null;
        }

        public static string GetSaveSummary()
        {
            GameSaveData data = ReadSave();
            if (data == null) return string.Empty;
            string sceneTag = string.IsNullOrEmpty(data.sceneName) ? "Checkpoint" : data.sceneName;
            string recTag = LastLoadRecoveredFromBackup ? " [Dipulihkan dari .bak]" : string.Empty;
            return $"{sceneTag} — {data.checkpointName} (v{data.gameVersion}){recTag}";
        }

        public static void DeleteSave()
        {
            SafeDeleteFile(SavePath);
            SafeDeleteFile(BackupPath);
            SafeDeleteFile(TempPath);
            LastReadStatus = SaveReadStatus.None;
        }

        private static void SanitizeAndStamp(GameSaveData data)
        {
            data.saveSchemaVersion = GameVersion.SaveSchemaVersion;
            data.gameVersion = GameVersion.SemanticVersion;
            if (string.IsNullOrEmpty(data.timestampUtc))
            {
                data.timestampUtc = DateTime.UtcNow.ToString("o");
            }
            else
            {
                data.timestampUtc = DateTime.UtcNow.ToString("o");
            }

            data.inventoryItemIds ??= new List<string>();
            data.collectedPickupIds ??= new List<string>();
            data.collectedNoteIds ??= new List<string>();
            data.triggeredCheckpointIds ??= new List<string>();
            data.openedDoorIds ??= new List<string>();

            data.playerHealth = Mathf.Clamp(data.playerHealth, 1, 3);
            data.playerStamina = Mathf.Clamp(data.playerStamina, 0f, 100f);
            data.flashlightBattery = Mathf.Clamp(data.flashlightBattery, 0f, 100f);
            data.directorMenace = Mathf.Clamp(data.directorMenace, 0f, 100f);
            data.integrityHash = ComputeIntegrityHash(data);
        }

        private static bool MigrateIfNeeded(GameSaveData data)
        {
            if (data == null) return false;
            if (data.saveSchemaVersion < GameVersion.SaveSchemaVersion)
            {
                Debug.Log($"[SaveSystem] Migrating save schema v{data.saveSchemaVersion} -> v{GameVersion.SaveSchemaVersion}.");
                data.inventoryItemIds ??= new List<string>();
                data.collectedPickupIds ??= new List<string>();
                data.collectedNoteIds ??= new List<string>();
                data.triggeredCheckpointIds ??= new List<string>();
                data.openedDoorIds ??= new List<string>();
                data.saveSchemaVersion = GameVersion.SaveSchemaVersion;
                data.gameVersion = GameVersion.SemanticVersion;
                data.integrityHash = ComputeIntegrityHash(data);
                return true;
            }
            return false;
        }

        private static bool TryParseAndValidate(string json, out GameSaveData data, out string error)
        {
            data = null;
            error = null;

            if (string.IsNullOrWhiteSpace(json) || !json.TrimStart().StartsWith("{"))
            {
                error = "Empty or non-JSON content";
                return false;
            }

            try
            {
                data = JsonUtility.FromJson<GameSaveData>(json);
            }
            catch (Exception ex)
            {
                error = $"JSON parse error: {ex.Message}";
                return false;
            }

            if (data == null)
            {
                error = "Deserialized object is null";
                return false;
            }

            if (data.saveSchemaVersion <= 0 || data.saveSchemaVersion > GameVersion.SaveSchemaVersion + 10)
            {
                error = $"Invalid schema version ({data.saveSchemaVersion})";
                return false;
            }

            if (!IsFiniteVector(data.playerPosition) || float.IsNaN(data.playerYaw) || float.IsInfinity(data.playerYaw))
            {
                error = "Non-finite player transform";
                return false;
            }

            if (data.hasAiState && !IsFiniteVector(data.stalkerPosition))
            {
                error = "Non-finite Stalker transform";
                return false;
            }

            if (data.playerHealth < 0 || data.playerHealth > 20 || float.IsNaN(data.playerStamina) || float.IsNaN(data.flashlightBattery))
            {
                error = "Corrupted player vitals";
                return false;
            }

            // Schema v2+ enforces SHA-256 integrity hash verification
            if (data.saveSchemaVersion >= 2)
            {
                string expected = ComputeIntegrityHash(data);
                if (string.IsNullOrEmpty(data.integrityHash) || !string.Equals(data.integrityHash, expected, StringComparison.OrdinalIgnoreCase))
                {
                    error = "Integrity checksum mismatch";
                    return false;
                }
            }

            data.inventoryItemIds ??= new List<string>();
            data.collectedPickupIds ??= new List<string>();
            data.collectedNoteIds ??= new List<string>();
            data.triggeredCheckpointIds ??= new List<string>();
            data.openedDoorIds ??= new List<string>();

            return true;
        }

        public static string ComputeIntegrityHash(GameSaveData data)
        {
            if (data == null) return string.Empty;
            var ci = CultureInfo.InvariantCulture;
            string payload = string.Join("|",
                data.saveSchemaVersion.ToString(ci),
                data.sceneName ?? string.Empty,
                data.checkpointName ?? string.Empty,
                data.playerPosition.x.ToString("F3", ci),
                data.playerPosition.y.ToString("F3", ci),
                data.playerPosition.z.ToString("F3", ci),
                data.playerYaw.ToString("F2", ci),
                data.playerHealth.ToString(ci),
                data.playerStamina.ToString("F2", ci),
                data.flashlightBattery.ToString("F2", ci),
                data.flashlightOn ? "1" : "0",
                data.insertedFuses.ToString(ci),
                data.generatorActivated ? "1" : "0",
                (data.inventoryItemIds != null ? data.inventoryItemIds.Count : 0).ToString(ci),
                (data.collectedPickupIds != null ? data.collectedPickupIds.Count : 0).ToString(ci),
                (data.collectedNoteIds != null ? data.collectedNoteIds.Count : 0).ToString(ci),
                (data.openedDoorIds != null ? data.openedDoorIds.Count : 0).ToString(ci),
                data.hasAiState ? "1" : "0");

            using SHA256 sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(payload));
            var sb = new StringBuilder(bytes.Length * 2);
            for (int i = 0; i < bytes.Length; i++)
            {
                sb.Append(bytes[i].ToString("x2"));
            }
            return sb.ToString();
        }

        private static bool IsFiniteVector(Vector3 v)
        {
            return !(float.IsNaN(v.x) || float.IsNaN(v.y) || float.IsNaN(v.z)
                || float.IsInfinity(v.x) || float.IsInfinity(v.y) || float.IsInfinity(v.z));
        }

        private static void SafeDeleteFile(string path)
        {
            try
            {
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Could not delete '{path}': {ex.Message}");
            }
        }
    }
}
