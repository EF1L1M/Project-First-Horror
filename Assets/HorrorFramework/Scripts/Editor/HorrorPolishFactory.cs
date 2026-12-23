#if UNITY_EDITOR
using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
using HorrorFramework.Audio;
using HorrorFramework.Player;

namespace HorrorFramework.EditorTools
{
    public enum ProceduralTextureStyle
    {
        MoldPlaster,
        WoodPlanks,
        WhiteMarble,
        WetMud,
        RustedMetal
    }

    /// <summary>
    /// Shared Editor polish factory that loads our custom 3D .obj models, 512x512 PBR Albedo/Normal maps,
    /// transparent crack/grime decals, 39 studio-layered .wav audio clips, FPS Viewmodel tools,
    /// dust/spark particles, AudioReverbZones, Reflection Probes, and Static GI flags.
    /// </summary>
    public static class HorrorPolishFactory
    {
        private const string ModelsDir = "Assets/HorrorFramework/Models";
        private const string PbrTexDir = "Assets/HorrorFramework/Textures/PBR";
        private const string WavDir = "Assets/HorrorFramework/Audio/WAV";

        public static void ApplyProceduralPBR(Material mat, ProceduralTextureStyle style, Vector2 tiling)
        {
            if (mat == null) return;

            string baseName = style switch
            {
                ProceduralTextureStyle.WoodPlanks => "OldWoodPlanks",
                ProceduralTextureStyle.WhiteMarble => "WhiteMarble",
                ProceduralTextureStyle.WetMud => "WetMud",
                ProceduralTextureStyle.RustedMetal => "RustedMetal",
                _ => "MoldPlaster"
            };

            string albedoPath = $"{PbrTexDir}/T_{baseName}_Albedo.png";
            string normalPath = $"{PbrTexDir}/T_{baseName}_Normal.png";

            ConfigureTextureImport(albedoPath, isNormal: false, alphaIsTransparency: false);
            ConfigureTextureImport(normalPath, isNormal: true, alphaIsTransparency: false);

            Texture2D albedo = AssetDatabase.LoadAssetAtPath<Texture2D>(albedoPath);
            Texture2D normal = AssetDatabase.LoadAssetAtPath<Texture2D>(normalPath);

            if (albedo != null)
            {
                if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", albedo);
                mat.mainTexture = albedo;
                mat.mainTextureScale = tiling;
            }
            if (normal != null && mat.HasProperty("_BumpMap"))
            {
                mat.EnableKeyword("_NORMALMAP");
                mat.SetTexture("_BumpMap", normal);
                if (mat.HasProperty("_BumpScale")) mat.SetFloat("_BumpScale", 0.9f);
            }

            EditorUtility.SetDirty(mat);
        }

        public static void ApplyKintsugiTexture(Material mat)
        {
            if (mat == null) return;
            string path = $"{PbrTexDir}/T_KintsugiGold_Albedo.png";
            ConfigureTextureImport(path, false, false);
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (tex != null)
            {
                if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
                mat.mainTexture = tex;
            }
            EditorUtility.SetDirty(mat);
        }

        private static void ConfigureTextureImport(string assetPath, bool isNormal, bool alphaIsTransparency)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) return;

            bool dirty = false;
            TextureImporterType desiredType = isNormal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            if (importer.textureType != desiredType) { importer.textureType = desiredType; dirty = true; }
            if (importer.wrapMode != TextureWrapMode.Repeat && !alphaIsTransparency) { importer.wrapMode = TextureWrapMode.Repeat; dirty = true; }
            if (importer.alphaIsTransparency != alphaIsTransparency) { importer.alphaIsTransparency = alphaIsTransparency; dirty = true; }
            if (importer.anisoLevel < 4) { importer.anisoLevel = 4; dirty = true; }

