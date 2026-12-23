using System;
using UnityEngine;
using HorrorFramework.Atmosphere;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Platform;
using HorrorFramework.Player;
using HorrorFramework.UI;

namespace HorrorFramework.Story.Jilid2
{
    public enum Jilid2Act
    {
        Prologue_MudCocoon,
        Act1_ExhaustionDrain,
        Act2_SaltTearPool,
        Act3_WhiteCathedral,
        Act4_AltarSterilization,
        Epilogue_ClassroomFracture
    }

    /// <summary>
    /// Orchestrates Jilid II: Para Penghuni Bawah Lantai ("Survival-Empathy" Anti-Upgrade system).
    /// Stitching back Nara's discarded flaws introduces real debuffs (heavier trembling movement,
    /// tear blur, emotion detection alarm) that are mandatory to uncover hidden walls & Aksa's optical illusions.
    /// </summary>
    public class Jilid2StateManager : MonoBehaviour
    {
        public static Jilid2StateManager Instance { get; private set; }

        [Header("Scene References")]
        [SerializeField] private PlayerContext player;
        [SerializeField] private Transform classroomEpilogueSpawn;
        [SerializeField] private SubtitleUI subtitleUI;

        [Header("Hold Breath Settings")]
        [SerializeField] private float maxBreath = 100f;
        [SerializeField] private float breathDrainPerSecond = 26f;
        [SerializeField] private float breathRegenPerSecond = 20f;

        public Jilid2Act CurrentAct { get; private set; } = Jilid2Act.Prologue_MudCocoon;
        public bool HasSewingNeedle { get; private set; }
        public bool HasTremblingHand { get; private set; }
        public bool HasWeepingEyes { get; private set; }
        public bool TearVisionActive { get; private set; }
        public bool IsHoldingBreath { get; private set; }
        public bool IsBreathExhausted { get; private set; }
        public float BreathNormalized => maxBreath > 0f ? _currentBreath / maxBreath : 0f;

        /// <summary>
        /// Anti-Upgrade speed penalty: restored human weight makes movement heavier (0.86x),
        /// contrasting with Jilid I's weightless porcelain speed buff.
        /// </summary>
        public float AntiUpgradeSpeedMultiplier => HasTremblingHand ? 0.87f : 1.0f;

        /// <summary>
        /// Restored humanity (0..1): warms color saturation and strengthens Nara's voice/heartbeat.
        /// </summary>
        public float RestoredHumanity => (HasTremblingHand ? 0.45f : 0f) + (HasWeepingEyes ? 0.55f : 0f);

        /// <summary>
        /// Emotion Symptom Signature read by White Cathedral Overseer Mannequins (0..1).
        /// High when stitched flaws or Tear Vision are active; suppressed while Holding Breath!
        /// </summary>
        public float EmotionSignature
        {
            get
            {
                if (!HasTremblingHand && !HasWeepingEyes) return 0.1f;
                if (IsHoldingBreath) return 0.08f;
                float sig = 0.45f;
                if (HasTremblingHand) sig += 0.25f;
                if (HasWeepingEyes) sig += 0.25f;
                if (TearVisionActive) sig += 0.35f;
                return Mathf.Clamp01(sig);
            }
        }

        public float HandTremorIntensity
        {
            get
            {
                if (!HasTremblingHand || IsHoldingBreath) return 0f;
                return 0.28f + _resonanceBoost;
            }
        }

        public event Action<Jilid2Act> OnActChanged;
        public event Action<bool> OnTearVisionChanged;

        private float _currentBreath;
        private float _resonanceBoost;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            _currentBreath = maxBreath;
            if (player == null) player = FindFirstObjectByType<PlayerContext>();
            if (subtitleUI == null) subtitleUI = FindFirstObjectByType<SubtitleUI>();
        }

        private void Start()
        {
            if (player != null && player.Input != null)
            {
                player.Input.OnTearVisionPressed += ToggleTearVision;
            }
            SetAct(Jilid2Act.Prologue_MudCocoon);
        }

        private void OnDestroy()
        {
            if (player != null && player.Input != null)
            {
                player.Input.OnTearVisionPressed -= ToggleTearVision;
            }
        }

        public void Configure(PlayerContext playerRef, Transform classroomSpawn, SubtitleUI subUI)
        {
            player = playerRef;
            classroomEpilogueSpawn = classroomSpawn;
            subtitleUI = subUI;
        }

        public void SetResonanceProximity(float intensity)
        {
            _resonanceBoost = Mathf.Clamp01(intensity) * 0.75f;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
                return;

            UpdateHoldBreath();
            // Decay resonance boost slightly each frame (FalseWallResonance refreshes it when nearby)
            _resonanceBoost = Mathf.Lerp(_resonanceBoost, 0f, Time.deltaTime * 4f);
        }

