using System;
using System.Collections.Generic;
using UnityEngine;
using HorrorFramework.Atmosphere;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Interaction;
using HorrorFramework.Platform;
using HorrorFramework.Player;

namespace HorrorFramework.Story
{
    public enum StoryAct
    {
        Prologue_Bathroom,
        Act1_LivingRoom,
        Act2_DiningRoom,
        Act3_BedroomHall,
        Act4_PorcelainWorkshop,
        Epilogue_Pit
    }

    /// <summary>
    /// Orchestrates Jilid I: Bengkel Porselen reverse-horror progression and the "Illusion of Upgrade" twist:
    /// each discarded shame speeds up movement and brightens/bleaches the house with soft piano,
    /// while silently stripping color saturation, weakening Nara's heartbeat, and turning her into porcelain.
    /// </summary>
    public class PorcelainStateManager : MonoBehaviour
    {
        public static PorcelainStateManager Instance { get; private set; }

        [Header("Scene References")]
        [SerializeField] private PlayerContext player;
        [SerializeField] private Transform rumahPikiranSpawn;
        [SerializeField] private Transform epiloguePitSpawn;
        [SerializeField] private InteractableDoor stairsToFloor2Door;
        [SerializeField] private InteractableDoor stairsToFloor3Door;
        [SerializeField] private List<GameObject> noisyTvObjects = new List<GameObject>();
        [SerializeField] private List<Renderer> bleachableWallRenderers = new List<Renderer>();
        [SerializeField] private List<Light> clinicalLights = new List<Light>();
        [SerializeField] private GameObject act2DollObject;
        [SerializeField] private GameObject act3ShadowChildObject;
        [SerializeField] private GameObject ampasObject;
        [SerializeField] private GameObject aksaWorkshopObject;

        public StoryAct CurrentAct { get; private set; } = StoryAct.Prologue_Bathroom;
        public int DiscardedShameCount { get; private set; } = 0; // 0..3
        public bool HasSurgicalScissors { get; private set; } = false;
        public bool IsPorcelainParalyzed { get; private set; } = false;

        /// <summary>
        /// False "upgrade" speed boost (+10% per discarded shame), overridden by cold stiffness in Act 4 betrayal.
        /// </summary>
        public float MovementSpeedMultiplier => IsPorcelainParalyzed
            ? 0.34f
            : 1f + DiscardedShameCount * 0.11f;

        /// <summary>
        /// Subtle reverse-horror foreshadowing: Nara's human heartbeat fades as she discards pieces of herself.
        /// </summary>
        public float HeartbeatHumanityMultiplier => Mathf.Clamp(1f - DiscardedShameCount * 0.3f, 0.1f, 1f);

        /// <summary>
        /// 0 = warm/moldy dark house, 1 = sterile monochrome white porcelain.
        /// </summary>
        public float SterilityProgress => Mathf.Clamp01(DiscardedShameCount / 3f);

        public event Action<StoryAct> OnActChanged;
        public event Action<int> OnShameDiscarded;
        public event Action<string, string, Color, float> OnSubtitleRequested;

        private readonly Color _sterileWhiteColor = new Color(0.86f, 0.88f, 0.9f);
        private float _worldShakeTimer;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            if (player == null) player = FindFirstObjectByType<PlayerContext>();
        }

        private void Start()
        {
            ApplyActInitialVisibility();
            SetAct(StoryAct.Prologue_Bathroom);
        }

        private void Update()
        {
            if (CurrentAct == StoryAct.Act4_PorcelainWorkshop && !IsPorcelainParalyzed)
            {
                _worldShakeTimer -= Time.deltaTime;
                if (_worldShakeTimer <= 0f)
                {
                    _worldShakeTimer = UnityEngine.Random.Range(6f, 10f);
                    HorrorAtmosphereController.Instance?.TriggerCameraShake(0.65f, 0.18f);
                    HorrorAudioManager.Instance?.PlayDistantRealWorldBang();
                }
            }
        }