            if (dirty) importer.SaveAndReimport();
        }

        /// <summary>
        /// Instantiates one of our custom 3D .obj models from Assets/HorrorFramework/Models/ and applies material.
        /// Falls back to a cube if the .obj is not yet imported.
        /// </summary>
        public static GameObject InstantiateModel(
            string objFilename,
            string instanceName,
            Transform parent,
            Vector3 localPos,
            Quaternion localRot,
            Vector3 localScale,
            Material mat,
            bool stripColliders = true,
            bool markStatic = false)
        {
            string assetPath = $"{ModelsDir}/{objFilename}";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            GameObject instance;

            if (prefab != null)
            {
                instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
                instance.name = instanceName;
                instance.transform.localPosition = localPos;
                instance.transform.localRotation = localRot;
                instance.transform.localScale = localScale;
            }
            else
            {
                instance = GameObject.CreatePrimitive(PrimitiveType.Cube);
                instance.name = instanceName;
                instance.transform.SetParent(parent, false);
                instance.transform.localPosition = localPos;
                instance.transform.localRotation = localRot;
                instance.transform.localScale = localScale;
            }

            if (stripColliders)
            {
                foreach (var c in instance.GetComponentsInChildren<Collider>(true))
                    UnityEngine.Object.DestroyImmediate(c);
            }

            if (mat != null)
            {
                foreach (var r in instance.GetComponentsInChildren<Renderer>(true))
                    r.sharedMaterial = mat;
            }

            if (markStatic)
            {
                foreach (var t in instance.GetComponentsInChildren<Transform>(true))
                    t.gameObject.isStatic = true;
            }

            return instance;
        }

        /// <summary>
        /// Automatically loads all 39 studio-layered .wav files from Assets/HorrorFramework/Audio/WAV/
        /// into HorrorAudioManager.Library so every SFX, surface step, and music cue uses real AudioClips.
        /// </summary>
        public static void AutoAssignWavAudioLibrary(HorrorAudioManager audioMgr)
        {
            if (audioMgr == null) return;
            var lib = audioMgr.Library;

            AudioClip Load(string wavName)
            {
                string fullPath = $"{WavDir}/{wavName}";
                ConfigureAudioImport(fullPath, wavName.StartsWith("MUS_") || wavName.Contains("Loop") || wavName.Contains("Static"));
                return AssetDatabase.LoadAssetAtPath<AudioClip>(fullPath);
            }

            lib.footstep = Load("SFX_Step_Concrete_01.wav") ?? Load("SFX_Step_Concrete.wav");
            lib.sprintFootstep = Load("SFX_Step_Sprint.wav");
            lib.concreteSteps = LoadVariations("SFX_Step_Concrete");
            lib.woodSteps = LoadVariations("SFX_Step_Wood");
            lib.metalSteps = LoadVariations("SFX_Step_Metal");
            lib.waterSteps = LoadVariations("SFX_Step_Water");
            lib.mudSteps = LoadVariations("SFX_Step_Mud");
            lib.marbleSteps = LoadVariations("SFX_Step_Marble");

            lib.flashlightClick = Load("SFX_FlashlightClick.wav");
            lib.doorCreak = Load("SFX_DoorCreak.wav");
            lib.doorLocked = Load("SFX_DoorLocked.wav");
            lib.lockerCreak = Load("SFX_LockerCreak.wav");
            lib.itemPickup = Load("SFX_ItemPickup.wav");
            lib.fuseInsert = Load("SFX_FuseInsert.wav");
            lib.generatorStart = Load("SFX_GeneratorStart.wav");
            lib.generatorLoop = Load("SFX_GeneratorLoop.wav");
            lib.heartbeat = Load("SFX_Heartbeat.wav");
            lib.ambientDrone = Load("MUS_AmbientDrone.wav");
            lib.chaseDrone = Load("MUS_ChaseDrone.wav");
            lib.stalkerGrowl = Load("SFX_StalkerGrowl.wav");
            lib.playerHurt = Load("SFX_PlayerHurt.wav");
            lib.jumpscareStinger = Load("SFX_Jumpscare.wav");
            lib.victoryChime = Load("SFX_Victory.wav");
            lib.pianoSoft = Load("MUS_PianoSoft.wav");
            lib.childSob = Load("SFX_ChildSob.wav");
            lib.scissorSnip = Load("SFX_ScissorSnip.wav");
            lib.distantBang = Load("SFX_DistantBang.wav");
            lib.pitFallImpact = Load("SFX_PitFallWet.wav");
            lib.padlockEcho = Load("SFX_PadlockEcho.wav");
            lib.tvStaticStutter = Load("SFX_TvStatic.wav");
            lib.mechanicalChoir = Load("MUS_MechanicalChoir.wav");
            lib.glassShardChime = Load("SFX_GlassShard.wav");
            lib.whiteFireRoar = Load("SFX_WhiteFire.wav");
            lib.stitchThread = Load("SFX_StitchThread.wav");
            lib.resonanceHum = Load("SFX_ResonanceHum.wav");
            lib.overseerAlarm = Load("SFX_OverseerAlarm.wav");
            lib.ecgBeep = Load("SFX_EcgBeep.wav");
            lib.mirrorShatter = Load("SFX_MirrorShatter.wav");
            lib.kintsugiWarmChord = Load("MUS_KintsugiWarm.wav");
            lib.phoneRing = Load("SFX_PhoneRing.wav");

            EnsureAndWireAudioMixer(audioMgr);
            EditorUtility.SetDirty(audioMgr);
        }

        [MenuItem("Tools/Horror Game/Create & Wire AudioMixer", priority = 21)]
        public static void CreateOrRefreshAudioMixerMenu()
        {
            AudioMixer mixer = GetOrCreateHorrorAudioMixer();
            if (mixer != null)
            {
                HorrorAudioManager mgr = UnityEngine.Object.FindFirstObjectByType<HorrorAudioManager>();
                if (mgr != null) EnsureAndWireAudioMixer(mgr);
                Selection.activeObject = mixer;
                Debug.Log("[HorrorPolishFactory] HorrorAudioMixer ready at Assets/HorrorFramework/Audio/HorrorAudioMixer.mixer");
            }
        }

        public static void EnsureAndWireAudioMixer(HorrorAudioManager audioMgr)
        {
            if (audioMgr == null) return;
            AudioMixer mixer = GetOrCreateHorrorAudioMixer();
            if (mixer == null) return;

            AudioMixerGroup FindGroup(string name)
            {
                AudioMixerGroup[] matches = mixer.FindMatchingGroups(name);
                return matches != null && matches.Length > 0 ? matches[0] : null;
            }

            audioMgr.ConfigureAudioMixer(
                mixer,
                FindGroup("SFX") ?? FindGroup("Master"),
                FindGroup("Music") ?? FindGroup("Master"),
                FindGroup("Ambience") ?? FindGroup("Master"));
            EditorUtility.SetDirty(audioMgr);
        }

        private static AudioMixer GetOrCreateHorrorAudioMixer()
        {
            const string mixerDir = "Assets/HorrorFramework/Audio";
            const string mixerPath = mixerDir + "/HorrorAudioMixer.mixer";
            if (!Directory.Exists(mixerDir)) Directory.CreateDirectory(mixerDir);

            AudioMixer existing = AssetDatabase.LoadAssetAtPath<AudioMixer>(mixerPath);
            if (existing != null) return existing;

            try
            {
                Type ctrlType = Type.GetType("UnityEditor.Audio.AudioMixerController, UnityEditor");
                if (ctrlType == null) return null;

                MethodInfo createMethod = ctrlType.GetMethod("CreateMixerControllerAtPath", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                if (createMethod == null) return null;

                object controller = createMethod.Invoke(null, new object[] { mixerPath });
                if (controller == null) return null;

                // Create SFX, Music, and Ambience child groups under Master
                PropertyInfo masterProp = ctrlType.GetProperty("masterGroup", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                MethodInfo createNewGroup = ctrlType.GetMethod("CreateNewGroup", new[] { typeof(string), typeof(bool) });
                MethodInfo addChild = ctrlType.GetMethod("AddChildToParent", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

                object masterGroup = masterProp?.GetValue(controller);
                if (masterGroup != null && createNewGroup != null && addChild != null)
                {
                    foreach (string grpName in new[] { "SFX", "Music", "Ambience" })
                    {
                        object childGrp = createNewGroup.Invoke(controller, new object[] { grpName, false });
                        if (childGrp != null)
                        {
                            addChild.Invoke(controller, new[] { childGrp, masterGroup });
                        }
                    }
                }

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                return AssetDatabase.LoadAssetAtPath<AudioMixer>(mixerPath);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[HorrorPolishFactory] Could not auto-generate AudioMixer ({ex.Message}). Linear bus mixing remains active.");
                return null;
            }
        }

        private static void ConfigureAudioImport(string assetPath, bool isLoopingMusic)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as AudioImporter;
            if (importer == null) return;
            var settings = importer.defaultSampleSettings;
            var desiredLoad = isLoopingMusic ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            var desiredFmt = isLoopingMusic ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.PCM;
            if (settings.loadType != desiredLoad || settings.compressionFormat != desiredFmt)
            {
                settings.loadType = desiredLoad;
                settings.compressionFormat = desiredFmt;
                settings.quality = 0.85f;
                importer.defaultSampleSettings = settings;
                importer.SaveAndReimport();
            }
        }

        private static AudioClip[] LoadVariations(string baseName)
        {
            var list = new System.Collections.Generic.List<AudioClip>();
            for (int i = 1; i <= 3; i++)
            {
                var c = AssetDatabase.LoadAssetAtPath<AudioClip>($"{WavDir}/{baseName}_{i:00}.wav");
                if (c != null) list.Add(c);
            }
            if (list.Count == 0)
            {
                var fallback = AssetDatabase.LoadAssetAtPath<AudioClip>($"{WavDir}/{baseName}.wav");
                if (fallback != null) list.Add(fallback);
            }
            return list.Count > 0 ? list.ToArray() : null;
        }

        public static void AttachPlayerAudioAndViewmodel(Camera playerCam)
        {
            if (playerCam == null) return;

            if (playerCam.GetComponent<PlayerAudioFilterController>() == null)
            {
                playerCam.gameObject.AddComponent<PlayerAudioFilterController>();
            }

            GameObject vmRoot = new GameObject("FPS_Viewmodel");
            vmRoot.transform.SetParent(playerCam.transform, false);

            Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Material skinMat = new Material(lit) { color = new Color(0.84f, 0.68f, 0.58f) };
            Material darkMetalMat = new Material(lit) { color = new Color(0.22f, 0.24f, 0.28f) };
            ApplyProceduralPBR(darkMetalMat, ProceduralTextureStyle.RustedMetal, Vector2.one);
            Material silverMat = new Material(lit) { color = new Color(0.86f, 0.89f, 0.94f) };
            if (silverMat.HasProperty("_Metallic")) silverMat.SetFloat("_Metallic", 0.88f);
            if (silverMat.HasProperty("_Smoothness")) silverMat.SetFloat("_Smoothness", 0.85f);

            // Left Hand + Custom 3D Flashlight (.obj)
            GameObject leftPivot = new GameObject("LeftHandPivot");
            leftPivot.transform.SetParent(vmRoot.transform, false);
            leftPivot.transform.localPosition = new Vector3(-0.24f, -0.22f, 0.36f);
            GameObject leftArm = CreateNoColliderPrim(PrimitiveType.Capsule, "LeftArm", leftPivot.transform, new Vector3(0, -0.05f, -0.1f), new Vector3(0.065f, 0.16f, 0.065f), Quaternion.Euler(78f, 8f, 0f), skinMat);
            GameObject flBody = InstantiateModel("SM_Flashlight.obj", "FlashlightMesh", leftPivot.transform, new Vector3(0.02f, 0.02f, 0.06f), Quaternion.identity, Vector3.one, darkMetalMat);

            // Right Hand + Custom 3D Surgical Scissors (.obj) & Large Sewing Needle (.obj)
            GameObject rightPivot = new GameObject("RightHandPivot");
            rightPivot.transform.SetParent(vmRoot.transform, false);
            rightPivot.transform.localPosition = new Vector3(0.24f, -0.22f, 0.38f);
            GameObject rightArm = CreateNoColliderPrim(PrimitiveType.Capsule, "RightArm", rightPivot.transform, new Vector3(0, -0.05f, -0.1f), new Vector3(0.065f, 0.16f, 0.065f), Quaternion.Euler(78f, -8f, 0f), skinMat);
            GameObject scissors = InstantiateModel("SM_SurgicalScissors.obj", "SurgicalScissorsMesh", rightPivot.transform, new Vector3(-0.02f, 0.03f, 0.12f), Quaternion.Euler(10f, -8f, 18f), Vector3.one, silverMat);
            GameObject needle = InstantiateModel("SM_SewingNeedle.obj", "SewingNeedleMesh", rightPivot.transform, new Vector3(-0.01f, 0.03f, 0.12f), Quaternion.Euler(-8f, -6f, 0f), Vector3.one, silverMat);

            FPSViewmodelController vm = vmRoot.AddComponent<FPSViewmodelController>();
            vm.Configure(leftPivot.transform, rightPivot.transform, flBody, scissors, needle,
                new[] { leftArm.GetComponent<Renderer>(), rightArm.GetComponent<Renderer>() });
        }

        private static GameObject CreateNoColliderPrim(PrimitiveType prim, string name, Transform parent, Vector3 localPos, Vector3 localScale, Quaternion localRot, Material mat)
        {
            var g = GameObject.CreatePrimitive(prim);
            g.name = name;
            g.transform.SetParent(parent, false);
            g.transform.localPosition = localPos;
            g.transform.localScale = localScale;
            g.transform.localRotation = localRot;
            UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>());
            g.GetComponent<Renderer>().sharedMaterial = mat;
            return g;
        }

        public static void CreateAlphaDecal(Transform parent, string decalFilename, Vector3 pos, Quaternion rot, Vector3 scale)
        {
            string texPath = $"{PbrTexDir}/{decalFilename}";
            ConfigureTextureImport(texPath, isNormal: false, alphaIsTransparency: true);
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);

            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = $"Decal_{Path.GetFileNameWithoutExtension(decalFilename)}";
            quad.transform.SetParent(parent, false);
            quad.transform.position = pos;
            quad.transform.rotation = rot;
            quad.transform.localScale = scale;
            UnityEngine.Object.DestroyImmediate(quad.GetComponent<Collider>());

            Shader sh = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Transparent");
            Material m = new Material(sh);
            if (tex != null)
            {
                if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
                m.mainTexture = tex;
            }
            if (m.HasProperty("_Surface"))
            {
                m.SetFloat("_Surface", 1f); // Transparent
                m.SetFloat("_Blend", 0f);
                m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                m.SetInt("_ZWrite", 0);
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.renderQueue = 3000;
            }
            quad.GetComponent<Renderer>().sharedMaterial = m;
        }

        public static void CreateDustMotes(Transform parent, Vector3 center, Vector3 boxSize, Color color, int maxParticles = 140)
        {
            GameObject go = new GameObject("Particles_DustMotes");
            go.transform.SetParent(parent, false);
            go.transform.position = center;

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 8f;
            main.startSpeed = 0.14f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.065f);
            main.startColor = color;
            main.maxParticles = maxParticles;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.rateOverTime = maxParticles / 7f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = boxSize;

            var rend = go.GetComponent<ParticleSystemRenderer>();
            Shader pShader = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Particles/Standard Unlit");
            if (pShader != null) rend.sharedMaterial = new Material(pShader) { color = color };
        }

        public static void CreateSparkEmitter(Transform parent, Vector3 pos, Color sparkColor)
        {
            GameObject go = new GameObject("Particles_Sparks");
            go.transform.SetParent(parent, false);
            go.transform.position = pos;

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 0.65f;
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.4f, 3.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.02f, 0.05f);
            main.startColor = sparkColor;
            main.gravityModifier = 1.2f;

            var emission = ps.emission;
            emission.rateOverTime = 8f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 35f;

            var rend = go.GetComponent<ParticleSystemRenderer>();
            Shader pShader = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Particles/Standard Unlit");
            if (pShader != null) rend.sharedMaterial = new Material(pShader) { color = sparkColor };
        }

        public static void CreateReverbZone(Transform parent, string name, Vector3 pos, float minDist, float maxDist, AudioReverbPreset preset)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            AudioReverbZone rz = go.AddComponent<AudioReverbZone>();
            rz.minDistance = minDist;
            rz.maxDistance = maxDist;
            rz.reverbPreset = preset;
        }

        public static void CreateReflectionProbe(Transform parent, string name, Vector3 pos, Vector3 boxSize)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            ReflectionProbe rp = go.AddComponent<ReflectionProbe>();
            rp.mode = UnityEngine.Rendering.ReflectionProbeMode.Baked;
            rp.size = boxSize;
            rp.intensity = 0.75f;
        }

        public static void MarkHierarchyStaticForGI(GameObject root)
        {
            if (root == null) return;
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t.gameObject.isStatic)
                {
                    GameObjectUtility.SetStaticEditorFlags(
                        t.gameObject,
                        StaticEditorFlags.ContributeGI | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic | StaticEditorFlags.BatchingStatic);
                }

                // Auto-attach explicit SurfaceMaterialTag on floor/ramp/pool geometry for accurate surface footsteps
                string n = t.name.ToLowerInvariant();
                if (t.GetComponent<SurfaceMaterialTag>() == null && (n.Contains("floor") || n.Contains("ramp") || n.Contains("water") || n.Contains("pool") || n.Contains("mud") || n.Contains("pit") || n.Contains("trapdoor") || n.Contains("base")))
                {
                    FootstepSurface surf = FootstepSurface.Concrete;
                    if (n.Contains("water") || n.Contains("pool")) surf = FootstepSurface.Water;
                    else if (n.Contains("mud") || n.Contains("pit")) surf = FootstepSurface.Mud;
                    else if (n.Contains("wood") || n.Contains("dorm") || n.Contains("f1_floor") || n.Contains("ramp_f1")) surf = FootstepSurface.Wood;
                    else if (n.Contains("marble") || n.Contains("cat_") || n.Contains("f3_") || n.Contains("arena_floor_white") || n.Contains("trapdoor") || n.Contains("campus_floor") || n.Contains("throne_floor")) surf = FootstepSurface.Marble;
                    else if (n.Contains("metal") || n.Contains("chute")) surf = FootstepSurface.Metal;

                    t.gameObject.AddComponent<SurfaceMaterialTag>().Configure(surf);
                }
            }
        }
    }
}
#endif
