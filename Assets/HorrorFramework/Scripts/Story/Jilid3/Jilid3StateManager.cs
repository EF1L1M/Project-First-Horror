using System;
using System.Collections.Generic;
using UnityEngine;
using HorrorFramework.Atmosphere;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Platform;
using HorrorFramework.Player;
using HorrorFramework.UI;

namespace HorrorFramework.Story.Jilid3
{
    public enum Jilid3Act
    {
        Prologue_DormRoom,
        Act1_FacelessCampus,
        Act2_HospitalWard,
        Act3_BehindTheThrone,
        Act4_FinalMirrorBoss,
        Ending_Resolved
    }

    public enum TrilogyEndingType
    {
        None,
        White_SoullessPeace,   // Bad Ending 1: Dominasi Aksa
        Black_DrownedInMud,    // Bad Ending 2: Dominasi Ampas
        GoldenCracks_Whole     // True Ending: Retakan Emas (Rumah Tanpa Dinding)
    }

    /// <summary>
    /// Orchestrates Jilid III: Rumah Tanpa Dinding — "Horror of Nothingness" & Meta-UI White Erasure.
    /// Tracks saved Memory Anchors, Hospital ECG rhythm, Mud slowdown, Behind-The-Throne Truth,
    /// and resolves all 3 Trilogy Endings (Putih, Hitam, Retakan Emas / Kintsugi).
    /// </summary>
    public class Jilid3StateManager : MonoBehaviour
    {
        public static Jilid3StateManager Instance { get; private set; }

        [Header("Scene References")]
        [SerializeField] private PlayerContext player;
        [SerializeField] private SubtitleUI subtitleUI;
        [SerializeField] private GameObject dormToCampusDoor;
        [SerializeField] private GameObject campusToHospitalDoor;
        [SerializeField] private GameObject hospitalToCathedralDoor;
        [SerializeField] private GameObject throneToFinalBossDoor;
        [SerializeField] private List<GameObject> wallsToDissolveForKintsugi = new List<GameObject>();
        [SerializeField] private List<GameObject> goldenCrackLines = new List<GameObject>();
        [SerializeField] private Transform morningWardSpawn;

        public Jilid3Act CurrentAct { get; private set; } = Jilid3Act.Prologue_DormRoom;
        public TrilogyEndingType ResolvedEnding { get; private set; } = TrilogyEndingType.None;
        public int SavedMemoryAnchors { get; private set; }
        public int RequiredAnchorsForTrueEnding { get; } = 2;
        public bool AmpasCalmedInHospital { get; private set; }
        public bool FoundAksaChildTruth { get; private set; }
        public bool IsInRisingMud { get; set; }

        /// <summary>
        /// 0 = normal perception, 1 = total White Erasure (Prosedur Putih) erasing colors, sound, and HUD UI!
        /// </summary>
        public float WhiteErasureLevel { get; private set; }
        public bool IsKintsugiActive { get; private set; }
        public bool CanUnlockTrueEnding => FoundAksaChildTruth && SavedMemoryAnchors >= RequiredAnchorsForTrueEnding;

        public float MudSpeedMultiplier => IsInRisingMud ? 0.46f : 1.0f;

        public event Action<Jilid3Act> OnActChanged;
        public event Action<TrilogyEndingType, string, string> OnEndingFinalized;

        private float _ecgTimer;
        private float _erasurePulseTarget;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            if (player == null) player = FindFirstObjectByType<PlayerContext>();
            if (subtitleUI == null) subtitleUI = FindFirstObjectByType<SubtitleUI>();
        }

        private void Start()
        {
            foreach (var g in goldenCrackLines) if (g != null) g.SetActive(false);
            SetAct(Jilid3Act.Prologue_DormRoom);
        }

