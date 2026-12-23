using System;
using UnityEngine;

namespace HorrorFramework.Audio
{
    /// <summary>
    /// Synthesizes procedural horror AudioClips at runtime whenever custom Inspector clips are unassigned.
    /// Replace any field with your own recorded AudioClip later without changing code.
    /// </summary>
    [Serializable]
    public class ProceduralAudioLibrary
    {
        private const int SampleRate = 22050;

        [Header("Optional Custom Clip Overrides")]
        public AudioClip footstep;
        public AudioClip sprintFootstep;
        public AudioClip flashlightClick;
        public AudioClip doorCreak;
        public AudioClip doorLocked;
        public AudioClip lockerCreak;
        public AudioClip itemPickup;
        public AudioClip fuseInsert;
        public AudioClip generatorStart;
        public AudioClip generatorLoop;
        public AudioClip heartbeat;
        public AudioClip ambientDrone;
        public AudioClip chaseDrone;
        public AudioClip stalkerGrowl;
        public AudioClip playerHurt;
        public AudioClip jumpscareStinger;
        public AudioClip victoryChime;
        public AudioClip pianoSoft;
        public AudioClip childSob;
        public AudioClip scissorSnip;
        public AudioClip distantBang;
        public AudioClip pitFallImpact;
        public AudioClip padlockEcho;
        public AudioClip tvStaticStutter;
        public AudioClip mechanicalChoir;
        public AudioClip glassShardChime;
        public AudioClip whiteFireRoar;
        public AudioClip stitchThread;
        public AudioClip resonanceHum;
        public AudioClip overseerAlarm;
        public AudioClip ecgBeep;
        public AudioClip mirrorShatter;
        public AudioClip kintsugiWarmChord;
        public AudioClip phoneRing;

        [Header("Surface-Specific Footstep Overrides (Drop real foley here!)")]
        public AudioClip[] concreteSteps;
        public AudioClip[] woodSteps;
        public AudioClip[] metalSteps;
        public AudioClip[] waterSteps;
        public AudioClip[] mudSteps;
        public AudioClip[] marbleSteps;

        private int _lastFootstepIdx = -1;

        private AudioClip _procWoodStep;
        private AudioClip _procMetalStep;
        private AudioClip _procWaterStep;
        private AudioClip _procMudStep;
        private AudioClip _procMarbleStep;

        public AudioClip Footstep => footstep;
        public AudioClip SprintFootstep => sprintFootstep;
        public AudioClip FlashlightClick => flashlightClick;
        public AudioClip DoorCreak => doorCreak;
        public AudioClip DoorLocked => doorLocked;
        public AudioClip LockerCreak => lockerCreak;
        public AudioClip ItemPickup => itemPickup;
        public AudioClip FuseInsert => fuseInsert;
        public AudioClip GeneratorStart => generatorStart;
        public AudioClip GeneratorLoop => generatorLoop;
        public AudioClip Heartbeat => heartbeat;
        public AudioClip AmbientDrone => ambientDrone;
        public AudioClip ChaseDrone => chaseDrone;
        public AudioClip StalkerGrowl => stalkerGrowl;
        public AudioClip PlayerHurt => playerHurt;
        public AudioClip JumpscareStinger => jumpscareStinger;
        public AudioClip VictoryChime => victoryChime;
        public AudioClip PianoSoft => pianoSoft;
        public AudioClip ChildSob => childSob;
        public AudioClip ScissorSnip => scissorSnip;
        public AudioClip DistantBang => distantBang;
        public AudioClip PitFallImpact => pitFallImpact;
        public AudioClip PadlockEcho => padlockEcho;
        public AudioClip TvStaticStutter => tvStaticStutter;
        public AudioClip MechanicalChoir => mechanicalChoir;
        public AudioClip GlassShardChime => glassShardChime;
        public AudioClip WhiteFireRoar => whiteFireRoar;
        public AudioClip StitchThread => stitchThread;
        public AudioClip ResonanceHum => resonanceHum;
        public AudioClip OverseerAlarm => overseerAlarm;
        public AudioClip EcgBeep => ecgBeep;
        public AudioClip MirrorShatter => mirrorShatter;
        public AudioClip KintsugiWarmChord => kintsugiWarmChord;
        public AudioClip PhoneRing => phoneRing;