        public void ConfigureReferences(
            PlayerContext playerRef,
            Transform houseSpawn,
            Transform pitSpawn,
            InteractableDoor floor2Door,
            InteractableDoor floor3Door,
            List<GameObject> tvs,
            List<Renderer> bleachWalls,
            List<Light> sterileLights,
            GameObject doll,
            GameObject shadowChild,
            GameObject ampas,
            GameObject aksaWorkshop)
        {
            player = playerRef;
            rumahPikiranSpawn = houseSpawn;
            epiloguePitSpawn = pitSpawn;
            stairsToFloor2Door = floor2Door;
            stairsToFloor3Door = floor3Door;
            noisyTvObjects = tvs ?? new List<GameObject>();
            bleachableWallRenderers = bleachWalls ?? new List<Renderer>();
            clinicalLights = sterileLights ?? new List<Light>();
            act2DollObject = doll;
            act3ShadowChildObject = shadowChild;
            ampasObject = ampas;
            aksaWorkshopObject = aksaWorkshop;
        }

        private void ApplyActInitialVisibility()
        {
            if (act2DollObject != null) act2DollObject.SetActive(false);
            if (act3ShadowChildObject != null) act3ShadowChildObject.SetActive(false);
            if (ampasObject != null) ampasObject.SetActive(false);
            foreach (var l in clinicalLights)
            {
                if (l != null) l.enabled = false;
            }
        }

        public void ShowSubtitle(string speaker, string line, float duration = 4.2f)
        {
            Color col = speaker switch
            {
                "Aksa" => new Color(0.74f, 0.92f, 1f),
                "Ampas" => new Color(0.8f, 0.72f, 0.98f),
                "Nara" => new Color(1f, 0.94f, 0.78f),
                _ => new Color(0.88f, 0.88f, 0.9f)
            };
            OnSubtitleRequested?.Invoke(speaker, line, col, duration);
        }

        public void SetAct(StoryAct act)
        {
            CurrentAct = act;
            OnActChanged?.Invoke(act);

            switch (act)
            {
                case StoryAct.Prologue_Bathroom:
                    GameManager.Instance?.SetObjectiveText("Prolog: Tatap cermin retak di kamar mandi dan susun 'wajah baru'.");
                    ShowSubtitle("Nara", "(Napas tersengal... suara tawa mereka masih terngiang di kepalaku...)", 5f);
                    break;

                case StoryAct.Act1_LivingRoom:
                    foreach (var tv in noisyTvObjects)
                    {
                        if (tv == null) continue;
                        var src = tv.GetComponent<AudioSource>();
                        if (src != null && HorrorAudioManager.Instance != null)
                        {
                            src.clip = HorrorAudioManager.Instance.Library.TvStaticStutter;
                            src.Play();
                        }
                    }
                    GameManager.Instance?.SetObjectiveText("Babak 1: Potong Gumpalan Lidah di Ruang Tamu lalu buang ke Lubang Pembuangan.");
                    ShowSubtitle("Aksa", "Namaku Aksa. Ini Gunting Bedah. Bagian yang gagap itu tidak layak tinggal di sini — potong dan buang ke lubang dapur.", 6.5f);
                    break;

                case StoryAct.Act2_DiningRoom:
                    if (act2DollObject != null) act2DollObject.SetActive(true);
                    GameManager.Instance?.SetObjectiveText("Babak 2: Potong Boneka Kain Basah di Ruang Makan (tahan Interaksi) dan buang ke Lubang Pembuangan.");
                    ShowSubtitle("Aksa", "Lihat, jauh lebih tenang bukan? Sekarang urus boneka cengeng di Ruang Makan. Jangan ragu saat memotongnya.", 6f);
                    break;

                case StoryAct.Act3_BedroomHall:
                    if (act3ShadowChildObject != null) act3ShadowChildObject.SetActive(true);
                    if (stairsToFloor2Door != null) stairsToFloor2Door.SetOpenImmediate(true);
                    GameManager.Instance?.SetObjectiveText("Babak 3 (Lantai 2): Jongkok [Ctrl/C] mendekati Bayangan Anak Kecil agar tidak kabur, hindari Ampas.");
                    ShowSubtitle("Aksa", "Pintu tangga sudah kukunci rapat. Di Lantai 2 ada bayangan penakut — melangkahlah pelan dengan jongkok supaya ia tak sembunyi.", 6.5f);
                    break;

                case StoryAct.Act4_PorcelainWorkshop:
                    if (stairsToFloor3Door != null) stairsToFloor3Door.SetOpenImmediate(true);
                    if (aksaWorkshopObject != null) aksaWorkshopObject.SetActive(true);
                    GameManager.Instance?.SetObjectiveText("Babak 4 (Lantai 3): Naik ke Bengkel Porselen dan temui Aksa di depan Cermin Raksasa.");
                    ShowSubtitle("Aksa", "Lantai tiga aman, Nara. Naiklah ke Bengkel Porselen. Sudah waktunya kau beristirahat selamanya tanpa rasa sakit.", 6.5f);
                    break;

                case StoryAct.Epilogue_Pit:
                    GameManager.Instance?.SetObjectiveText("Epilog: Dasar Lubang...");
                    break;
            }
        }