        private void UpdateHoldBreath()
        {
            bool wantsHold = player != null && player.Input != null && player.Input.HoldBreathHeld && !IsBreathExhausted;

            if (wantsHold && _currentBreath > 1f)
            {
                IsHoldingBreath = true;
                _currentBreath = Mathf.Max(0f, _currentBreath - breathDrainPerSecond * Time.deltaTime);
                if (_currentBreath <= 0.1f)
                {
                    IsBreathExhausted = true;
                    IsHoldingBreath = false;
                    // Audible gasp when running out of breath!
                    NoiseSystem.EmitNoise(player.transform.position, 10f, 0.85f, NoiseType.Sprint);
                    HorrorAudioManager.Instance?.PlayPlayerHurt();
                    ShowSubtitle("Nara", "(Terengah-engah...! Napasku habis!)", 2.4f);
                }
            }
            else
            {
                IsHoldingBreath = false;
                if (_currentBreath < maxBreath)
                {
                    _currentBreath = Mathf.Min(maxBreath, _currentBreath + breathRegenPerSecond * Time.deltaTime);
                    if (IsBreathExhausted && _currentBreath >= 30f)
                    {
                        IsBreathExhausted = false;
                    }
                }
            }
        }

        public void ToggleTearVision()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
                return;
            if (!HasWeepingEyes)
            {
                GameManager.Instance?.ShowToast("Jahit kembali 'Mata yang Menangis' terlebih dahulu.");
                return;
            }

