using UnityEngine;
using UnityEngine.Audio;
using HorrorFramework.AI;
using HorrorFramework.Core;
using HorrorFramework.Story;
using HorrorFramework.Story.Jilid3;

namespace HorrorFramework.Audio
{
    /// <summary>
    /// Production-grade pooled horror audio engine:
    /// - 8 dedicated 2D SFX voices + 10 dedicated 3D spatial voices (zero voice-stealing or pitch corruption).
    /// - Continuous seamless music decks (Ambient, Piano, Mechanical Choir, Chase) with silky unscaled-time crossfades.
    /// - Gentle pause/note ducking and Jilid III White Erasure audio vacuum fade.
    /// </summary>
    public class HorrorAudioManager : MonoBehaviour
    {
        public static HorrorAudioManager Instance { get; private set; }

        [SerializeField] private ProceduralAudioLibrary library = new ProceduralAudioLibrary();
        [SerializeField] private AIDirector aiDirector;

        [Header("AudioMixer Routing (Auto-wired by HorrorAudioMixer)")]
        [SerializeField] private AudioMixer masterMixer;
        [SerializeField] private AudioMixerGroup sfxMixerGroup;
        [SerializeField] private AudioMixerGroup musicMixerGroup;
        [SerializeField] private AudioMixerGroup ambienceMixerGroup;

        [Header("Voice Pool Capacities")]
        [SerializeField] private int sfx2DPoolSize = 8;
        [SerializeField] private int sfx3DPoolSize = 10;

        public ProceduralAudioLibrary Library => library;
        public AudioMixerGroup SfxMixerGroup => sfxMixerGroup;
        public AudioMixerGroup AmbienceMixerGroup => ambienceMixerGroup;

        public void ConfigureAudioMixer(AudioMixer mixer, AudioMixerGroup sfxGroup, AudioMixerGroup musicGroup, AudioMixerGroup ambienceGroup)
        {
            masterMixer = mixer;
            sfxMixerGroup = sfxGroup;
            musicMixerGroup = musicGroup;
            ambienceMixerGroup = ambienceGroup;
        }

        private AudioSource _ambientSource;
        private AudioSource _chaseSource;
        private AudioSource _pianoSource;
        private AudioSource _choirSource;
        private AudioSource _heartbeatSource;

        private AudioSource[] _sfx2DPool;
        private int _sfx2DCursor;

        private AudioSource[] _sfx3DPool;
        private int _sfx3DCursor;

        private float _heartbeatTimer;
        private float _targetPianoVolume;
        private float _targetChoirVolume;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            library.EnsureAllClips();
            CreateMusicDecks();
            CreateVoicePools();
        }

        private void Start()
        {
            if (aiDirector == null) aiDirector = FindFirstObjectByType<AIDirector>();

            StartLoopingDeck(_ambientSource, library.AmbientDrone, 0f);
            StartLoopingDeck(_chaseSource, library.ChaseDrone, 0f);
            StartLoopingDeck(_pianoSource, library.PianoSoft, 0f);
            StartLoopingDeck(_choirSource, library.MechanicalChoir, 0f);

            ApplyMixerVolumes();
            SettingsManager.OnSettingsChanged += ApplyMixerVolumes;
        }

        private void OnDestroy()
        {
            SettingsManager.OnSettingsChanged -= ApplyMixerVolumes;
        }

        private void ApplyMixerVolumes()
        {
            if (masterMixer == null) return;
            SetMixerLinearDb("MasterVol", SettingsManager.MasterVolume);
            SetMixerLinearDb("SfxVol", SettingsManager.SfxVolume);
            SetMixerLinearDb("MusicVol", SettingsManager.MusicVolume);
            SetMixerLinearDb("AmbienceVol", SettingsManager.MusicVolume);
        }

        private void SetMixerLinearDb(string paramName, float linear01)
        {
            float db = Mathf.Log10(Mathf.Clamp(linear01, 0.0001f, 1f)) * 20f;
            masterMixer.SetFloat(paramName, db);
        }