        public void CompletePrologueMirror()
        {
            HasSurgicalScissors = true;
            if (player != null && player.Controller != null && rumahPikiranSpawn != null)
            {
                player.Controller.TeleportTo(rumahPikiranSpawn.position, rumahPikiranSpawn.eulerAngles.y);
            }
            HorrorAtmosphereController.Instance?.TriggerCameraShake(0.55f, 0.25f);
            HorrorAudioManager.Instance?.PlayDoorCreak(player != null ? player.transform.position : Vector3.zero);
            SetAct(StoryAct.Act1_LivingRoom);
            PlatformServiceManager.EnsureInstance().UnlockAchievement(TrilogyAchievements.MirrorCreated);
            GameManager.Instance?.SaveCheckpoint("Babak 1 - Ruang Tamu");
        }

        public void RegisterShameDisposed(string shameId)
        {
            DiscardedShameCount = Mathf.Clamp(DiscardedShameCount + 1, 0, 3);
            OnShameDiscarded?.Invoke(DiscardedShameCount);

            // Reverse-horror visual & audio shift: brighter, cleaner, colder, piano plays
            ApplyBleachingUpgradeIllusion(DiscardedShameCount);
            HorrorAudioManager.Instance?.SetPianoMode(true, 0.45f + DiscardedShameCount * 0.12f);

            if (shameId == "shame_tongue")
            {
                // Act 1 reward: noisy CRT TVs turn off, walls bleach white, Nara feels faster!
                foreach (var tv in noisyTvObjects)
                {
                    if (tv != null)
                    {
                        var src = tv.GetComponent<AudioSource>();
                        if (src != null) src.Stop();
                    }
                }
                GameManager.Instance?.ShowToast("TV bising padam. Gerakanmu terasa lebih ringan (+Kecepatan).");
                SetAct(StoryAct.Act2_DiningRoom);
                GameManager.Instance?.SaveCheckpoint("Babak 2 - Ruang Makan");
            }
            else if (shameId == "shame_doll")
            {
                // Act 2 twist: Ampas bursts out of the basement chute! First chase up to Floor 2!
                HorrorAudioManager.Instance?.SetPianoMode(false, 0f);
                HorrorAtmosphereController.Instance?.TriggerCameraShake(0.8f, 0.35f);
                if (stairsToFloor2Door != null) stairsToFloor2Door.SetOpenImmediate(true);
                if (ampasObject != null)
                {
                    ampasObject.SetActive(true);
                }
                ShowSubtitle("Aksa", "Sial, ampasnya naik dari lubang! LARI KE LANTAI DUA SEKARANG!", 5.5f);
                GameManager.Instance?.SetObjectiveText("LARI! Naik tangga ke Lantai 2 — hindari Ampas!");
            }
            else if (shameId == "shame_shadow")
            {
                GameManager.Instance?.ShowToast("Bayangan anak kecil terpotong. Lantai 3 terbuka.");
                SetAct(StoryAct.Act4_PorcelainWorkshop);
                GameManager.Instance?.SaveCheckpoint("Babak 4 - Bengkel Porselen");
            }
        }

        public void OnPlayerReachedFloor2Escape()
        {
            if (CurrentAct != StoryAct.Act2_DiningRoom) return;
            SetAct(StoryAct.Act3_BedroomHall);
            GameManager.Instance?.SaveCheckpoint("Babak 3 - Lorong Kamar Tidur");
        }

        public void TriggerAct3EmbraceAndSpotlight(Vector3 ampasPos)
        {
            // Scripted key scene: Ampas does NOT kill — embraces Nara softly before Aksa burns it with spotlight
            HorrorAtmosphereController.Instance?.TriggerCameraShake(0.35f, 0.12f);
            ShowSubtitle("Ampas", "\"Dingin di bawah sana... jangan tinggalkan kami, Nara...\"", 4.8f);
            Invoke(nameof(FinishAksaSpotlightIntervention), 3.6f);
        }