        public void EnsureAllClips()
        {
            if (footstep == null) footstep = BuildThud("SFX_Footstep", 0.14f, 110f, 55f, 0.35f);
            if (sprintFootstep == null) sprintFootstep = BuildThud("SFX_SprintStep", 0.16f, 145f, 65f, 0.5f);
            if (flashlightClick == null) flashlightClick = BuildClick("SFX_FlashlightClick", 0.055f, 1850f);
            if (doorCreak == null) doorCreak = BuildCreak("SFX_DoorCreak", 0.55f, 240f, 390f);
            if (doorLocked == null) doorLocked = BuildRattle("SFX_DoorLocked", 0.24f);
            if (lockerCreak == null) lockerCreak = BuildCreak("SFX_LockerCreak", 0.42f, 320f, 210f);
            if (itemPickup == null) itemPickup = BuildChime("SFX_ItemPickup", 0.18f, 520f, 760f);
            if (fuseInsert == null) fuseInsert = BuildChime("SFX_FuseInsert", 0.28f, 220f, 440f);
            if (generatorStart == null) generatorStart = BuildGeneratorStart("SFX_GeneratorStart", 1.8f);
            if (generatorLoop == null) generatorLoop = BuildGeneratorLoop("SFX_GeneratorLoop", 2.0f);
            if (heartbeat == null) heartbeat = BuildHeartbeat("SFX_Heartbeat", 0.55f);
            if (ambientDrone == null) ambientDrone = BuildDrone("MUS_AmbientDrone", 4.0f, 48f, 72.3f, 0.18f);
            if (chaseDrone == null) chaseDrone = BuildChaseDrone("MUS_ChaseDrone", 2.0f);
            if (stalkerGrowl == null) stalkerGrowl = BuildGrowl("SFX_StalkerGrowl", 0.95f);
            if (playerHurt == null) playerHurt = BuildHurt("SFX_PlayerHurt", 0.45f);
            if (jumpscareStinger == null) jumpscareStinger = BuildJumpscare("SFX_Jumpscare", 1.25f);
            if (victoryChime == null) victoryChime = BuildChime("SFX_Victory", 1.2f, 330f, 660f);
            if (pianoSoft == null) pianoSoft = BuildSoftPianoLoop("MUS_PianoSoft", 6.4f);
            if (childSob == null) childSob = BuildChildSob("SFX_ChildSob", 0.95f);
            if (scissorSnip == null) scissorSnip = BuildClick("SFX_ScissorSnip", 0.11f, 2600f);
            if (distantBang == null) distantBang = BuildThud("SFX_DistantBang", 0.45f, 75f, 28f, 0.4f);
            if (pitFallImpact == null) pitFallImpact = BuildThud("SFX_PitFallWet", 0.55f, 95f, 32f, 0.65f);
            if (padlockEcho == null) padlockEcho = BuildRattle("SFX_PadlockEcho", 0.65f);
            if (tvStaticStutter == null) tvStaticStutter = BuildTvStatic("SFX_TvStatic", 2.5f);
            if (mechanicalChoir == null) mechanicalChoir = BuildMechanicalChoir("MUS_MechanicalChoir", 4.0f);
            if (glassShardChime == null) glassShardChime = BuildChime("SFX_GlassShard", 0.28f, 1680f, 2240f);
            if (whiteFireRoar == null) whiteFireRoar = BuildWhiteFire("SFX_WhiteFire", 2.4f);
            if (stitchThread == null) stitchThread = BuildCreak("SFX_StitchThread", 0.35f, 620f, 480f);
            if (resonanceHum == null) resonanceHum = BuildDrone("SFX_ResonanceHum", 1.5f, 130f, 195f, 0.32f);
            if (overseerAlarm == null) overseerAlarm = BuildChime("SFX_OverseerAlarm", 0.48f, 940f, 620f);
            if (ecgBeep == null) ecgBeep = BuildChime("SFX_EcgBeep", 0.14f, 1180f, 1180f);
            if (mirrorShatter == null) mirrorShatter = BuildMirrorShatter("SFX_MirrorShatter", 1.4f);
            if (kintsugiWarmChord == null) kintsugiWarmChord = BuildKintsugiChord("MUS_KintsugiWarm", 5.5f);
            if (phoneRing == null) phoneRing = BuildChime("SFX_PhoneRing", 0.65f, 720f, 900f);

            // Surface-specific procedural fallbacks (automatically replaced when user drags real foley clips)
            if (_procWoodStep == null) _procWoodStep = BuildThud("SFX_StepWood", 0.13f, 165f, 82f, 0.28f);
            if (_procMetalStep == null) _procMetalStep = BuildChime("SFX_StepMetal", 0.15f, 410f, 290f);
            if (_procWaterStep == null) _procWaterStep = BuildSplash("SFX_StepWater", 0.22f);
            if (_procMudStep == null) _procMudStep = BuildThud("SFX_StepMud", 0.2f, 88f, 40f, 0.72f);
            if (_procMarbleStep == null) _procMarbleStep = BuildClick("SFX_StepMarble", 0.085f, 1320f);
        }