        private void CreateMusicDecks()
        {
            _ambientSource = Create2DSource("Deck_Ambient", loop: true, priority: 32, ambienceMixerGroup ?? musicMixerGroup);
            _chaseSource = Create2DSource("Deck_Chase", loop: true, priority: 32, musicMixerGroup);
            _pianoSource = Create2DSource("Deck_Piano", loop: true, priority: 32, musicMixerGroup);
            _choirSource = Create2DSource("Deck_Choir", loop: true, priority: 32, musicMixerGroup);
            _heartbeatSource = Create2DSource("Deck_Heartbeat", loop: false, priority: 48, sfxMixerGroup);
        }

        private void CreateVoicePools()
        {
            _sfx2DPool = new AudioSource[Mathf.Max(4, sfx2DPoolSize)];
            for (int i = 0; i < _sfx2DPool.Length; i++)
            {
                _sfx2DPool[i] = Create2DSource($"SFX2D_{i}", loop: false, priority: 96, sfxMixerGroup);
            }

            _sfx3DPool = new AudioSource[Mathf.Max(4, sfx3DPoolSize)];
            for (int i = 0; i < _sfx3DPool.Length; i++)
            {
                GameObject voiceGo = new GameObject($"SFX3D_Voice_{i}");
                voiceGo.transform.SetParent(transform, false);
                AudioSource src = voiceGo.AddComponent<AudioSource>();
                src.spatialBlend = 1f;
                src.rolloffMode = AudioRolloffMode.Logarithmic;
                src.minDistance = 2.0f;
                src.maxDistance = 30.0f;
                src.dopplerLevel = 0f;
                src.playOnAwake = false;
                src.priority = 112;
                if (sfxMixerGroup != null) src.outputAudioMixerGroup = sfxMixerGroup;
                _sfx3DPool[i] = src;
            }
        }

        private AudioSource Create2DSource(string label, bool loop, int priority, AudioMixerGroup group = null)
        {
            GameObject go = new GameObject(label);
            go.transform.SetParent(transform, false);
            AudioSource src = go.AddComponent<AudioSource>();
            src.spatialBlend = 0f;
            src.loop = loop;
            src.playOnAwake = false;
            src.priority = priority;
            src.volume = 0f;
            if (group != null) src.outputAudioMixerGroup = group;
            return src;
        }

        private static void StartLoopingDeck(AudioSource src, AudioClip clip, float initialVol)
        {
            if (src == null || clip == null) return;
            src.clip = clip;
            src.volume = initialVol;
            src.loop = true;
            src.Play();
        }