            TearVisionActive = !TearVisionActive;
            HorrorAudioManager.Instance?.PlayFlashlightClick();
            OnTearVisionChanged?.Invoke(TearVisionActive);
            GameManager.Instance?.ShowToast(TearVisionActive
                ? "Penglihatan Air Mata AKTIF — Ilusi Optik Aksa tersingkap (gejala emosi meningkat!)"
                : "Penglihatan Air Mata NONAKTIF");
        }

        public void ShowSubtitle(string speaker, string line, float duration = 4.5f)
        {
            if (subtitleUI == null) subtitleUI = FindFirstObjectByType<SubtitleUI>();
            if (subtitleUI == null) return;

            Color col = speaker switch
            {
                "Aksa" => new Color(0.76f, 0.94f, 1f),
                "Ampas" => new Color(0.84f, 0.76f, 0.98f),
                "Nara" => new Color(1f, 0.92f, 0.72f),
                "Ibu" or "Teman" => new Color(1f, 0.78f, 0.62f),
                _ => Color.white
            };
            subtitleUI.ShowSubtitle(speaker, line, col, duration);
        }

        public void SetAct(Jilid2Act act)
        {
            CurrentAct = act;
            OnActChanged?.Invoke(act);

            switch (act)
            {
                case Jilid2Act.Prologue_MudCocoon:
                    GameManager.Instance?.SetObjectiveText("Prolog: Ambil Jarum Jahit Besar & Kartu Ulang Tahun yang jatuh dari katup atas.");
                    ShowSubtitle("Nara", "(Enam tahun di dasar lumpur... tubuh Ampas melingkarku seperti kepompong hangat agar aku tidak larut.)", 6.2f);
                    break;

                case Jilid2Act.Act1_ExhaustionDrain:
                    GameManager.Instance?.SetObjectiveText("Babak 1: Jahit kembali 'Tangan Gemetar' di Saluran Kelelahan, lalu cari celah Dinding Palsu.");
                    ShowSubtitle("Nara", "(Ampas memberiku Jarum Jahit Besar dan menunjuk ke pipa besar menuju atas. Aku harus mengambil kembali diriku.)", 5.8f);
                    break;

                case Jilid2Act.Act2_SaltTearPool:
                    GameManager.Instance?.SetObjectiveText("Babak 2: Berlindung di dekat Ampas dari Pecahan Kaca Hidup, temukan & jahit 'Mata yang Menangis'.");
                    ShowSubtitle("Nara", "(Kolam air mata asin... ada pecahan emosi liar di depan. Ampas melangkah di dekatku untuk melindungiku.)", 5.8f);
                    break;

                case Jilid2Act.Act3_WhiteCathedral:
                    HorrorAudioManager.Instance?.SetCathedralChoir(true, 0.55f);
                    RenderSettings.ambientLight = new Color(0.32f, 0.34f, 0.38f);
                    RenderSettings.fogColor = new Color(0.68f, 0.72f, 0.76f);
                    RenderSettings.fogDensity = 0.018f;
                    GameManager.Instance?.SetObjectiveText($"Babak 3 (Katedral Putih): Pakai {InputDevicePrompt.TearVisionKey} untuk tembus Ilusi Optik & tahan {InputDevicePrompt.HoldBreathKey} dekat Para Pengawas!");
                    ShowSubtitle("Nara", "(Rumah kayu itu lenyap... digantikan Katedral Putih. Para Pengawas mendeteksi emosiku — tahan napas saat mereka mendekat!)", 6.8f);
                    break;

                case Jilid2Act.Act4_AltarSterilization:
                    GameManager.Instance?.SetObjectiveText($"Babak 4 (Altar Puncak): Tatap Jendela Mata dan hadapi Aksa. (Tip: aktifkan {InputDevicePrompt.TearVisionKey} saat Aksa menarik tuas!)");
                    break;

                case Jilid2Act.Epilogue_ClassroomFracture:
                    HorrorAudioManager.Instance?.SetCathedralChoir(false, 0f);
                    GameManager.Instance?.SetObjectiveText("Epilog: Retakan Realitas — Ruang Kelas Dunia Nyata...");
                    break;
            }
        }

        public void AcquireSewingNeedle()
        {
            HasSewingNeedle = true;
            HorrorAudioManager.Instance?.PlayPickup();
            GameManager.Instance?.ShowToast("Didapat: Jarum Jahit Besar & Kartu Ulang Tahun ke-16.");
            SetAct(Jilid2Act.Act1_ExhaustionDrain);
            GameManager.Instance?.SaveCheckpoint("Jilid II - Saluran Kelelahan");
        }

        public void StitchTremblingHand()
        {
            HasTremblingHand = true;
            PlatformServiceManager.EnsureInstance().UnlockAchievement(TrilogyAchievements.FirstStitch);
            HorrorAudioManager.Instance?.PlayStitchThread(player != null ? player.transform.position : Vector3.zero);
            HorrorAtmosphereController.Instance?.TriggerDamageFlash();
            GameManager.Instance?.ShowToast("ANTI-UPGRADE: Tangan Gemetar dijahit! Gerak lebih berat & gemetar, tapi bisa merasakan Dinding Palsu.");
            ShowSubtitle("Nara", "(Tanganku bergetar hebat dan terasa berat... tapi getaran ini bisa merasakan hembusan angin di balik dinding palsu!)", 6f);
            GameManager.Instance?.SaveCheckpoint("Jilid II - Tangan Gemetar Dijahit");
        }

        public void StitchWeepingEyes()
        {
            HasWeepingEyes = true;
            TearVisionActive = true;
            OnTearVisionChanged?.Invoke(true);
            HorrorAudioManager.Instance?.PlayStitchThread(player != null ? player.transform.position : Vector3.zero);
            GameManager.Instance?.ShowToast($"ANTI-UPGRADE: Mata yang Menangis dijahit! Tekan {InputDevicePrompt.TearVisionKey} untuk menyingkap Ilusi Optik Aksa.");
            ShowSubtitle("Nara", "(Pandanganku mengabur oleh air mata... tapi warna hangat kembali ke kulitku, dan ilusi Aksa kini terlihat jelas!)", 6.5f);
            GameManager.Instance?.SetObjectiveText($"Gunakan {InputDevicePrompt.TearVisionKey} menembus Pintu Ilusi menuju Batas Cahaya bersama Ampas!");
            GameManager.Instance?.SaveCheckpoint("Jilid II - Mata Menangis Dijahit");
        }

        public void EnterClassroomEpilogue()
        {
            SetAct(Jilid2Act.Epilogue_ClassroomFracture);
            RenderSettings.fogColor = new Color(0.18f, 0.2f, 0.24f);
            RenderSettings.fogDensity = 0.02f;
            RenderSettings.ambientLight = new Color(0.28f, 0.3f, 0.34f);

            if (player != null && player.Controller != null && classroomEpilogueSpawn != null)
            {
                player.Controller.TeleportTo(classroomEpilogueSpawn.position, classroomEpilogueSpawn.eulerAngles.y);
            }

            HorrorAtmosphereController.Instance?.TriggerDamageFlash();
            HorrorAtmosphereController.Instance?.TriggerCameraShake(1.1f, 0.35f);
            ShowSubtitle("Teman", "\"NARA?! Hei, dia pingsan—hidungnya berdarah! Kenapa dia menangis sambil menatap dinding?!\"", 5.5f);
            Invoke(nameof(ShowRealityCrackLine), 5.2f);
            Invoke(nameof(FinishJilid2), 10.5f);
        }

        private void ShowRealityCrackLine()
        {
            HorrorAudioManager.Instance?.PlayDistantRealWorldBang();
            ShowSubtitle("Nara", "(Dinding ruang kelas retak... pilar marmer putih dan lumpur hitam merembes masuk ke dunia nyata.)", 5.2f);
        }

        private void FinishJilid2()
        {
            PlatformServiceManager.EnsureInstance().UnlockAchievement(TrilogyAchievements.Jilid2Complete);
            GameManager.Instance?.TriggerVictory();
        }
    }
}