        private void FinishAksaSpotlightIntervention()
        {
            HorrorAtmosphereController.Instance?.TriggerWhiteFlash();
            HorrorAudioManager.Instance?.PlayGeneratorStart(player != null ? player.transform.position : Vector3.zero);

            if (ampasObject != null)
            {
                var ai = ampasObject.GetComponent<HorrorFramework.AI.StalkerAI>();
                if (ai != null && player != null)
                {
                    ai.WarpToFarthestPatrolPoint(player.transform.position);
                }
            }

            ShowSubtitle("Aksa", "Jangan dengarkan tipuan monster itu! Aku sudah mengusirnya dengan lampu sorot. Naiklah ke Lantai 3 sekarang.", 6.2f);
            SetAct(StoryAct.Act4_PorcelainWorkshop);
            GameManager.Instance?.SaveCheckpoint("Babak 4 - Bengkel Porselen");
        }

        public void TriggerAct4Betrayal()
        {
            HasSurgicalScissors = false;
            IsPorcelainParalyzed = true;
            HorrorAudioManager.Instance?.SetPianoMode(false, 0f);
            HorrorAudioManager.Instance?.PlayFlashlightClick();

            ShowSubtitle("Aksa", "Terima kasih, Nara. Pekerjaanku hampir selesai... hanya tinggal satu cacat terakhir yang harus dibuang: kamu sendiri.", 6.5f);
            GameManager.Instance?.SetObjectiveText("Mundur! Tubuhmu terasa kaku dan retak seperti porselen...");
        }

        public void EnterEpiloguePit()
        {
            IsPorcelainParalyzed = false;
            SetAct(StoryAct.Epilogue_Pit);

            if (player != null)
            {
                if (player.Flashlight != null) player.Flashlight.SetEnabledSilent(false);
                if (player.Controller != null && epiloguePitSpawn != null)
                {
                    player.Controller.TeleportTo(epiloguePitSpawn.position, epiloguePitSpawn.eulerAngles.y);
                }
            }

            HorrorAudioManager.Instance?.PlayPitFallImpact();
            HorrorAtmosphereController.Instance?.TriggerCameraShake(0.9f, 0.4f);
            ShowSubtitle("Nara", "(Tubuhku menghantam sesuatu yang hangat dan basah... di atas sana, Aksa menutup lubang dan menggemboknya...)", 6f);
            Invoke(nameof(ShowEpilogueEyesLine), 5.2f);
            Invoke(nameof(FinishVolumeOne), 10.5f);
        }

        private void ShowEpilogueEyesLine()
        {
            HorrorAudioManager.Instance?.PlayPadlockEcho();
            ShowSubtitle("Ampas", "(Puluhan mata basah terbuka di kegelapan — bukan amarah, melainkan lega. Pencipta mereka akhirnya pulang.)", 5.2f);
        }

        private void FinishVolumeOne()
        {
            PlatformServiceManager.EnsureInstance().UnlockAchievement(TrilogyAchievements.Jilid1Complete);
            GameManager.Instance?.TriggerVictory();
        }

        private void ApplyBleachingUpgradeIllusion(int count)
        {
            float t = Mathf.Clamp01(count / 3f);
            int wallTarget = Mathf.CeilToInt(bleachableWallRenderers.Count * t);
            for (int i = 0; i < wallTarget && i < bleachableWallRenderers.Count; i++)
            {
                Renderer r = bleachableWallRenderers[i];
                if (r != null && r.material != null)
                {
                    r.material.color = Color.Lerp(r.material.color, _sterileWhiteColor, 0.85f);
                    if (r.material.HasProperty("_BaseColor"))
                        r.material.SetColor("_BaseColor", Color.Lerp(r.material.GetColor("_BaseColor"), _sterileWhiteColor, 0.85f));
                }
            }

            for (int i = 0; i < clinicalLights.Count; i++)
            {
                if (clinicalLights[i] != null && i < count * 2)
                {
                    clinicalLights[i].enabled = true;
                }
            }

            // Brighten ambient slightly (the false "healing" illusion!)
            RenderSettings.ambientLight = Color.Lerp(new Color(0.032f, 0.036f, 0.048f), new Color(0.22f, 0.24f, 0.26f), t * 0.75f);
        }
    }
}