        private void Update()
        {
            if (aiDirector == null) aiDirector = FindFirstObjectByType<AIDirector>();

            GameState state = GameManager.Instance != null ? GameManager.Instance.CurrentState : GameState.Playing;
            bool playing = state == GameState.Playing;
            bool menuOrPaused = state == GameState.Paused || state == GameState.ReadingNote || state == GameState.MainMenu;

            // Smooth pause/menu ducking (never abruptly cuts off music!)
            float stateDuck = menuOrPaused ? 0.52f : 1.0f;

            // Jilid III Prosedur Putih gently drains sound into sterile silence
            float erasureSilence = Jilid3StateManager.Instance != null
                ? Mathf.Clamp01(1f - Jilid3StateManager.Instance.WhiteErasureLevel * 0.78f)
                : 1.0f;

            float musicBus = SettingsManager.MusicVolume * stateDuck * erasureSilence;
            float tension = (playing && aiDirector != null) ? aiDirector.TensionNormalized : 0f;
            bool chasing = playing && aiDirector != null && aiDirector.IsChasing;

            float dt = Time.unscaledDeltaTime;

            // Smooth continuous crossfading across all 4 seamless music decks
            float ambientTarget = (chasing ? 0.22f : 0.52f) * musicBus;
            float chaseTarget = (chasing ? 0.72f : Mathf.Clamp01((tension - 0.42f) * 0.5f) * 0.45f) * musicBus;
            float pianoTarget = (chasing ? 0f : _targetPianoVolume) * musicBus;
            float choirTarget = _targetChoirVolume * musicBus;

            _ambientSource.volume = Mathf.MoveTowards(_ambientSource.volume, ambientTarget, dt * 0.55f);
            _chaseSource.volume = Mathf.Lerp(_chaseSource.volume, chaseTarget, dt * 2.2f);
            _pianoSource.volume = Mathf.Lerp(_pianoSource.volume, pianoTarget, dt * 1.4f);
            _choirSource.volume = Mathf.Lerp(_choirSource.volume, choirTarget, dt * 1.4f);

            // Dynamic proximity heartbeat (subtly fades as Nara discards her humanity in Jilid I!)
            float humanityMul = PorcelainStateManager.Instance != null
                ? PorcelainStateManager.Instance.HeartbeatHumanityMultiplier
                : 1f;

            if (playing && tension > 0.16f && humanityMul > 0.05f)
            {
                _heartbeatTimer -= Time.deltaTime;
                if (_heartbeatTimer <= 0f)
                {
                    float beatInterval = Mathf.Lerp(1.22f, 0.44f, tension);
                    _heartbeatTimer = beatInterval;
                    float vol = Mathf.Lerp(0.18f, 0.88f, tension) * humanityMul * SettingsManager.SfxVolume;
                    _heartbeatSource.pitch = Mathf.Lerp(0.94f, 1.18f, tension);
                    _heartbeatSource.PlayOneShot(library.Heartbeat, vol);
                }
            }
            else
            {
                _heartbeatTimer = 0.2f;
            }
        }

        // --- Dedicated Pooled 2D & 3D Voices (Never corrupts pitch or cuts off other SFX!) ---

        private void PlayPooled2D(AudioClip clip, float volume, float pitchMin = 0.96f, float pitchMax = 1.04f)
        {
            if (clip == null || _sfx2DPool == null || _sfx2DPool.Length == 0) return;

            AudioSource src = AcquireFreeVoice(_sfx2DPool, ref _sfx2DCursor);
            src.pitch = Random.Range(pitchMin, pitchMax);
            src.volume = Mathf.Clamp01(volume * SettingsManager.SfxVolume);
            src.clip = clip;
            src.Play();
        }

        private void PlayPooled3D(AudioClip clip, Vector3 worldPos, float volume, float pitchMin = 0.95f, float pitchMax = 1.05f)
        {
            if (clip == null || _sfx3DPool == null || _sfx3DPool.Length == 0) return;

            AudioSource src = AcquireFreeVoice(_sfx3DPool, ref _sfx3DCursor);
            src.transform.position = worldPos;
            src.pitch = Random.Range(pitchMin, pitchMax);
            src.volume = Mathf.Clamp01(volume * SettingsManager.SfxVolume);
            src.clip = clip;
            src.Play();
        }

        private static AudioSource AcquireFreeVoice(AudioSource[] pool, ref int cursor)
        {
            // Prefer an idle voice first so active tails are NEVER prematurely cut off!
            for (int i = 0; i < pool.Length; i++)
            {
                int idx = (cursor + i) % pool.Length;
                if (!pool[idx].isPlaying)
                {
                    cursor = (idx + 1) % pool.Length;
                    return pool[idx];
                }
            }
            AudioSource fallback = pool[cursor];
            cursor = (cursor + 1) % pool.Length;
            return fallback;
        }

        // --- Public Gameplay Audio API ---

        public void PlayFootstep(bool sprinting, float volume, FootstepSurface surface = FootstepSurface.Concrete)
        {
            AudioClip clip = library.GetSurfaceFootstep(surface, sprinting);
            PlayPooled2D(clip, volume * Random.Range(0.92f, 1.06f), 0.93f, 1.08f);
        }