        public void Configure(
            PlayerContext playerRef,
            SubtitleUI subUI,
            GameObject dormDoor,
            GameObject campusDoor,
            GameObject hospDoor,
            GameObject bossDoor,
            List<GameObject> dissolveWalls,
            List<GameObject> goldLines,
            Transform morningSpawn)
        {
            player = playerRef;
            subtitleUI = subUI;
            dormToCampusDoor = dormDoor;
            campusToHospitalDoor = campusDoor;
            hospitalToCathedralDoor = hospDoor;
            throneToFinalBossDoor = bossDoor;
            wallsToDissolveForKintsugi = dissolveWalls ?? new List<GameObject>();
            goldenCrackLines = goldLines ?? new List<GameObject>();
            morningWardSpawn = morningSpawn;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
                return;

            WhiteErasureLevel = Mathf.Lerp(WhiteErasureLevel, _erasurePulseTarget, Time.deltaTime * 2.2f);
            _erasurePulseTarget = Mathf.Max(0f, _erasurePulseTarget - Time.deltaTime * 0.05f);

            // Hospital Ward ECG Heartbeat Metronome (slows down as White Erasure increases!)
            if (CurrentAct == Jilid3Act.Act2_HospitalWard)
            {
                _ecgTimer -= Time.deltaTime;
                if (_ecgTimer <= 0f)
                {
                    _ecgTimer = AmpasCalmedInHospital ? 0.95f : Mathf.Lerp(1.1f, 2.6f, WhiteErasureLevel);
                    HorrorAudioManager.Instance?.PlayEcgBeep();
                }
            }
        }

        public void PushWhiteErasure(float targetLevel)
        {
            _erasurePulseTarget = Mathf.Clamp01(Mathf.Max(_erasurePulseTarget, targetLevel));
        }

        public void ReduceWhiteErasure(float amount)
        {
            _erasurePulseTarget = Mathf.Clamp01(_erasurePulseTarget - amount);
            WhiteErasureLevel = Mathf.Clamp01(WhiteErasureLevel - amount);
        }

        public void ShowSubtitle(string speaker, string line, float duration = 4.8f)
        {
            if (subtitleUI == null) subtitleUI = FindFirstObjectByType<SubtitleUI>();
            if (subtitleUI == null) return;

            Color col = speaker switch
            {
                "Aksa" => new Color(0.8f, 0.94f, 1f),
                "Aksa Kecil" => new Color(0.95f, 0.88f, 0.72f),
                "Ampas" => new Color(0.84f, 0.76f, 0.98f),
                "Nara" => new Color(1f, 0.95f, 0.78f),
                "Ibu" => new Color(1f, 0.82f, 0.65f),
                _ => Color.white
            };
            subtitleUI.ShowSubtitle(speaker, line, col, duration);
        }

        public void SetAct(Jilid3Act act)
        {
            CurrentAct = act;
            OnActChanged?.Invoke(act);

            switch (act)
            {
                case Jilid3Act.Prologue_DormRoom:
                    GameManager.Instance?.SetObjectiveText("Prolog (Kamar Kos — Usia 20): Angkat telepon berdering dari Ibu di atas meja.");
                    ShowSubtitle("Nara", "(Empat tahun sejak aku pingsan di kelas... suara hujan di luar tiba-tiba berhenti tanpa gema. Ponselku berdering — dari Ibu.)", 6.2f);
                    break;

                case Jilid3Act.Act1_FacelessCampus:
                    if (dormToCampusDoor != null) dormToCampusDoor.SetActive(false);
                    GameManager.Instance?.SetObjectiveText("Babak 1 (Lorong Kampus Tanpa Wajah): Kunci Jangkar Ingatan (0/3) sebelum Gelombang Putih menghapusnya!");
                    ShowSubtitle("Aksa", "Pembersihan sebagian tidak lagi cukup. Kali ini, kita hapus semuanya agar tenang selamanya.", 5.8f);
                    break;

                case Jilid3Act.Act2_HospitalWard:
                    if (campusToHospitalDoor != null) campusToHospitalDoor.SetActive(false);
                    GameManager.Instance?.SetObjectiveText("Babak 2 (Bangsal Sunyi): Terjang pasang lumpur hitam dan PELUK Ampas untuk menenangkannya!");
                    ShowSubtitle("Nara", "(Itu... tubuh asliku terbaring katatonik di ranjang rumah sakit. Ampas panik takut dilupakan — aku tidak boleh membakarnya lagi!)", 6.5f);
                    break;

                case Jilid3Act.Act3_BehindTheThrone:
                    if (hospitalToCathedralDoor != null) hospitalToCathedralDoor.SetActive(false);
                    HorrorAudioManager.Instance?.SetCathedralChoir(true, 0.35f);
                    GameManager.Instance?.SetObjectiveText("Babak 3 (Jantung Katedral): Buka Pintu Berkarat Terlarang di belakang takhta kosong Aksa.");
                    ShowSubtitle("Nara", "(Para Pengawas mematung retak... semua tenaga Aksa ditarik ke sini. Pintu berkarat di belakang takhta itu — aku harus membukanya.)", 6.2f);
                    break;

                case Jilid3Act.Act4_FinalMirrorBoss:
                    if (throneToFinalBossDoor != null) throneToFinalBossDoor.SetActive(false);
                    GameManager.Instance?.SetObjectiveText("Babak 4 (Cermin Terakhir): JANGAN menyerang Aksa — hancurkan Cermin Raksasa untuk mematahkan siklus!");
                    ShowSubtitle("Aksa", "Hentikan, Nara! Biar kuhapus semuanya agar kau tidak pernah lagi merasakan sakit!", 5.2f);
                    break;
            }
        }

