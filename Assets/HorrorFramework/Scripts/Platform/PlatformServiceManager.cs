using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
#if STEAMWORKS_NET
using Steamworks;
#endif
using HorrorFramework.Core;

namespace HorrorFramework.Platform
{
    public enum DistributionPlatform
    {
        StandaloneLocal,
        ItchIo,
        Steam
    }

    public static class TrilogyAchievements
    {
        public const string MirrorCreated = "ACH_MIRROR_CREATED";
        public const string Jilid1Complete = "ACH_JILID1_COMPLETE";
        public const string FirstStitch = "ACH_FIRST_STITCH";
        public const string SecretBehindThrone = "ACH_SECRET_BEHIND_THRONE";
        public const string Jilid2Complete = "ACH_JILID2_COMPLETE";
        public const string MemoryKeeper = "ACH_MEMORY_KEEPER";
        public const string EndingWhite = "ACH_ENDING_WHITE";
        public const string EndingBlack = "ACH_ENDING_BLACK";
        public const string EndingKintsugi = "ACH_ENDING_KINTSUGI";
        public const string SurvivorNoDeath = "ACH_SURVIVOR_NO_DEATH";

        public static readonly Dictionary<string, (string Title, string Description)> Catalog =
            new Dictionary<string, (string, string)>
            {
                { MirrorCreated, ("Wajah Baru", "Menyusun wajah sempurna pertama di cermin kamar mandi (Jilid I).") },
                { Jilid1Complete, ("Dasar Lubang", "Menyelesaikan Jilid I: Bengkel Porselen.") },
                { FirstStitch, ("Luka Sebagai Kunci", "Menjahit kembali bagian diri pertama di bawah lantai (Jilid II).") },
                { SecretBehindThrone, ("Di Balik Takhta", "Menyingkap kebenaran asal-usul Aksa di balik pintu berkarat.") },
                { Jilid2Complete, ("Langit-Langit yang Runtuh", "Menyelesaikan Jilid II: Para Penghuni Bawah Lantai.") },
                { MemoryKeeper, ("Penjaga Ingatan", "Menyelamatkan seluruh Jangkar Ingatan dari Gelombang Putih (Jilid III).") },
                { EndingWhite, ("Ketenangan Tanpa Jiwa", "Mencapai Ending 1: Putih (Dominasi Aksa).") },
                { EndingBlack, ("Tenggelam dalam Lumpur", "Mencapai Ending 2: Hitam (Dominasi Ampas).") },
                { EndingKintsugi, ("Retakan Emas", "Mencapai True Ending: Rumah Tanpa Dinding (Manusia yang Utuh).") },
                { SurvivorNoDeath, ("Melampaui Rasa Takut", "Menyelesaikan satu jilid tanpa pernah mati.") }
            };
    }

    [Serializable]
    internal class LocalAchievementProfile
    {
        public string gameVersion;
        public List<string> unlockedIds = new List<string>();
    }

    /// <summary>
    /// Unified Platform Integration Service for Steam (via optional STEAMWORKS_NET define)
    /// and itch.io / Standalone builds (local atomic JSON+.bak achievements & itch app detection).
    /// Zero external dependencies required to compile; drop in Steamworks.NET & add STEAMWORKS_NET symbol to activate Steam API!
    /// </summary>
    public class PlatformServiceManager : MonoBehaviour
    {
        public static PlatformServiceManager Instance { get; private set; }

        private const string AchievementsFileName = "trilogy_achievements.json";
        private static string ProfilePath => Path.Combine(Application.persistentDataPath, AchievementsFileName);
        private static string ProfileBackupPath => Path.Combine(Application.persistentDataPath, AchievementsFileName + ".bak");

        public DistributionPlatform ActivePlatform { get; private set; } = DistributionPlatform.StandaloneLocal;
        public string PlatformDisplayName { get; private set; } = "Standalone PC";
        public string PlayerDisplayName { get; private set; } = "Nara";
        public bool IsSteamInitialized { get; private set; }

        public int UnlockedCount => _unlocked.Count;
        public int TotalAchievementCount => TrilogyAchievements.Catalog.Count;

        public event Action<string, string> OnAchievementUnlocked;

        private readonly HashSet<string> _unlocked = new HashSet<string>();

        public static PlatformServiceManager EnsureInstance()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("PlatformServiceManager");
            DontDestroyOnLoad(go);
            Instance = go.AddComponent<PlatformServiceManager>();
            return Instance;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadLocalAchievements();
            InitializePlatformBackend();
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            if (Instance == this)
            {
#if STEAMWORKS_NET
                if (IsSteamInitialized)
                {
                    SteamAPI.Shutdown();
                    IsSteamInitialized = false;
                }
#endif
                Instance = null;
            }
        }