        public void PlayFlashlightClick() => PlayPooled2D(library.FlashlightClick, 0.72f, 0.97f, 1.04f);
        public void PlayPickup() => PlayPooled2D(library.ItemPickup, 0.70f, 0.96f, 1.05f);
        public void PlayPlayerHurt() => PlayPooled2D(library.PlayerHurt, 0.92f, 0.96f, 1.03f);
        public void PlayJumpscare() => PlayPooled2D(library.JumpscareStinger, 0.96f, 0.99f, 1.01f);
        public void PlayVictory() => PlayPooled2D(library.VictoryChime, 0.85f, 1.0f, 1.0f);

        public void PlayDoorCreak(Vector3 worldPos) => PlayPooled3D(library.DoorCreak, worldPos, 0.82f, 0.94f, 1.06f);
        public void PlayDoorLocked(Vector3 worldPos) => PlayPooled3D(library.DoorLocked, worldPos, 0.82f, 0.96f, 1.05f);
        public void PlayLockerCreak(Vector3 worldPos) => PlayPooled3D(library.LockerCreak, worldPos, 0.78f, 0.94f, 1.06f);
        public void PlayFuseInsert(Vector3 worldPos) => PlayPooled3D(library.FuseInsert, worldPos, 0.86f, 0.98f, 1.04f);
        public void PlayGeneratorStart(Vector3 worldPos) => PlayPooled3D(library.GeneratorStart, worldPos, 0.95f, 0.99f, 1.01f);

        public void PlayStalkerGrowl(Vector3 worldPos)
        {
            // Antagonist Twist: Ampas's "roar" layers slowed-down child sobbing!
            PlayPooled3D(library.StalkerGrowl, worldPos, 0.55f, 0.94f, 1.04f);
            PlayChildSob(worldPos, 0.54f);
        }

        public void SetPianoMode(bool active, float volume = 0.55f) => _targetPianoVolume = active ? Mathf.Clamp01(volume) : 0f;
        public void SetCathedralChoir(bool active, float volume = 0.55f) => _targetChoirVolume = active ? Mathf.Clamp01(volume) : 0f;

        public void PlayChildSob(Vector3 worldPos, float pitch = 1f)
        {
            float clamped = Mathf.Clamp(pitch, 0.42f, 1.38f);
            PlayPooled3D(library.ChildSob, worldPos, 0.74f, clamped - 0.02f, clamped + 0.02f);
        }

        public void PlayScissorSnip(Vector3 worldPos) => PlayPooled3D(library.ScissorSnip, worldPos, 0.90f, 0.96f, 1.05f);
        public void PlayDistantRealWorldBang() => PlayPooled2D(library.DistantBang, 0.72f, 0.94f, 1.04f);
        public void PlayPitFallImpact() => PlayPooled2D(library.PitFallImpact, 0.95f, 0.98f, 1.02f);
        public void PlayPadlockEcho() => PlayPooled2D(library.PadlockEcho, 0.85f, 0.98f, 1.02f);
        public void PlayStitchThread(Vector3 pos) => PlayPooled3D(library.StitchThread, pos, 0.82f, 0.94f, 1.06f);
        public void PlayGlassShard(Vector3 pos) => PlayPooled3D(library.GlassShardChime, pos, 0.82f, 0.92f, 1.08f);
        public void PlayResonanceHum(Vector3 pos) => PlayPooled3D(library.ResonanceHum, pos, 0.70f, 0.96f, 1.04f);
        public void PlayOverseerAlarm(Vector3 pos) => PlayPooled3D(library.OverseerAlarm, pos, 0.90f, 0.99f, 1.02f);
        public void PlayWhiteFireRoar() => PlayPooled2D(library.WhiteFireRoar, 0.86f, 0.96f, 1.04f);
        public void PlayEcgBeep() => PlayPooled2D(library.EcgBeep, 0.50f, 1.0f, 1.0f);
        public void PlayMirrorShatter() => PlayPooled2D(library.MirrorShatter, 0.95f, 0.98f, 1.02f);
        public void PlayKintsugiWarmChord() => PlayPooled2D(library.KintsugiWarmChord, 0.85f, 1.0f, 1.0f);
        public void PlayPhoneRing(Vector3 pos) => PlayPooled3D(library.PhoneRing, pos, 0.82f, 0.99f, 1.01f);
    }
}