        public AudioClip GetSurfaceFootstep(FootstepSurface surface, bool sprinting)
        {
            AudioClip PickNoRepeat(AudioClip[] overrides, AudioClip fallback)
            {
                if (overrides != null && overrides.Length > 0)
                {
                    int idx = UnityEngine.Random.Range(0, overrides.Length);
                    if (overrides.Length > 1 && idx == _lastFootstepIdx)
                    {
                        idx = (idx + 1) % overrides.Length;
                    }
                    _lastFootstepIdx = idx;
                    if (overrides[idx] != null) return overrides[idx];
                }
                return fallback;
            }

            return surface switch
            {
                FootstepSurface.Wood => PickNoRepeat(woodSteps, _procWoodStep),
                FootstepSurface.Metal => PickNoRepeat(metalSteps, _procMetalStep),
                FootstepSurface.Water => PickNoRepeat(waterSteps, _procWaterStep),
                FootstepSurface.Mud => PickNoRepeat(mudSteps, _procMudStep),
                FootstepSurface.Marble => PickNoRepeat(marbleSteps, _procMarbleStep),
                _ => sprinting ? sprintFootstep : PickNoRepeat(concreteSteps, footstep)
            };
        }

        private static AudioClip CreateClip(string name, float[] samples)
        {
            AudioClip clip = AudioClip.Create(name, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip BuildThud(string name, float duration, float startFreq, float endFreq, float noiseMix)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            var rng = new System.Random(name.GetHashCode());
            float phase = 0f;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float env = Mathf.Pow(1f - t, 2.4f);
                float freq = Mathf.Lerp(startFreq, endFreq, t);
                phase += 2f * Mathf.PI * freq / SampleRate;
                float tone = Mathf.Sin(phase);
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                data[i] = (tone * (1f - noiseMix) + noise * noiseMix) * env * 0.7f;
            }
            return CreateClip(name, data);
        }