        public void RegisterMemoryAnchorSaved(string anchorLabel)
        {
            SavedMemoryAnchors++;
            ReduceWhiteErasure(0.45f);
            HorrorAudioManager.Instance?.PlayPickup();
            GameManager.Instance?.ShowToast($"Jangkar Ingatan Terkunci ({SavedMemoryAnchors}/3): {anchorLabel}");
            if (SavedMemoryAnchors >= 3)
            {
                PlatformServiceManager.EnsureInstance().UnlockAchievement(TrilogyAchievements.MemoryKeeper);
            }

            if (SavedMemoryAnchors >= 2 && CurrentAct == Jilid3Act.Act1_FacelessCampus)
            {
                if (campusToHospitalDoor != null) campusToHospitalDoor.SetActive(false);
                GameManager.Instance?.SetObjectiveText($"Jangkar Ingatan ({SavedMemoryAnchors}/3) terselamatkan! Masuk ke Bangsal Rumah Sakit di ujung lorong.");
            }
            else if (CurrentAct == Jilid3Act.Act1_FacelessCampus)
            {
                GameManager.Instance?.SetObjectiveText($"Babak 1: Kunci Jangkar Ingatan ({SavedMemoryAnchors}/3) di Lorong Kampus Tanpa Wajah.");
            }
        }

        public void CompleteHospitalAmpasCalm()
        {
            AmpasCalmedInHospital = true;
            IsInRisingMud = false;
            ReduceWhiteErasure(0.5f);
            HorrorAudioManager.Instance?.PlayKintsugiWarmChord();
            ShowSubtitle("Nara", "\"Aku tidak akan membuangmu lagi, Ampas. Kamu bagian dariku. Tenanglah...\"", 5.2f);
            SetAct(Jilid3Act.Act3_BehindTheThrone);
            GameManager.Instance?.SaveCheckpoint("Jilid III - Jantung Katedral");
        }

        public void DiscoverAksaChildOrigin()
        {
            FoundAksaChildTruth = true;
            PlatformServiceManager.EnsureInstance().UnlockAchievement(TrilogyAchievements.SecretBehindThrone);
            HorrorAudioManager.Instance?.SetCathedralChoir(false, 0f);
            HorrorAudioManager.Instance?.PlayChildSob(player != null ? player.transform.position : Vector3.zero, 1.08f);
            ShowSubtitle("Aksa Kecil", "\"Tolong jangan biarkan aku disakiti lagi... buat aku kuat... buat aku tidak bisa merasakan apa-apa lagi...\"", 6.8f);
            GameManager.Instance?.ShowToast("KEBENARAN TERUNGKAP: Aksa adalah perisai anak 10 tahun yang ketakutan!");
            Invoke(nameof(AdvanceToFinalBoss), 6.5f);
        }

        private void AdvanceToFinalBoss()
        {
            SetAct(Jilid3Act.Act4_FinalMirrorBoss);
            GameManager.Instance?.SaveCheckpoint("Jilid III - Cermin Terakhir");
        }