        private void Update()
        {
#if STEAMWORKS_NET
            if (IsSteamInitialized)
            {
                SteamAPI.RunCallbacks();
            }
#endif
        }

        private void InitializePlatformBackend()
        {
#if STEAMWORKS_NET
            try
            {
                if (SteamAPI.Init())
                {
                    IsSteamInitialized = true;
                    ActivePlatform = DistributionPlatform.Steam;
                    PlatformDisplayName = "Steam";
                    PlayerDisplayName = SteamFriends.GetPersonaName();
                    SteamUserStats.RequestCurrentStats();
                    Debug.Log($"[PlatformService] Steam initialized for user: {PlayerDisplayName}");
                    return;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[PlatformService] Steam init unavailable ({ex.Message}); falling back to Standalone/itch.io.");
            }
#endif
            // Detect itch.io desktop app launch environment variables (WHARF / ITCHIO)
            bool launchedViaItch = !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ITCHIO_API_KEY"))
                                   || !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ITCHIO_APP_DATA"));
            if (launchedViaItch)
            {
                ActivePlatform = DistributionPlatform.ItchIo;
                PlatformDisplayName = "itch.io App";
            }
            else
            {
                ActivePlatform = DistributionPlatform.StandaloneLocal;
                PlatformDisplayName = "Standalone PC / itch.io";
            }
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            string status = scene.name switch
            {
                SceneTransitionManager.SceneHub => "Di Menu Utama — Rumah Tanpa Dinding",
                SceneTransitionManager.SceneJilid1 => "Jilid I: Bengkel Porselen",
                SceneTransitionManager.SceneJilid2 => "Jilid II: Para Penghuni Bawah Lantai",
                SceneTransitionManager.SceneJilid3 => "Jilid III: Rumah Tanpa Dinding",
                _ => "Menjelajahi Rumah Pikiran"
            };
            SetRichPresence(status);
        }

        public void SetRichPresence(string statusText)
        {
#if STEAMWORKS_NET
            if (IsSteamInitialized)
            {
                SteamFriends.SetRichPresence("status", statusText);
            }
#endif
        }

        public bool IsAchievementUnlocked(string achievementId)
        {
            return !string.IsNullOrEmpty(achievementId) && _unlocked.Contains(achievementId);
        }

        public void UnlockAchievement(string achievementId)
        {
            if (string.IsNullOrEmpty(achievementId)) return;
            if (_unlocked.Contains(achievementId)) return;

            _unlocked.Add(achievementId);
            SaveLocalAchievements();

#if STEAMWORKS_NET
            if (IsSteamInitialized)
            {
                SteamUserStats.SetAchievement(achievementId);
                SteamUserStats.StoreStats();
            }
#endif

            string title = TrilogyAchievements.Catalog.TryGetValue(achievementId, out var meta)
                ? meta.Title
                : achievementId;

            Debug.Log($"[PlatformService] Achievement Unlocked [{ActivePlatform}]: {achievementId} — {title}");
            GameManager.Instance?.ShowToast($"[TROFI TERBUKA] {title}");
            OnAchievementUnlocked?.Invoke(achievementId, title);
        }

        private void LoadLocalAchievements()
        {
            string json = TryReadText(ProfilePath) ?? TryReadText(ProfileBackupPath);
            if (string.IsNullOrWhiteSpace(json)) return;

            try
            {
                var profile = JsonUtility.FromJson<LocalAchievementProfile>(json);
                if (profile != null && profile.unlockedIds != null)
                {
                    foreach (string id in profile.unlockedIds)
                    {
                        if (!string.IsNullOrEmpty(id)) _unlocked.Add(id);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[PlatformService] Could not parse local achievements ({ex.Message}).");
            }
        }

        private void SaveLocalAchievements()
        {
            try
            {
                var profile = new LocalAchievementProfile
                {
                    gameVersion = GameVersion.SemanticVersion,
                    unlockedIds = new List<string>(_unlocked)
                };
                string json = JsonUtility.ToJson(profile, true);
                if (File.Exists(ProfilePath))
                {
                    File.Copy(ProfilePath, ProfileBackupPath, overwrite: true);
                }
                File.WriteAllText(ProfilePath, json, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[PlatformService] Could not save achievements: {ex.Message}");
            }
        }

        private static string TryReadText(string path)
        {
            try
            {
                return File.Exists(path) ? File.ReadAllText(path, Encoding.UTF8) : null;
            }
            catch
            {
                return null;
            }
        }
    }
}