        private static AudioClip BuildClick(string name, float duration, float freq)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            var rng = new System.Random(42);
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float env = Mathf.Exp(-t * 24f);
                float s = Mathf.Sin(2f * Mathf.PI * freq * t * duration) * 0.6f
                          + (float)(rng.NextDouble() * 2.0 - 1.0) * 0.4f;
                data[i] = s * env * 0.75f;
            }
            return CreateClip(name, data);
        }

        private static AudioClip BuildCreak(string name, float duration, float freqStart, float freqEnd)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            float phase = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float env = Mathf.Sin(t * Mathf.PI);
                float wobble = Mathf.Sin(t * 28f) * 32f;
                float freq = Mathf.Lerp(freqStart, freqEnd, t) + wobble;
                phase += 2f * Mathf.PI * freq / SampleRate;
                float saw = (Mathf.Sin(phase) + 0.5f * Mathf.Sin(phase * 2.02f) + 0.25f * Mathf.Sin(phase * 3.1f)) / 1.75f;
                data[i] = saw * env * 0.45f;
            }
            return CreateClip(name, data);
        }

        private static AudioClip BuildRattle(string name, float duration)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            var rng = new System.Random(101);
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float pulse = Mathf.Abs(Mathf.Sin(t * Mathf.PI * 3f));
                float env = (1f - t) * pulse;
                float s = Mathf.Sin(2f * Mathf.PI * 190f * t * duration) * 0.5f
                          + (float)(rng.NextDouble() * 2.0 - 1.0) * 0.5f;
                data[i] = s * env * 0.65f;
            }
            return CreateClip(name, data);
        }

        private static AudioClip BuildChime(string name, float duration, float f1, float f2)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float sec = t * duration;
                float env = Mathf.Exp(-t * 3.5f);
                float freq = t < 0.35f ? f1 : f2;
                data[i] = (Mathf.Sin(2f * Mathf.PI * freq * sec) + 0.35f * Mathf.Sin(2f * Mathf.PI * freq * 1.5f * sec)) * env * 0.45f;
            }
            return CreateClip(name, data);
        }

        private static AudioClip BuildGeneratorStart(string name, float duration)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            var rng = new System.Random(77);
            float phase = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float freq = Mathf.Lerp(32f, 115f, Mathf.Pow(t, 0.7f));
                phase += 2f * Mathf.PI * freq / SampleRate;
                float motor = Mathf.Sin(phase) * 0.6f + Mathf.Sin(phase * 2f) * 0.25f;
                float grit = (float)(rng.NextDouble() * 2.0 - 1.0) * 0.25f;
                float env = Mathf.Clamp01(t * 4f) * (1f - Mathf.Clamp01((t - 0.85f) * 6f));
                data[i] = Mathf.Clamp((motor + grit) * env * 0.85f, -1f, 1f);
            }
            return CreateClip(name, data);
        }

        private static AudioClip BuildGeneratorLoop(string name, float duration)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float sec = (float)i / SampleRate;
                float hum = Mathf.Sin(2f * Mathf.PI * 60f * sec) * 0.5f
                            + Mathf.Sin(2f * Mathf.PI * 120f * sec) * 0.28f
                            + Mathf.Sin(2f * Mathf.PI * 180f * sec) * 0.12f;
                float chug = 0.75f + 0.25f * Mathf.Sin(2f * Mathf.PI * 6f * sec);
                data[i] = hum * chug * 0.42f;
            }
            return CreateClip(name, data);
        }

        private static AudioClip BuildHeartbeat(string name, float duration)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float sec = t * duration;
                // Double thump: "lub-dub"
                float lub = Mathf.Exp(-Mathf.Pow((t - 0.12f) / 0.06f, 2f));
                float dub = Mathf.Exp(-Mathf.Pow((t - 0.34f) / 0.055f, 2f)) * 0.78f;
                float wave = Mathf.Sin(2f * Mathf.PI * 52f * sec) + 0.4f * Mathf.Sin(2f * Mathf.PI * 34f * sec);
                data[i] = Mathf.Clamp(wave * (lub + dub) * 0.75f, -1f, 1f);
            }
            return CreateClip(name, data);
        }

        private static AudioClip BuildDrone(string name, float duration, float f1, float f2, float gain)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float sec = (float)i / SampleRate;
                float t = (float)i / count;
                float slowMod = 0.7f + 0.3f * Mathf.Sin(2f * Mathf.PI * t);
                float w = Mathf.Sin(2f * Mathf.PI * f1 * sec) * 0.6f
                          + Mathf.Sin(2f * Mathf.PI * f2 * sec) * 0.3f
                          + Mathf.Sin(2f * Mathf.PI * (f1 * 0.5f) * sec) * 0.4f;
                data[i] = w * slowMod * gain;
            }
            return CreateClip(name, data);
        }

        private static AudioClip BuildChaseDrone(string name, float duration)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float sec = (float)i / SampleRate;
                float pulse = 0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * 4f * sec);
                // Dissonant tritone tension drone
                float w = Mathf.Sin(2f * Mathf.PI * 65f * sec) * 0.5f
                          + Mathf.Sin(2f * Mathf.PI * 92f * sec) * 0.35f
                          + Mathf.Sin(2f * Mathf.PI * 195f * sec) * 0.15f;
                data[i] = Mathf.Clamp(w * pulse * 0.65f, -1f, 1f);
            }
            return CreateClip(name, data);
        }

        private static AudioClip BuildGrowl(string name, float duration)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            var rng = new System.Random(666);
            float phase = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float env = Mathf.Sin(t * Mathf.PI) * (1f - t * 0.3f);
                float freq = Mathf.Lerp(95f, 44f, t) + Mathf.Sin(t * 45f) * 14f;
                phase += 2f * Mathf.PI * freq / SampleRate;
                float baseTone = (float)Math.Tanh(Mathf.Sin(phase) * 2.5f);
                float rasp = (float)(rng.NextDouble() * 2.0 - 1.0) * 0.35f;
                data[i] = Mathf.Clamp((baseTone * 0.65f + rasp) * env * 0.85f, -1f, 1f);
            }
            return CreateClip(name, data);
        }

        private static AudioClip BuildHurt(string name, float duration)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            var rng = new System.Random(911);
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float env = Mathf.Exp(-t * 5.5f);
                float impact = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(160f, 38f, t) * t * duration);
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                data[i] = Mathf.Clamp((impact * 0.6f + noise * 0.55f) * env * 0.9f, -1f, 1f);
            }
            return CreateClip(name, data);
        }

        private static AudioClip BuildJumpscare(string name, float duration)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            var rng = new System.Random(1313);
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float sec = t * duration;
                float env = Mathf.Clamp01(t * 35f) * Mathf.Exp(-t * 2.1f);
                float screech = Mathf.Sin(2f * Mathf.PI * 520f * sec) * 0.35f
                                + Mathf.Sin(2f * Mathf.PI * 735f * sec) * 0.3f
                                + Mathf.Sin(2f * Mathf.PI * 62f * sec) * 0.5f;
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0) * 0.45f;
                data[i] = Mathf.Clamp((float)Math.Tanh((screech + noise) * 1.8f) * env * 0.95f, -1f, 1f);
            }
            return CreateClip(name, data);
        }

        private static AudioClip BuildSoftPianoLoop(string name, float duration)
        {
            // Delicate melancholic A-minor music-box / porcelain piano arpeggio
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            float[] notes = { 220.0f, 261.63f, 329.63f, 392.0f, 329.63f, 293.66f, 261.63f, 246.94f };
            float stepDur = duration / notes.Length;

            for (int i = 0; i < count; i++)
            {
                float sec = (float)i / SampleRate;
                int noteIdx = Mathf.Min(notes.Length - 1, (int)(sec / stepDur));
                float localT = sec - noteIdx * stepDur;
                float env = Mathf.Exp(-localT * 3.1f) * Mathf.Clamp01(localT * 60f);
                float f = notes[noteIdx];
                float tone = Mathf.Sin(2f * Mathf.PI * f * localT) * 0.65f
                             + Mathf.Sin(2f * Mathf.PI * f * 2f * localT) * 0.22f
                             + Mathf.Sin(2f * Mathf.PI * f * 3f * localT) * 0.08f;
                data[i] = tone * env * 0.36f;
            }
            return CreateClip(name, data);
        }

        private static AudioClip BuildChildSob(string name, float duration)
        {
            // Fragile trembling child sobbing (slowed down for Ampas's voice twist!)
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            var rng = new System.Random(2026);
            float phase = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float pulse = Mathf.Abs(Mathf.Sin(t * Mathf.PI * 2.5f));
                float env = Mathf.Sin(t * Mathf.PI) * (0.4f + 0.6f * pulse);
                float freq = Mathf.Lerp(430f, 310f, t) + Mathf.Sin(t * 36f) * 22f;
                phase += 2f * Mathf.PI * freq / SampleRate;
                float voice = Mathf.Sin(phase) * 0.6f + Mathf.Sin(phase * 2f) * 0.25f;
                float breath = (float)(rng.NextDouble() * 2.0 - 1.0) * 0.18f;
                data[i] = Mathf.Clamp((voice + breath) * env * 0.55f, -1f, 1f);
            }
            return CreateClip(name, data);
        }

        private static AudioClip BuildTvStatic(string name, float duration)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            var rng = new System.Random(808);
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float stutter = Mathf.Sin(t * Mathf.PI * 14f) > -0.25f ? 1f : 0.2f;
                float hiss = (float)(rng.NextDouble() * 2.0 - 1.0) * 0.35f;
                float hum = Mathf.Sin(2f * Mathf.PI * 50f * t * duration) * 0.2f;
                data[i] = (hiss + hum) * stutter * 0.4f;
            }
            return CreateClip(name, data);
        }

        private static AudioClip BuildMechanicalChoir(string name, float duration)
        {
            // Cold, emotionless White Cathedral wordless choir chord (C4 - G4 - B4 - E5 sterile shimmer)
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            float[] freqs = { 261.63f, 392.00f, 493.88f, 659.25f };
            for (int i = 0; i < count; i++)
            {
                float sec = (float)i / SampleRate;
                float pulse = 0.85f + 0.15f * Mathf.Sin(2f * Mathf.PI * 0.5f * sec);
                float sum = 0f;
                for (int f = 0; f < freqs.Length; f++)
                {
                    sum += Mathf.Sin(2f * Mathf.PI * freqs[f] * sec) * (0.35f / (f * 0.4f + 1f));
                }
                data[i] = sum * pulse * 0.35f;
            }
            return CreateClip(name, data);
        }

        private static AudioClip BuildWhiteFire(string name, float duration)
        {
            // Cold, blinding, pressurized sterile fire roar
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            var rng = new System.Random(777);
            for (int i = 0; i < count; i++)
            {
                float sec = (float)i / SampleRate;
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                float shimmer = Mathf.Sin(2f * Mathf.PI * 820f * sec) * 0.18f + Mathf.Sin(2f * Mathf.PI * 110f * sec) * 0.35f;
                data[i] = Mathf.Clamp((noise * 0.55f + shimmer) * 0.65f, -1f, 1f);
            }
            return CreateClip(name, data);
        }

        private static AudioClip BuildMirrorShatter(string name, float duration)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            var rng = new System.Random(3030);
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float sec = t * duration;
                float env = Mathf.Exp(-t * 3.8f);
                float shards = Mathf.Sin(2f * Mathf.PI * 1950f * sec) * 0.28f
                               + Mathf.Sin(2f * Mathf.PI * 2840f * sec) * 0.22f
                               + Mathf.Sin(2f * Mathf.PI * 112f * sec) * 0.35f;
                float burst = (float)(rng.NextDouble() * 2.0 - 1.0) * 0.65f;
                data[i] = Mathf.Clamp((shards + burst) * env * 0.9f, -1f, 1f);
            }
            return CreateClip(name, data);
        }

        private static AudioClip BuildKintsugiChord(string name, float duration)
        {
            // Warm radiant major-9th chord (F3 - A3 - C4 - E4 - G4) for True Ending: Retakan Emas
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            float[] freqs = { 174.61f, 220.00f, 261.63f, 329.63f, 392.00f };
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float sec = t * duration;
                float env = Mathf.Clamp01(t * 2.5f) * (1f - Mathf.Clamp01((t - 0.78f) * 4.5f));
                float sum = 0f;
                for (int f = 0; f < freqs.Length; f++)
                {
                    sum += Mathf.Sin(2f * Mathf.PI * freqs[f] * sec) * (0.28f / (1f + f * 0.15f));
                }
                data[i] = sum * env * 0.65f;
            }
            return CreateClip(name, data);
        }

        private static AudioClip BuildSplash(string name, float duration)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            var rng = new System.Random(404);
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float env = Mathf.Sin(t * Mathf.PI) * Mathf.Exp(-t * 2.2f);
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                float droplet = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(900f, 420f, t) * t * duration) * 0.25f;
                data[i] = Mathf.Clamp((noise * 0.65f + droplet) * env * 0.6f, -1f, 1f);
            }
            return CreateClip(name, data);
        }
    }
}