        public void ResolveTrilogyEnding(TrilogyEndingType ending)
        {
            ResolvedEnding = ending;
            CurrentAct = Jilid3Act.Ending_Resolved;
            HorrorAudioManager.Instance?.SetCathedralChoir(false, 0f);
            HorrorAudioManager.Instance?.SetPianoMode(false, 0f);

            switch (ending)
            {
                case TrilogyEndingType.White_SoullessPeace:
                    PushWhiteErasure(1.0f);
                    ShowSubtitle("Nara", "(Prosedur Putih selesai. Di cermin kamar kos, senyumku sempurna — tapi mataku tidak bergerak dan tidak memantulkan cahaya apa pun.)", 6.5f);
                    Invoke(nameof(FinishWhiteEnding), 6.2f);
                    break;

                case TrilogyEndingType.Black_DrownedInMud:
                    ReduceWhiteErasure(1.0f);
                    RenderSettings.ambientLight = new Color(0.015f, 0.015f, 0.02f);
                    RenderSettings.fogColor = Color.black;
                    RenderSettings.fogDensity = 0.08f;
                    HorrorAudioManager.Instance?.PlayChildSob(Vector3.zero, 0.65f);
                    ShowSubtitle("Nara", "(Aksa hancur tanpa sisa... tirai kamar kos tertutup rapat. Ponsel terus berdering. Tanpa penahan, semua luka menenggelamkanku.)", 6.5f);
                    Invoke(nameof(FinishBlackEnding), 6.2f);
                    break;

                case TrilogyEndingType.GoldenCracks_Whole:
                    IsKintsugiActive = true;
                    ReduceWhiteErasure(1.0f);
                    HorrorAudioManager.Instance?.PlayKintsugiWarmChord();

                    // Kintsugi payoff: golden cracks glow, ALL walls & roofs dissolve into open sky ("Rumah Tanpa Dinding")!
                    foreach (var g in goldenCrackLines) if (g != null) g.SetActive(true);
                    foreach (var w in wallsToDissolveForKintsugi) if (w != null) w.SetActive(false);

                    RenderSettings.ambientLight = new Color(0.68f, 0.64f, 0.56f);
                    RenderSettings.fogColor = new Color(0.76f, 0.84f, 0.94f);
                    RenderSettings.fogDensity = 0.008f;
                    if (player != null && player.PlayerCamera != null)
                    {
                        player.PlayerCamera.backgroundColor = new Color(0.56f, 0.74f, 0.92f);
                    }

                    ShowSubtitle("Nara", "\"Terima kasih sudah berusaha melindungiku, Aksa. Kau tidak perlu berjuang sendirian lagi.\" (Aksa menangis sungguhan; dinding rumah meluruh menjadi langit terbuka.)", 7.2f);
                    Invoke(nameof(TransitionMorningHospital), 6.8f);
                    break;
            }
        }

        private void TransitionMorningHospital()
        {
            if (player != null && player.Controller != null && morningWardSpawn != null)
            {
                player.Controller.TeleportTo(morningWardSpawn.position, morningWardSpawn.eulerAngles.y);
            }
            ShowSubtitle("Ibu", "\"Nara... Nak, kamu bangun! Ibu di sini...\" (Tanganmu masih gemetar, air mata hangat mengalir — tidak sempurna, tapi akhirnya utuh.)", 6.5f);
            Invoke(nameof(FinishGoldenEnding), 6.2f);
        }

        private void FinishWhiteEnding()
        {
            PlatformServiceManager.EnsureInstance().UnlockAchievement(TrilogyAchievements.EndingWhite);
            OnEndingFinalized?.Invoke(TrilogyEndingType.White_SoullessPeace,
                "ENDING 1: PUTIH — KETENANGAN TANPA JIWA",
                "Bad Ending (Dominasi Aksa)\nTidak ada lagi rasa takut, tetapi tidak ada lagi manusia di dalam cangkang porselen ini.");
            GameManager.Instance?.TriggerVictory();
        }

        private void FinishBlackEnding()
        {
            PlatformServiceManager.EnsureInstance().UnlockAchievement(TrilogyAchievements.EndingBlack);
            OnEndingFinalized?.Invoke(TrilogyEndingType.Black_DrownedInMud,
                "ENDING 2: HITAM — TENGGELAM DALAM LUMPUR",
                "Bad Ending (Dominasi Ampas)\nBebas dari kepalsuan Aksa, namun tanpa pertahanan diri, seluruh trauma menenggelamkan Nara.");
            GameManager.Instance?.TriggerVictory();
        }

        private void FinishGoldenEnding()
        {
            PlatformServiceManager.EnsureInstance().UnlockAchievement(TrilogyAchievements.EndingKintsugi);
            OnEndingFinalized?.Invoke(TrilogyEndingType.GoldenCracks_Whole,
                "TRUE ENDING: RETAKAN EMAS — RUMAH TANPA DINDING",
                "Manusia yang Utuh (Kintsugi)\nDinding penyekat di dalam kepala telah runtuh. Yang takut, yang rapuh, dan yang ingin kuat kini hidup bersama.");
            GameManager.Instance?.TriggerVictory();
        }
    }
}
