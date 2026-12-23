#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif
using HorrorFramework.AI;
using HorrorFramework.Atmosphere;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Input;
using HorrorFramework.Interaction;
using HorrorFramework.Inventory;
using HorrorFramework.Player;
using HorrorFramework.UI;

namespace HorrorFramework.EditorTools
{
    /// <summary>
    /// 1-click Unity 6 URP Prototype Builder.
    /// Generates ScriptableObjects, URP Pipeline/Volume assets, multi-room looping greybox level,
    /// NavMesh, Player, Stalker AI + AI Director, Interactables, and full Menu/HUD Canvas.
    /// </summary>
    public static class HorrorPrototypeBuilder
    {
        private const string BasePath = "Assets/HorrorFramework";
        private const string DataPath = BasePath + "/Data";
        private const string MaterialsPath = BasePath + "/Materials";
        private const string SettingsPath = BasePath + "/Settings";
        private const string ScenesPath = BasePath + "/Scenes";
        private const string SceneFile = ScenesPath + "/HorrorPrototype.unity";

        private static Font _uiFont;

        [MenuItem("Tools/Horror Game/Sync Project Version", priority = 2)]
        public static void SyncProjectVersion()
        {
            PlayerSettings.bundleVersion = GameVersion.SemanticVersion;
            Debug.Log($"[HorrorPrototypeBuilder] Synced Unity PlayerSettings.bundleVersion to {GameVersion.SemanticVersion}");
        }

        [MenuItem("Tools/Horror Game/Build Playable Prototype Scene", priority = 1)]
        public static void BuildPlayablePrototype()
        {
            SyncProjectVersion();
            EnsureDirectories();
            EnsureURPAsset();
            _uiFont = LoadSafeUIFont();

            // Create ScriptableObject data assets
            var fuseItem = CreateOrLoadItem("Item_Fuse", "item_fuse", "Industrial Fuse",
                "High-voltage fuse required to restore generator power.", ItemType.Fuse, 0f, new Color(1f, 0.78f, 0.2f), "FUSE");
            var batteryItem = CreateOrLoadItem("Item_Battery", "item_battery", "Flashlight Battery",
                "Recharges flashlight power by 65%.", ItemType.Battery, 65f, new Color(0.35f, 0.85f, 1f), "BAT");
            var medkitItem = CreateOrLoadItem("Item_Medkit", "item_medkit", "First-Aid Medkit",
                "Treats wounds and restores 2 hits of health.", ItemType.Medkit, 2f, new Color(1f, 0.35f, 0.38f), "MED");
            var keyItem = CreateOrLoadItem("Item_Key", "item_storage_key", "Maintenance Key",
                "A rusted key for locked facility doors (ready for future story puzzles).", ItemType.Key, 0f, new Color(0.95f, 0.9f, 0.65f), "KEY");

            var note01 = CreateOrLoadNote("Note_01_Arrival", "note_01", "Facility Intake Memo", "Night Shift Supervisor",
                "PLACEHOLDER STORY NOTE #1\n\n" +
                "The backup generator failed and the South Exit Airlock is sealed.\n" +
                "Three industrial fuses were scattered across the facility wings:\n" +
                "  - Medical Bay (North-West)\n" +
                "  - Archive Office (South-West)\n" +
                "  - Security Storage (North-East)\n\n" +
                "Bring all 3 fuses to the Generator Room in the South-East Wing. " +
                "You can edit this NoteData asset anytime to write your own story.");

            var note02 = CreateOrLoadNote("Note_02_Generator", "note_02", "Generator Startup Warning", "Chief Engineer",
                "PLACEHOLDER STORY NOTE #2\n\n" +
                "WARNING: Igniting the turbine produces extreme acoustic vibration.\n" +
                "Whatever is stalking the hallways WILL rush toward the Generator Room the second you pull the switch.\n\n" +
                "Hide inside the locker in the corner or sprint west through the looping corridor toward the South Exit Airlock!");

            var note03 = CreateOrLoadNote("Note_03_Survival", "note_03", "Torn Field Journal", "Unknown",
                "PLACEHOLDER STORY NOTE #3\n\n" +
                "1. Turn OFF your flashlight [F] when it patrols nearby — light gives you away from twice as far.\n" +
                "2. Crouch [Ctrl/C] to quiet your footsteps.\n" +
                "3. Lockers keep you safe ONLY if it does not see you climb inside.\n" +
                "4. If it hits you, keep running! You can survive two blows, and Medkits restore health.");

            var allItems = new List<ItemData> { fuseItem, batteryItem, medkitItem, keyItem };
            var allNotes = new List<NoteData> { note01, note02, note03 };

            // Create URP Materials
            Material wallMat = CreateOrLoadMaterial("Mat_Wall", new Color(0.16f, 0.17f, 0.19f), 0.12f, 0.25f);
            Material floorMat = CreateOrLoadMaterial("Mat_Floor", new Color(0.11f, 0.11f, 0.12f), 0.18f, 0.35f);
            HorrorPolishFactory.ApplyProceduralPBR(wallMat, ProceduralTextureStyle.MoldPlaster, new Vector2(4f, 1.5f));
            HorrorPolishFactory.ApplyProceduralPBR(floorMat, ProceduralTextureStyle.MoldPlaster, new Vector2(10f, 10f));
            Material ceilingMat = CreateOrLoadMaterial("Mat_Ceiling", new Color(0.08f, 0.08f, 0.09f), 0.05f, 0.15f);
            Material doorMat = CreateOrLoadMaterial("Mat_Door", new Color(0.24f, 0.19f, 0.15f), 0.25f, 0.3f);
            Material lockerMat = CreateOrLoadMaterial("Mat_Locker", new Color(0.18f, 0.24f, 0.26f), 0.55f, 0.35f);
            Material metalMat = CreateOrLoadMaterial("Mat_Metal", new Color(0.25f, 0.26f, 0.28f), 0.65f, 0.45f);
            Material noteMat = CreateOrLoadMaterial("Mat_NotePaper", new Color(0.86f, 0.82f, 0.7f), 0f, 0.2f);
            Material fuseMat = CreateOrLoadMaterial("Mat_Fuse", new Color(0.95f, 0.72f, 0.12f), 0.4f, 0.6f, new Color(0.95f, 0.65f, 0.1f) * 0.65f);
            Material batteryMat = CreateOrLoadMaterial("Mat_Battery", new Color(0.2f, 0.75f, 0.95f), 0.5f, 0.6f, new Color(0.15f, 0.6f, 0.85f) * 0.5f);
            Material medkitMat = CreateOrLoadMaterial("Mat_Medkit", new Color(0.85f, 0.15f, 0.18f), 0.15f, 0.4f, new Color(0.6f, 0.08f, 0.08f) * 0.4f);
            Material stalkerBodyMat = CreateOrLoadMaterial("Mat_StalkerBody", new Color(0.05f, 0.04f, 0.05f), 0.2f, 0.55f);
            Material stalkerEyeMat = CreateOrLoadMaterial("Mat_StalkerEye", new Color(1f, 0.1f, 0.08f), 0f, 0.9f, new Color(1f, 0.12f, 0.08f) * 3.5f);
            Material indicatorMat = CreateOrLoadMaterial("Mat_Indicator", new Color(0.85f, 0.1f, 0.1f), 0.2f, 0.8f, new Color(0.85f, 0.1f, 0.1f) * 2f);

            // Start fresh scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ConfigureAtmosphereRenderSettings();

            // 1. Build Level Geometry + Bake NavMesh + GI & Atmosphere Polish
            GameObject levelRoot = new GameObject("LevelGeometry");
            BuildGreyboxFacility(levelRoot.transform, wallMat, floorMat, ceilingMat, metalMat);
            HorrorPolishFactory.MarkHierarchyStaticForGI(levelRoot);
            HorrorPolishFactory.CreateDustMotes(levelRoot.transform, new Vector3(0, 1.8f, 0), new Vector3(36, 3.2f, 36), new Color(0.85f, 0.88f, 0.92f, 0.35f));
            HorrorPolishFactory.CreateSparkEmitter(levelRoot.transform, new Vector3(16.2f, 1.5f, -15.4f), new Color(1f, 0.8f, 0.35f));
            HorrorPolishFactory.CreateReverbZone(levelRoot.transform, "Reverb_Facility", Vector3.zero, 12f, 28f, AudioReverbPreset.Hallway);
            HorrorPolishFactory.CreateReflectionProbe(levelRoot.transform, "Probe_Facility", new Vector3(0, 2f, 0), new Vector3(40, 6, 40));
            NavMeshSurface navSurface = levelRoot.AddComponent<NavMeshSurface>();
            navSurface.collectObjects = CollectObjects.Children;
            navSurface.BuildNavMesh();

            // 2. Build Patrol Waypoints for Stalker & AI Director
            List<Transform> patrolPoints = BuildPatrolWaypoints();

            // 3. Build Interactables (Doors, Hiding Spots, FuseBox, ExitDoor, Pickups, Notes, Checkpoints)
            GameObject interactablesRoot = new GameObject("Interactables");
            List<Light> emergencyLights = BuildEmergencyCorridorLights(interactablesRoot.transform);
            BuildFacilityDoors(interactablesRoot.transform, doorMat);
            BuildHidingSpots(interactablesRoot.transform, lockerMat);
            ExitDoor exitDoor = BuildExitAirlock(interactablesRoot.transform, metalMat, indicatorMat);
            FuseBoxObjective fuseBox = BuildGeneratorAndFuseBox(interactablesRoot.transform, metalMat, indicatorMat, emergencyLights, exitDoor);
            BuildPickupsAndNotes(interactablesRoot.transform, fuseMat, batteryMat, medkitMat, noteMat,
                fuseItem, batteryItem, medkitItem, note01, note02, note03);
            BuildCheckpoints(interactablesRoot.transform);

            // 4. Build Player
            PlayerContext player = BuildPlayer(allItems, allNotes);

            // 5. Build Stalker AI + AI Director
            StalkerAI stalker = BuildStalker(player, patrolPoints, stalkerBodyMat, stalkerEyeMat);
            GameObject systemsRoot = new GameObject("GameSystems");
            AIDirector aiDirector = systemsRoot.AddComponent<AIDirector>();
            aiDirector.Configure(player, stalker);

            // 6. Build URP Post-Processing Volume & Atmosphere Controller
            Volume ppVolume = BuildPostProcessingVolume(systemsRoot.transform);
            HorrorAtmosphereController atmosphere = systemsRoot.AddComponent<HorrorAtmosphereController>();
            atmosphere.Configure(ppVolume, aiDirector, player);

            // 7. Audio Manager (auto-wired with all 39 .wav foley & music files!) & GameManager
            HorrorAudioManager audioMgr = systemsRoot.AddComponent<HorrorAudioManager>();
            HorrorPolishFactory.AutoAssignWavAudioLibrary(audioMgr);
            systemsRoot.AddComponent<GameManager>();

            // 8. Full UI Canvas (HUD, Note Reader, Menus, Settings) + EventSystem
            BuildCompleteUI();

            // Beta.2 Optimization (Occlusion + LOD + GPU Instancing + Profiler + Blind Playtest Telemetry)
            SceneOptimizationTool.OptimizeActiveScene(bakeOcclusion: false);

            // Save Scene, Bake Static Occlusion Culling, & register in Build Settings
            EditorSceneManager.SaveScene(scene, SceneFile);
            if (SceneOptimizationTool.BakeOcclusionForSavedScene()) EditorSceneManager.SaveScene(scene, SceneFile);
            AddSceneToBuildSettings(SceneFile);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[HorrorPrototypeBuilder] Playable Horror Prototype built successfully at " + SceneFile + ". Press Play to test!");
            EditorUtility.DisplayDialog(
                "Horror Prototype Ready!",
                "Scene 'HorrorPrototype.unity' has been built with:\n\n" +
                "• Multi-room looping greybox level + baked NavMesh\n" +
                "• FPS Player (Walk/Sprint/Crouch/Flashlight/Hiding/6-Slot Inventory)\n" +
                "• Sight & Sound Stalker AI + Alien: Isolation-style AI Director\n" +
                "• 3-Fuse Generator Objective + Powered Exit Airlock + 3 Story Notes\n" +
                "• Procedural Horror Audio + URP Vignette/Grain/Chromatic Aberration\n" +
                "• Full Main Menu, Pause, Settings, Save/Checkpoint & Gamepad support\n\n" +
                "Press PLAY in the Editor to test! (Press F3 in-game for AI Director debug info.)",
                "Awesome!");
        }

        private static void EnsureDirectories()
        {
            string[] dirs = { BasePath, DataPath, MaterialsPath, SettingsPath, ScenesPath };
            foreach (string d in dirs)
            {
                if (!Directory.Exists(d))
                {
                    Directory.CreateDirectory(d);
                }
            }
            AssetDatabase.Refresh();
        }

        private static void EnsureURPAsset()
        {
            if (GraphicsSettings.defaultRenderPipeline != null) return;

            string urpAssetPath = SettingsPath + "/HorrorURPAsset.asset";
            string rendererPath = SettingsPath + "/HorrorURPRenderer.asset";

            UniversalRenderPipelineAsset existing = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(urpAssetPath);
            if (existing == null)
            {
                UniversalRendererData rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(rendererData, rendererPath);
                existing = UniversalRenderPipelineAsset.Create(rendererData);
                AssetDatabase.CreateAsset(existing, urpAssetPath);
                AssetDatabase.SaveAssets();
            }

            GraphicsSettings.defaultRenderPipeline = existing;
            QualitySettings.renderPipeline = existing;
        }

        private static Font LoadSafeUIFont()
        {
            Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null) f = Font.CreateDynamicFontFromOSFont("Arial", 16);
            return f;
        }

        private static void ConfigureAtmosphereRenderSettings()
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.032f, 0.036f, 0.048f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.012f, 0.014f, 0.02f);
            RenderSettings.fogDensity = 0.055f;
        }

        private static ItemData CreateOrLoadItem(string assetName, string id, string displayName, string desc, ItemType type, float val, Color color, string shortCode)
        {
            string path = $"{DataPath}/{assetName}.asset";
            ItemData asset = AssetDatabase.LoadAssetAtPath<ItemData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<ItemData>();
                AssetDatabase.CreateAsset(asset, path);
            }
            asset.itemId = id;
            asset.displayName = displayName;
            asset.description = desc;
            asset.itemType = type;
            asset.effectValue = val;
            asset.badgeColor = color;
            asset.shortCode = shortCode;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static NoteData CreateOrLoadNote(string assetName, string id, string title, string author, string body)
        {
            string path = $"{DataPath}/{assetName}.asset";
            NoteData asset = AssetDatabase.LoadAssetAtPath<NoteData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<NoteData>();
                AssetDatabase.CreateAsset(asset, path);
            }
            asset.noteId = id;
            asset.title = title;
            asset.author = author;
            asset.bodyText = body;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static Material CreateOrLoadMaterial(string name, Color color, float metallic, float smoothness, Color? emission = null)
        {
            string path = $"{MaterialsPath}/{name}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.color = color;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (emission.HasValue && mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emission.Value);
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static GameObject CreateBox(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.isStatic = true;
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static void BuildWallWithDoorway(string name, Transform parent, Vector3 start, Vector3 end, float height, float thickness, float doorCenterT, float doorWidth, Material mat)
        {
            Vector3 diff = end - start;
            float totalLen = diff.magnitude;
            Vector3 dir = diff.normalized;
            float doorStartDist = Mathf.Clamp(totalLen * doorCenterT - doorWidth * 0.5f, 0.2f, totalLen - doorWidth - 0.2f);
            float doorEndDist = doorStartDist + doorWidth;
            float doorHeight = 2.45f;

            // Left segment
            if (doorStartDist > 0.1f)
            {
                Vector3 center = start + dir * (doorStartDist * 0.5f) + Vector3.up * (height * 0.5f);
                GameObject seg = CreateBox($"{name}_SegA", parent, center, new Vector3(doorStartDist, height, thickness), mat);
                seg.transform.rotation = Quaternion.LookRotation(Vector3.Cross(Vector3.up, dir));
            }

            // Right segment
            float rightLen = totalLen - doorEndDist;
            if (rightLen > 0.1f)
            {
                Vector3 center = start + dir * (doorEndDist + rightLen * 0.5f) + Vector3.up * (height * 0.5f);
                GameObject seg = CreateBox($"{name}_SegB", parent, center, new Vector3(rightLen, height, thickness), mat);
                seg.transform.rotation = Quaternion.LookRotation(Vector3.Cross(Vector3.up, dir));
            }

            // Header lintel above doorway
            float lintelH = height - doorHeight;
            if (lintelH > 0.1f)
            {
                Vector3 center = start + dir * ((doorStartDist + doorEndDist) * 0.5f) + Vector3.up * (doorHeight + lintelH * 0.5f);
                GameObject lintel = CreateBox($"{name}_Lintel", parent, center, new Vector3(doorWidth, lintelH, thickness), mat);
                lintel.transform.rotation = Quaternion.LookRotation(Vector3.Cross(Vector3.up, dir));
            }
        }

        private static void BuildGreyboxFacility(Transform parent, Material wallMat, Material floorMat, Material ceilingMat, Material metalMat)
        {
            const float H = 3.8f;
            const float T = 0.4f;

            // Floor & Ceiling (40x40 playable area)
            CreateBox("Floor", parent, new Vector3(0f, -0.25f, 0f), new Vector3(41f, 0.5f, 41f), floorMat);
            CreateBox("Ceiling", parent, new Vector3(0f, H + 0.25f, 0f), new Vector3(41f, 0.5f, 41f), ceilingMat);

            // Outer Perimeter Walls
            CreateBox("OuterWall_North", parent, new Vector3(0f, H * 0.5f, 20f), new Vector3(40.4f, H, T), wallMat);
            CreateBox("OuterWall_South", parent, new Vector3(0f, H * 0.5f, -20f), new Vector3(40.4f, H, T), wallMat);
            CreateBox("OuterWall_West", parent, new Vector3(-20f, H * 0.5f, 0f), new Vector3(T, H, 40.4f), wallMat);
            CreateBox("OuterWall_East", parent, new Vector3(20f, H * 0.5f, 0f), new Vector3(T, H, 40.4f), wallMat);

            // Central Atrium Hub (-6..6, -6..6) with 4 open doorways for looping escape routes
            BuildWallWithDoorway("Atrium_North", parent, new Vector3(-6, 0, 6), new Vector3(6, 0, 6), H, T, 0.5f, 2.6f, wallMat);
            BuildWallWithDoorway("Atrium_South", parent, new Vector3(-6, 0, -6), new Vector3(6, 0, -6), H, T, 0.5f, 2.6f, wallMat);
            BuildWallWithDoorway("Atrium_West", parent, new Vector3(-6, 0, -6), new Vector3(-6, 0, 6), H, T, 0.5f, 2.6f, wallMat);
            BuildWallWithDoorway("Atrium_East", parent, new Vector3(6, 0, -6), new Vector3(6, 0, 6), H, T, 0.5f, 2.6f, wallMat);

            // North-West Room: Medical Bay (-20..-10, 10..20) with 2 exits
            BuildWallWithDoorway("MedBay_South", parent, new Vector3(-20, 0, 10), new Vector3(-10, 0, 10), H, T, 0.55f, 2.2f, wallMat);
            BuildWallWithDoorway("MedBay_East", parent, new Vector3(-10, 0, 10), new Vector3(-10, 0, 20), H, T, 0.5f, 2.2f, wallMat);

            // South-West Room: Archive Office (-20..-10, -20..-10) with 2 exits
            BuildWallWithDoorway("Office_North", parent, new Vector3(-20, 0, -10), new Vector3(-10, 0, -10), H, T, 0.55f, 2.2f, wallMat);
            BuildWallWithDoorway("Office_East", parent, new Vector3(-10, 0, -20), new Vector3(-10, 0, -10), H, T, 0.5f, 2.2f, wallMat);

            // North-East Room: Security Storage (10..20, 10..20) with 2 exits
            BuildWallWithDoorway("Security_South", parent, new Vector3(10, 0, 10), new Vector3(20, 0, 10), H, T, 0.45f, 2.2f, wallMat);
            BuildWallWithDoorway("Security_West", parent, new Vector3(10, 0, 10), new Vector3(10, 0, 20), H, T, 0.5f, 2.2f, wallMat);

            // South-East Room: Generator Room (10..20, -20..-10) with 2 exits
            BuildWallWithDoorway("GenRoom_North", parent, new Vector3(10, 0, -10), new Vector3(20, 0, -10), H, T, 0.45f, 2.2f, wallMat);
            BuildWallWithDoorway("GenRoom_West", parent, new Vector3(10, 0, -20), new Vector3(10, 0, -10), H, T, 0.5f, 2.2f, wallMat);

            // Cover pillars & tables for breaking line of sight
            CreateBox("Atrium_Table", parent, new Vector3(0f, 0.45f, 2.6f), new Vector3(2.2f, 0.9f, 1.0f), metalMat);
            CreateBox("MedBay_Cart", parent, new Vector3(-16.5f, 0.45f, 16.5f), new Vector3(2.0f, 0.9f, 1.1f), metalMat);
            CreateBox("Office_Desk", parent, new Vector3(-16.2f, 0.45f, -16.0f), new Vector3(2.4f, 0.9f, 1.2f), metalMat);
            CreateBox("Security_Crate", parent, new Vector3(16.5f, 0.55f, 16.5f), new Vector3(1.8f, 1.1f, 1.8f), metalMat);
            CreateBox("Corridor_Pillar_N", parent, new Vector3(0f, H * 0.5f, 13.5f), new Vector3(1.2f, H, 1.2f), wallMat);
            CreateBox("Corridor_Pillar_S", parent, new Vector3(0f, H * 0.5f, -13.5f), new Vector3(1.2f, H, 1.2f), wallMat);

            // Subtle moody accent point lights in rooms (dim enough to keep flashlight essential)
            CreateRoomLight("Light_Atrium", parent, new Vector3(0f, 3.3f, 0f), new Color(0.85f, 0.72f, 0.52f), 1.4f, 9f);
            CreateRoomLight("Light_MedBay", parent, new Vector3(-15f, 3.3f, 15f), new Color(0.35f, 0.8f, 0.6f), 1.2f, 9f);
            CreateRoomLight("Light_Office", parent, new Vector3(-15f, 3.3f, -15f), new Color(0.75f, 0.65f, 0.45f), 1.1f, 9f);
            CreateRoomLight("Light_Security", parent, new Vector3(15f, 3.3f, 15f), new Color(0.45f, 0.55f, 0.85f), 1.1f, 9f);
            CreateRoomLight("Light_GenRoom", parent, new Vector3(15f, 3.3f, -15f), new Color(0.95f, 0.35f, 0.25f), 1.35f, 9.5f);
        }

        private static Light CreateRoomLight(string name, Transform parent, Vector3 pos, Color color, float intensity, float range)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            Light l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            l.shadows = LightShadows.Soft;
            return l;
        }

        private static List<Light> BuildEmergencyCorridorLights(Transform parent)
        {
            var list = new List<Light>();
            Vector3[] positions =
            {
                new Vector3(-8f, 3.3f, 0f),
                new Vector3(8f, 3.3f, 0f),
                new Vector3(0f, 3.3f, 9f),
                new Vector3(0f, 3.3f, -9f),
                new Vector3(0f, 3.3f, -17f)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                Light l = CreateRoomLight($"EmergencyLight_{i + 1}", parent, positions[i], new Color(0.25f, 0.95f, 0.45f), 2.4f, 11f);
                l.enabled = false;
                list.Add(l);
            }
            return list;
        }

        private static List<Transform> BuildPatrolWaypoints()
        {
            GameObject root = new GameObject("AI_PatrolWaypoints");
            Vector3[] coords =
            {
                new Vector3(0f, 0.1f, 16.5f),
                new Vector3(-8f, 0.1f, 15f),
                new Vector3(-15f, 0.1f, 14f),
                new Vector3(-15f, 0.1f, 4f),
                new Vector3(-15f, 0.1f, -5f),
                new Vector3(-15f, 0.1f, -14f),
                new Vector3(-8f, 0.1f, -15f),
                new Vector3(0f, 0.1f, -16.5f),
                new Vector3(8f, 0.1f, -15f),
                new Vector3(14f, 0.1f, -14f),
                new Vector3(15f, 0.1f, -4f),
                new Vector3(15f, 0.1f, 4f),
                new Vector3(14f, 0.1f, 14f),
                new Vector3(0f, 0.1f, -2.5f)
            };

            var list = new List<Transform>();
            for (int i = 0; i < coords.Length; i++)
            {
                GameObject wp = new GameObject($"WP_{i + 1:00}");
                wp.transform.SetParent(root.transform, false);
                wp.transform.position = coords[i];
                list.Add(wp.transform);
            }
            return list;
        }

        private static void BuildFacilityDoors(Transform parent, Material doorMat)
        {
            CreateHingedDoor("Door_MedBay_South", "door_med_s", parent, new Vector3(-15.55f, 0f, 10f), 0f, 2.1f, doorMat);
            CreateHingedDoor("Door_Office_North", "door_off_n", parent, new Vector3(-15.55f, 0f, -10f), 0f, 2.1f, doorMat);
            CreateHingedDoor("Door_Security_South", "door_sec_s", parent, new Vector3(13.45f, 0f, 10f), 0f, 2.1f, doorMat);
            CreateHingedDoor("Door_GenRoom_North", "door_gen_n", parent, new Vector3(13.45f, 0f, -10f), 0f, 2.1f, doorMat);
        }

        private static void CreateHingedDoor(string name, string saveId, Transform parent, Vector3 hingeWorldPos, float rotY, float width, Material mat)
        {
            GameObject pivot = new GameObject(name);
            pivot.transform.SetParent(parent, false);
            pivot.transform.position = hingeWorldPos;
            pivot.transform.rotation = Quaternion.Euler(0f, rotY, 0f);

            GameObject leaf = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leaf.name = "DoorLeaf";
            leaf.transform.SetParent(pivot.transform, false);
            leaf.transform.localPosition = new Vector3(width * 0.5f, 1.2f, 0f);
            leaf.transform.localScale = new Vector3(width, 2.4f, 0.12f);
            leaf.GetComponent<Renderer>().sharedMaterial = mat;

            InteractableDoor door = pivot.AddComponent<InteractableDoor>();
            door.Configure(saveId, pivot.transform, 92f);
        }

        private static void BuildHidingSpots(Transform parent, Material lockerMat)
        {
            CreateLocker("Locker_Atrium", parent, new Vector3(-4.9f, 0f, 4.9f), 135f, lockerMat);
            CreateLocker("Locker_MedBay", parent, new Vector3(-18.8f, 0f, 18.4f), 90f, lockerMat);
            CreateLocker("Locker_Office", parent, new Vector3(-18.8f, 0f, -18.4f), 90f, lockerMat);
            CreateLocker("Locker_Security", parent, new Vector3(18.8f, 0f, 18.4f), -90f, lockerMat);
            CreateLocker("Locker_GenRoom", parent, new Vector3(18.8f, 0f, -18.4f), -90f, lockerMat);
        }

        private static void CreateLocker(string name, Transform parent, Vector3 pos, float rotY, Material mat)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = pos;
            root.transform.rotation = Quaternion.Euler(0f, rotY, 0f);

            // Cabinet body (hollow feel via back + left + right + top)
            GameObject back = GameObject.CreatePrimitive(PrimitiveType.Cube);
            back.name = "Back";
            back.transform.SetParent(root.transform, false);
            back.transform.localPosition = new Vector3(0f, 1.15f, -0.45f);
            back.transform.localScale = new Vector3(1.1f, 2.3f, 0.1f);
            back.GetComponent<Renderer>().sharedMaterial = mat;

            GameObject left = GameObject.CreatePrimitive(PrimitiveType.Cube);
            left.name = "Left";
            left.transform.SetParent(root.transform, false);
            left.transform.localPosition = new Vector3(-0.5f, 1.15f, 0f);
            left.transform.localScale = new Vector3(0.1f, 2.3f, 1.0f);
            left.GetComponent<Renderer>().sharedMaterial = mat;

            GameObject right = GameObject.CreatePrimitive(PrimitiveType.Cube);
            right.name = "Right";
            right.transform.SetParent(root.transform, false);
            right.transform.localPosition = new Vector3(0.5f, 1.15f, 0f);
            right.transform.localScale = new Vector3(0.1f, 2.3f, 1.0f);
            right.GetComponent<Renderer>().sharedMaterial = mat;

            GameObject top = GameObject.CreatePrimitive(PrimitiveType.Cube);
            top.name = "Top";
            top.transform.SetParent(root.transform, false);
            top.transform.localPosition = new Vector3(0f, 2.25f, 0f);
            top.transform.localScale = new Vector3(1.1f, 0.1f, 1.0f);
            top.GetComponent<Renderer>().sharedMaterial = mat;

            // Front hinged locker door with peek slit gap at top
            GameObject doorPivot = new GameObject("LockerDoorPivot");
            doorPivot.transform.SetParent(root.transform, false);
            doorPivot.transform.localPosition = new Vector3(-0.48f, 0f, 0.48f);

            GameObject doorLower = GameObject.CreatePrimitive(PrimitiveType.Cube);
            doorLower.name = "LockerDoorMesh";
            doorLower.transform.SetParent(doorPivot.transform, false);
            doorLower.transform.localPosition = new Vector3(0.48f, 0.72f, 0f);
            doorLower.transform.localScale = new Vector3(0.96f, 1.44f, 0.08f);
            doorLower.GetComponent<Renderer>().sharedMaterial = mat;

            GameObject doorUpper = GameObject.CreatePrimitive(PrimitiveType.Cube);
            doorUpper.name = "LockerDoorUpper";
            doorUpper.transform.SetParent(doorPivot.transform, false);
            doorUpper.transform.localPosition = new Vector3(0.48f, 1.98f, 0f);
            doorUpper.transform.localScale = new Vector3(0.96f, 0.48f, 0.08f);
            doorUpper.GetComponent<Renderer>().sharedMaterial = mat;

            // Carve NavMesh so Stalker navigates cleanly around the locker
            NavMeshObstacle obs = root.AddComponent<NavMeshObstacle>();
            obs.shape = NavMeshObstacleShape.Box;
            obs.center = new Vector3(0f, 1.1f, 0f);
            obs.size = new Vector3(1.2f, 2.2f, 1.1f);
            obs.carving = true;

            // Interaction collider
            BoxCollider col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 1.1f, 0.15f);
            col.size = new Vector3(1.15f, 2.2f, 1.1f);
            col.isTrigger = true;

            GameObject hidePoint = new GameObject("HidePoint");
            hidePoint.transform.SetParent(root.transform, false);
            hidePoint.transform.localPosition = new Vector3(0f, 0.05f, 0.02f);

            GameObject peekPoint = new GameObject("PeekCameraPoint");
            peekPoint.transform.SetParent(root.transform, false);
            peekPoint.transform.localPosition = new Vector3(0f, 1.56f, 0.34f);

            GameObject exitPoint = new GameObject("ExitPoint");
            exitPoint.transform.SetParent(root.transform, false);
            exitPoint.transform.localPosition = new Vector3(0f, 0.08f, 1.35f);

            GameObject enemySearch = new GameObject("EnemySearchPoint");
            enemySearch.transform.SetParent(root.transform, false);
            enemySearch.transform.localPosition = new Vector3(0f, 0.05f, 1.65f);

            HidingSpot spot = root.AddComponent<HidingSpot>();
            spot.Configure("Metal Locker", hidePoint.transform, peekPoint.transform, exitPoint.transform, enemySearch.transform, doorPivot.transform);
        }

        private static ExitDoor BuildExitAirlock(Transform parent, Material metalMat, Material indicatorMat)
        {
            GameObject root = new GameObject("ExitAirlock");
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(0f, 0f, -19.55f);

            GameObject doorMesh = GameObject.CreatePrimitive(PrimitiveType.Cube);
            doorMesh.name = "AirlockGate";
            doorMesh.transform.SetParent(root.transform, false);
            doorMesh.transform.localPosition = new Vector3(0f, 1.45f, 0f);
            doorMesh.transform.localScale = new Vector3(3.2f, 2.9f, 0.35f);
            doorMesh.GetComponent<Renderer>().sharedMaterial = metalMat;

            GameObject beacon = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            beacon.name = "StatusBeacon";
            beacon.transform.SetParent(root.transform, false);
            beacon.transform.localPosition = new Vector3(0f, 3.1f, 0.28f);
            beacon.transform.localScale = Vector3.one * 0.32f;
            beacon.GetComponent<Renderer>().sharedMaterial = new Material(indicatorMat);

            Light beaconLight = CreateRoomLight("ExitBeaconLight", root.transform, new Vector3(0f, 3.1f, -19.0f), new Color(0.95f, 0.12f, 0.12f), 2.5f, 8.5f);

            ExitDoor exitDoor = root.AddComponent<ExitDoor>();
            exitDoor.Configure(beacon.GetComponent<Renderer>(), beaconLight);
            return exitDoor;
        }

        private static FuseBoxObjective BuildGeneratorAndFuseBox(
            Transform parent,
            Material metalMat,
            Material indicatorMat,
            List<Light> emergencyLights,
            ExitDoor exitDoor)
        {
            GameObject root = new GameObject("Generator_FuseBox");
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(16.2f, 0f, -16.2f);

            // Generator 3D model (SM_Generator.obj)
            HorrorPolishFactory.InstantiateModel("SM_Generator.obj", "GeneratorChassis", root.transform, Vector3.zero, Quaternion.identity, Vector3.one, metalMat, stripColliders: false);
            BoxCollider genCol = root.AddComponent<BoxCollider>();
            genCol.center = new Vector3(0f, 0.9f, 0f);
            genCol.size = new Vector3(2.2f, 1.8f, 1.5f);

            NavMeshObstacle obs = root.AddComponent<NavMeshObstacle>();
            obs.shape = NavMeshObstacleShape.Box;
            obs.center = new Vector3(0f, 0.9f, 0f);
            obs.size = new Vector3(2.4f, 1.9f, 1.7f);
            obs.carving = true;

            // 3 Fuse Indicator Lamps
            var indicators = new List<Renderer>();
            for (int i = 0; i < 3; i++)
            {
                GameObject lamp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                lamp.name = $"FuseLamp_{i + 1}";
                lamp.transform.SetParent(root.transform, false);
                lamp.transform.localPosition = new Vector3(-0.5f + i * 0.5f, 1.45f, 0.8f);
                lamp.transform.localScale = Vector3.one * 0.22f;
                Renderer r = lamp.GetComponent<Renderer>();
                r.sharedMaterial = new Material(indicatorMat);
                indicators.Add(r);
            }

            AudioSource loopSrc = root.AddComponent<AudioSource>();
            loopSrc.spatialBlend = 1f;
            loopSrc.minDistance = 4f;
            loopSrc.maxDistance = 32f;
            loopSrc.volume = 0.55f;
            loopSrc.playOnAwake = false;

            FuseBoxObjective obj = root.AddComponent<FuseBoxObjective>();
            obj.Configure(3, indicators, emergencyLights, exitDoor, loopSrc);
            return obj;
        }

        private static void BuildPickupsAndNotes(
            Transform parent,
            Material fuseMat,
            Material batteryMat,
            Material medkitMat,
            Material noteMat,
            ItemData fuseItem,
            ItemData batteryItem,
            ItemData medkitItem,
            NoteData note01,
            NoteData note02,
            NoteData note03)
        {
            // 3 Fuses scattered across the 3 wings
            CreatePickup("Pickup_Fuse_MedBay", "pickup_fuse_1", parent, new Vector3(-16.5f, 1.14f, 16.5f), new Vector3(0.22f, 0.24f, 0.22f), PrimitiveType.Cylinder, fuseMat, fuseItem);
            CreatePickup("Pickup_Fuse_Office", "pickup_fuse_2", parent, new Vector3(-16.2f, 1.14f, -16.0f), new Vector3(0.22f, 0.24f, 0.22f), PrimitiveType.Cylinder, fuseMat, fuseItem);
            CreatePickup("Pickup_Fuse_Security", "pickup_fuse_3", parent, new Vector3(16.5f, 1.34f, 16.5f), new Vector3(0.22f, 0.24f, 0.22f), PrimitiveType.Cylinder, fuseMat, fuseItem);

            // 3 Batteries
            CreatePickup("Pickup_Battery_Atrium", "pickup_bat_1", parent, new Vector3(0.65f, 1.06f, 2.6f), new Vector3(0.18f, 0.16f, 0.18f), PrimitiveType.Cylinder, batteryMat, batteryItem);
            CreatePickup("Pickup_Battery_Office", "pickup_bat_2", parent, new Vector3(-15.4f, 1.06f, -15.8f), new Vector3(0.18f, 0.16f, 0.18f), PrimitiveType.Cylinder, batteryMat, batteryItem);
            CreatePickup("Pickup_Battery_Security", "pickup_bat_3", parent, new Vector3(15.6f, 0.16f, 12.2f), new Vector3(0.18f, 0.16f, 0.18f), PrimitiveType.Cylinder, batteryMat, batteryItem);

            // 2 Medkits
            CreatePickup("Pickup_Medkit_MedBay", "pickup_med_1", parent, new Vector3(-15.7f, 1.02f, 16.4f), new Vector3(0.45f, 0.24f, 0.35f), PrimitiveType.Cube, medkitMat, medkitItem);
            CreatePickup("Pickup_Medkit_Security", "pickup_med_2", parent, new Vector3(17.5f, 0.2f, 14.5f), new Vector3(0.45f, 0.24f, 0.35f), PrimitiveType.Cube, medkitMat, medkitItem);

            // 3 Story Notes (Placeholder ready for user's narrative)
            CreateWorldNote("Note_Atrium", parent, new Vector3(-0.45f, 0.93f, 2.6f), noteMat, note01);
            CreateWorldNote("Note_Generator", parent, new Vector3(13.5f, 0.08f, -15.2f), noteMat, note02);
            CreateWorldNote("Note_Office", parent, new Vector3(-17.0f, 0.93f, -16.1f), noteMat, note03);
        }

        private static void CreatePickup(string name, string saveId, Transform parent, Vector3 pos, Vector3 scale, PrimitiveType primitive, Material mat, ItemData itemData)
        {
            GameObject go = GameObject.CreatePrimitive(primitive);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;

            // Generous trigger collider for comfortable raycast pickup
            SphereCollider trigger = go.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 1.4f;

            WorldPickup pickup = go.AddComponent<WorldPickup>();
            pickup.Configure(saveId, itemData);
        }

        private static void CreateWorldNote(string name, Transform parent, Vector3 pos, Material noteMat, NoteData noteData)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(0.42f, 0.03f, 0.56f);
            go.transform.rotation = Quaternion.Euler(0f, Random.Range(-20f, 20f), 0f);
            go.GetComponent<Renderer>().sharedMaterial = noteMat;

            BoxCollider col = go.GetComponent<BoxCollider>();
            col.size = new Vector3(1.5f, 8f, 1.5f);
            col.isTrigger = true;

            ReadableNote note = go.AddComponent<ReadableNote>();
            note.Configure(noteData);
        }

        private static void BuildCheckpoints(Transform parent)
        {
            CreateCheckpoint("Checkpoint_MedWing", "cp_med_wing", "Medical Wing", parent, new Vector3(-12f, 1.5f, 12f), new Vector3(4f, 3f, 4f));
            CreateCheckpoint("Checkpoint_SecurityWing", "cp_sec_wing", "Security Wing", parent, new Vector3(12f, 1.5f, 12f), new Vector3(4f, 3f, 4f));
            CreateCheckpoint("Checkpoint_OfficeWing", "cp_office_wing", "Archive Wing", parent, new Vector3(-12f, 1.5f, -12f), new Vector3(4f, 3f, 4f));
        }

        private static void CreateCheckpoint(string name, string id, string label, Transform parent, Vector3 pos, Vector3 size)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            BoxCollider col = go.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = size;
            CheckpointTrigger cp = go.AddComponent<CheckpointTrigger>();
            cp.Configure(id, label);
        }

        private static PlayerContext BuildPlayer(List<ItemData> allItems, List<NoteData> allNotes)
        {
            GameObject playerGo = new GameObject("Player");
            playerGo.tag = "Player";
            playerGo.transform.position = new Vector3(0f, 0.05f, 0f);

            CharacterController cc = playerGo.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.36f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.stepOffset = 0.35f;

            // Camera + AudioListener + URP Post-Processing
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(playerGo.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 1.55f, 0f);
            Camera cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.08f;
            cam.farClipPlane = 80f;
            cam.fieldOfView = 68f;
            cam.backgroundColor = new Color(0.01f, 0.012f, 0.018f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGo.AddComponent<AudioListener>();

            UniversalAdditionalCameraData urpCam = camGo.AddComponent<UniversalAdditionalCameraData>();
            urpCam.renderPostProcessing = true;
            HorrorPolishFactory.AttachPlayerAudioAndViewmodel(cam);

            // Flashlight mounted on Camera
            GameObject lightGo = new GameObject("Flashlight");
            lightGo.transform.SetParent(camGo.transform, false);
            lightGo.transform.localPosition = new Vector3(0.18f, -0.14f, 0.25f);
            Light spot = lightGo.AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.range = 22f;
            spot.spotAngle = 54f;
            spot.innerSpotAngle = 24f;
            spot.intensity = 4.2f;
            spot.color = new Color(1f, 0.95f, 0.85f);
            spot.shadows = LightShadows.Soft;
            FlashlightController flashlight = lightGo.AddComponent<FlashlightController>();
            flashlight.Configure(spot);

            // Core player components
            PlayerInputHandler input = playerGo.AddComponent<PlayerInputHandler>();
            FirstPersonController fps = playerGo.AddComponent<FirstPersonController>();
            fps.Configure(camGo.transform);
            PlayerVitals vitals = playerGo.AddComponent<PlayerVitals>();
            InventorySystem inventory = playerGo.AddComponent<InventorySystem>();
            inventory.SetRegistries(allItems, allNotes);
            PlayerHidingController hiding = playerGo.AddComponent<PlayerHidingController>();
            PlayerInteractor interactor = playerGo.AddComponent<PlayerInteractor>();
            PlayerContext ctx = playerGo.AddComponent<PlayerContext>();
            ctx.ConfigureReferences(cam, input, fps, vitals, flashlight, inventory, hiding, interactor);

            return ctx;
        }

        private static StalkerAI BuildStalker(PlayerContext player, List<Transform> patrolPoints, Material bodyMat, Material eyeMat)
        {
            GameObject stalkerGo = new GameObject("StalkerEnemy");
            stalkerGo.transform.position = new Vector3(14f, 0f, 15f);

            NavMeshAgent agent = stalkerGo.AddComponent<NavMeshAgent>();
            agent.radius = 0.42f;
            agent.height = 2.25f;
            agent.speed = 2.4f;
            agent.angularSpeed = 320f;
            agent.acceleration = 14f;
            agent.stoppingDistance = 0.55f;

            // Sculpted 3D Stalker/Ampas body + reaching open arms (.obj) + ProceduralCharacterAnimator
            GameObject bodyRoot = HorrorPolishFactory.InstantiateModel("SM_Ampas_Body.obj", "BodyModel", stalkerGo.transform, Vector3.zero, Quaternion.identity, Vector3.one, bodyMat);
            GameObject leftArm = HorrorPolishFactory.InstantiateModel("SM_Ampas_Arm.obj", "Arm_L", bodyRoot.transform, new Vector3(-0.48f, 1.65f, 0.08f), Quaternion.Euler(14f, 8f, 0f), Vector3.one, bodyMat);
            GameObject rightArm = HorrorPolishFactory.InstantiateModel("SM_Ampas_Arm.obj", "Arm_R", bodyRoot.transform, new Vector3(0.48f, 1.65f, 0.08f), Quaternion.Euler(14f, -8f, 0f), Vector3.one, bodyMat);

            // Glowing red eyes
            GameObject leftEye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leftEye.name = "Eye_L";
            leftEye.transform.SetParent(bodyRoot.transform, false);
            leftEye.transform.localPosition = new Vector3(-0.10f, 2.15f, 0.48f);
            leftEye.transform.localScale = Vector3.one * 0.07f;
            Object.DestroyImmediate(leftEye.GetComponent<Collider>());
            leftEye.GetComponent<Renderer>().sharedMaterial = eyeMat;

            GameObject rightEye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rightEye.name = "Eye_R";
            rightEye.transform.SetParent(bodyRoot.transform, false);
            rightEye.transform.localPosition = new Vector3(0.14f, 2.15f, 0.48f);
            rightEye.transform.localScale = Vector3.one * 0.07f;
            Object.DestroyImmediate(rightEye.GetComponent<Collider>());
            rightEye.GetComponent<Renderer>().sharedMaterial = eyeMat;

            Light eyeGlow = CreateRoomLight("StalkerEyeGlow", bodyRoot.transform, Vector3.zero, new Color(1f, 0.08f, 0.05f), 0.85f, 3.2f);
            eyeGlow.transform.localPosition = new Vector3(0f, 2.12f, 0.55f);
            eyeGlow.shadows = LightShadows.None;

            GameObject eyePoint = new GameObject("EyePoint");
            eyePoint.transform.SetParent(stalkerGo.transform, false);
            eyePoint.transform.localPosition = new Vector3(0f, 2.12f, 0.45f);

            StalkerAI ai = stalkerGo.AddComponent<StalkerAI>();
            ai.Configure(player, eyePoint.transform, patrolPoints);
            stalkerGo.AddComponent<StalkerFootstepAudio>().Configure(FootstepSurface.Concrete, 1.6f, 0.68f, 0.82f);
            stalkerGo.AddComponent<StalkerAnimatorBridge>().SetPlaceholderRoot(bodyRoot);
            stalkerGo.AddComponent<ProceduralCharacterAnimator>().Configure(CharacterMotionStyle.AmpasShamble, bodyRoot.transform, leftArm.transform, rightArm.transform);
            return ai;
        }

        private static Volume BuildPostProcessingVolume(Transform parent)
        {
            string profilePath = SettingsPath + "/HorrorVolumeProfile.asset";
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, profilePath);
            }

            if (!profile.TryGet(out Vignette vignette))
                vignette = profile.Add<Vignette>(true);
            vignette.active = true;
            vignette.intensity.Override(0.35f);
            vignette.smoothness.Override(0.45f);
            vignette.color.Override(new Color(0.03f, 0.03f, 0.05f));

            if (!profile.TryGet(out FilmGrain grain))
                grain = profile.Add<FilmGrain>(true);
            grain.active = true;
            grain.type.Override(FilmGrainLookup.Medium3);
            grain.intensity.Override(0.28f);

            if (!profile.TryGet(out ChromaticAberration chrom))
                chrom = profile.Add<ChromaticAberration>(true);
            chrom.active = true;
            chrom.intensity.Override(0.05f);

            if (!profile.TryGet(out ColorAdjustments colorAdj))
                colorAdj = profile.Add<ColorAdjustments>(true);
            colorAdj.active = true;
            colorAdj.postExposure.Override(-0.15f);
            colorAdj.contrast.Override(12f);
            colorAdj.saturation.Override(-18f);

            EditorUtility.SetDirty(profile);

            GameObject volGo = new GameObject("GlobalPostProcessVolume");
            volGo.transform.SetParent(parent, false);
            Volume volume = volGo.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = profile;
            return volume;
        }

        private static void BuildCompleteUI()
        {
            // EventSystem with proper Input System UI module
            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            esGo.AddComponent<InputSystemUIInputModule>();
#else
            esGo.AddComponent<StandaloneInputModule>();
#endif

            // Root Canvas
            GameObject canvasGo = new GameObject("HorrorUICanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            // 1. HUD
            BuildHUD(canvasGo.transform);

            // 2. Note Reader UI
            BuildNoteReader(canvasGo.transform);

            // 3. Menus (Main, Pause, Settings, Game Over, Victory)
            BuildMenus(canvasGo.transform);
        }

        private static void BuildHUD(Transform canvas)
        {
            GameObject hudRoot = CreatePanel("HUD_Root", canvas, Vector2.zero, Vector2.one, new Color(0, 0, 0, 0));

            // Fullscreen injury blood tint overlay
            Image injuryImg = CreatePanel("InjuryOverlay", hudRoot.transform, Vector2.zero, Vector2.one, new Color(0.55f, 0f, 0f, 0f)).GetComponent<Image>();
            injuryImg.raycastTarget = false;

            // Crosshair dot
            GameObject crossGo = CreatePanel("Crosshair", hudRoot.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Color(1f, 1f, 1f, 0.6f));
            RectTransform crossRt = crossGo.GetComponent<RectTransform>();
            crossRt.sizeDelta = new Vector2(8f, 8f);
            Image crosshairImg = crossGo.GetComponent<Image>();
            crosshairImg.raycastTarget = false;

            // Interact Prompt
            Text promptTxt = CreateText("InteractPrompt", hudRoot.transform, "", 24, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.43f), new Vector2(0.5f, 0.43f), new Vector2(680f, 44f), new Color(1f, 0.94f, 0.72f));

            // Objective Banner (Top Left)
            Text objectiveTxt = CreateText("ObjectiveText", hudRoot.transform, "OBJECTIVE: Find 3 Fuses", 21, TextAnchor.UpperLeft,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(820f, 42f), new Color(0.92f, 0.92f, 0.94f));
            objectiveTxt.rectTransform.pivot = new Vector2(0f, 1f);
            objectiveTxt.rectTransform.anchoredPosition = new Vector2(32f, -26f);

            // Health Pips (Top Left below objective)
            Image[] healthPips = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                GameObject pip = CreatePanel($"HealthPip_{i + 1}", hudRoot.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Color(0.85f, 0.88f, 0.9f, 0.9f));
                RectTransform rt = pip.GetComponent<RectTransform>();
                rt.pivot = new Vector2(0f, 1f);
                rt.sizeDelta = new Vector2(46f, 12f);
                rt.anchoredPosition = new Vector2(32f + i * 54f, -72f);
                healthPips[i] = pip.GetComponent<Image>();
            }

            // Flashlight Battery Bar (Top Right)
            Text batTxt = CreateText("BatteryText", hudRoot.transform, "LIGHT ON  100%", 19, TextAnchor.MiddleRight,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(260f, 30f), new Color(0.95f, 0.9f, 0.65f));
            batTxt.rectTransform.pivot = new Vector2(1f, 1f);
            batTxt.rectTransform.anchoredPosition = new Vector2(-32f, -24f);

            GameObject batBg = CreatePanel("BatteryBg", hudRoot.transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Color(0.1f, 0.1f, 0.12f, 0.85f));
            batBg.GetComponent<RectTransform>().pivot = new Vector2(1f, 1f);
            batBg.GetComponent<RectTransform>().sizeDelta = new Vector2(220f, 14f);
            batBg.GetComponent<RectTransform>().anchoredPosition = new Vector2(-32f, -58f);

            Image batFill = CreateFillBar("BatteryFill", batBg.transform, new Color(1f, 0.9f, 0.45f));

            // Stamina Bar (Bottom Center above Hotbar)
            GameObject stamBg = CreatePanel("StaminaBg", hudRoot.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Color(0.08f, 0.09f, 0.11f, 0.8f));
            stamBg.GetComponent<RectTransform>().sizeDelta = new Vector2(340f, 10f);
            stamBg.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 142f);
            CanvasGroup stamGroup = stamBg.AddComponent<CanvasGroup>();
            Image stamFill = CreateFillBar("StaminaFill", stamBg.transform, new Color(0.85f, 0.9f, 0.96f));

            // 6-Slot Hotbar (Bottom Center)
            Image[] slotBgs = new Image[InventorySystem.MaxSlots];
            Text[] slotTxts = new Text[InventorySystem.MaxSlots];
            float slotW = 78f;
            float spacing = 10f;
            float totalW = InventorySystem.MaxSlots * slotW + (InventorySystem.MaxSlots - 1) * spacing;
            float startX = -totalW * 0.5f + slotW * 0.5f;

            for (int i = 0; i < InventorySystem.MaxSlots; i++)
            {
                GameObject slot = CreatePanel($"HotbarSlot_{i + 1}", hudRoot.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Color(0.08f, 0.09f, 0.11f, 0.8f));
                RectTransform rt = slot.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(slotW, 64f);
                rt.anchoredPosition = new Vector2(startX + i * (slotW + spacing), 78f);
                slotBgs[i] = slot.GetComponent<Image>();

                Text lbl = CreateText($"SlotLbl_{i + 1}", slot.transform, $"{i + 1}\n-", 16, TextAnchor.MiddleCenter,
                    Vector2.zero, Vector2.one, Vector2.zero, Color.white);
                slotTxts[i] = lbl;
            }

            Text selectedItemTxt = CreateText("SelectedItemName", hudRoot.transform, "Empty Slot", 17, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(560f, 28f), new Color(0.85f, 0.87f, 0.9f));
            selectedItemTxt.rectTransform.anchoredPosition = new Vector2(0f, 122f);

            // Controls hint bar (Very Bottom)
            Text hintsTxt = CreateText("ControlsHint", hudRoot.transform, "", 15, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(1100f, 26f), new Color(0.68f, 0.7f, 0.75f, 0.8f));
            hintsTxt.rectTransform.anchoredPosition = new Vector2(0f, 22f);

            // Toast Notification (Upper Center)
            GameObject toastGo = CreatePanel("ToastBanner", hudRoot.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Color(0.04f, 0.04f, 0.06f, 0.82f));
            toastGo.GetComponent<RectTransform>().sizeDelta = new Vector2(680f, 44f);
            toastGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -92f);
            CanvasGroup toastGrp = toastGo.AddComponent<CanvasGroup>();
            Text toastTxt = CreateText("ToastText", toastGo.transform, "", 20, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, new Color(1f, 0.9f, 0.65f));

            // F3 Debug Telemetry
            Text debugTxt = CreateText("AIDebugTelemetry", hudRoot.transform, "", 16, TextAnchor.UpperRight,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(460f, 95f), new Color(0.45f, 1f, 0.6f));
            debugTxt.rectTransform.pivot = new Vector2(1f, 1f);
            debugTxt.rectTransform.anchoredPosition = new Vector2(-32f, -95f);

            HUDController hud = canvas.gameObject.AddComponent<HUDController>();
            hud.Configure(hudRoot, crosshairImg, promptTxt, objectiveTxt, hintsTxt, stamFill, stamGroup,
                batFill, batTxt, healthPips, injuryImg, slotBgs, slotTxts, selectedItemTxt, toastTxt, toastGrp, debugTxt);
        }

        private static void BuildNoteReader(Transform canvas)
        {
            GameObject panel = CreatePanel("NoteReaderPanel", canvas, Vector2.zero, Vector2.one, new Color(0f, 0f, 0f, 0.78f));
            GameObject card = CreatePanel("NoteCard", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Color(0.11f, 0.1f, 0.09f, 0.97f));
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(760f, 640f);

            Text title = CreateText("NoteTitle", card.transform, "Note Title", 30, TextAnchor.UpperLeft,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(-72f, 46f), new Color(0.96f, 0.9f, 0.76f));
            title.rectTransform.anchoredPosition = new Vector2(0f, -48f);

            Text author = CreateText("NoteAuthor", card.transform, "— Author", 18, TextAnchor.UpperLeft,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(-72f, 30f), new Color(0.72f, 0.68f, 0.58f));
            author.rectTransform.anchoredPosition = new Vector2(0f, -92f);

            Text body = CreateText("NoteBody", card.transform, "", 20, TextAnchor.UpperLeft,
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(-72f, -210f), new Color(0.88f, 0.86f, 0.8f));
            body.rectTransform.anchoredPosition = new Vector2(0f, -15f);

            Text hint = CreateText("CloseHint", card.transform, "Press [E] or [Esc] to close", 17, TextAnchor.MiddleLeft,
                new Vector2(0f, 0f), new Vector2(0.65f, 0f), new Vector2(-40f, 40f), new Color(0.7f, 0.7f, 0.72f));
            hint.rectTransform.anchoredPosition = new Vector2(20f, 38f);

            Button closeBtn = CreateButton("CloseNoteBtn", card.transform, "CLOSE", new Vector2(1f, 0f), new Vector2(-110f, 40f), new Vector2(150f, 44f));

            NoteReaderUI reader = canvas.gameObject.AddComponent<NoteReaderUI>();
            reader.Configure(panel, title, author, body, hint, closeBtn);
        }

        private static void BuildMenus(Transform canvas)
        {
            // Main Menu
            GameObject mainPanel = CreatePanel("MainMenuPanel", canvas, Vector2.zero, Vector2.one, new Color(0.03f, 0.03f, 0.04f, 0.92f));
            CreateText("GameTitle", mainPanel.transform, "PROJECT: BLACKOUT", 58, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.74f), new Vector2(0.5f, 0.74f), new Vector2(900f, 80f), new Color(0.92f, 0.18f, 0.16f));
            CreateText("Subtitle", mainPanel.transform, "3D Stealth Horror Gameplay Framework (Story-Ready)", 20, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.66f), new Vector2(0.5f, 0.66f), new Vector2(820f, 36f), new Color(0.72f, 0.74f, 0.78f));

            Button contBtn = CreateButton("ContinueBtn", mainPanel.transform, "CONTINUE CHECKPOINT", new Vector2(0.5f, 0.52f), Vector2.zero, new Vector2(320f, 52f));
            Button newBtn = CreateButton("NewGameBtn", mainPanel.transform, "NEW GAME", new Vector2(0.5f, 0.44f), Vector2.zero, new Vector2(320f, 52f));
            Button mainSetBtn = CreateButton("SettingsBtn", mainPanel.transform, "SETTINGS", new Vector2(0.5f, 0.36f), Vector2.zero, new Vector2(320f, 52f));
            Button quitBtn = CreateButton("QuitBtn", mainPanel.transform, "QUIT", new Vector2(0.5f, 0.28f), Vector2.zero, new Vector2(320f, 52f));
            Text mainVerTxt = CreateText("MainVersionText", mainPanel.transform, $"{GameVersion.DisplayVersion}  ({GameVersion.StageLabel})", 16, TextAnchor.LowerRight,
                new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(560f, 34f), new Color(0.58f, 0.6f, 0.65f, 0.85f));
            mainVerTxt.rectTransform.pivot = new Vector2(1f, 0f);
            mainVerTxt.rectTransform.anchoredPosition = new Vector2(-28f, 20f);

            // Pause Menu
            GameObject pausePanel = CreatePanel("PausePanel", canvas, Vector2.zero, Vector2.one, new Color(0.02f, 0.02f, 0.03f, 0.82f));
            CreateText("PauseTitle", pausePanel.transform, "PAUSED", 46, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.70f), new Vector2(0.5f, 0.70f), new Vector2(500f, 68f), Color.white);
            Button resumeBtn = CreateButton("ResumeBtn", pausePanel.transform, "RESUME", new Vector2(0.5f, 0.54f), Vector2.zero, new Vector2(300f, 50f));
            Button pauseSetBtn = CreateButton("PauseSettingsBtn", pausePanel.transform, "SETTINGS", new Vector2(0.5f, 0.46f), Vector2.zero, new Vector2(300f, 50f));
            Button pauseRestartBtn = CreateButton("PauseRestartBtn", pausePanel.transform, "RESTART RUN", new Vector2(0.5f, 0.38f), Vector2.zero, new Vector2(300f, 50f));
            Button pauseMainBtn = CreateButton("PauseMainBtn", pausePanel.transform, "MAIN MENU", new Vector2(0.5f, 0.30f), Vector2.zero, new Vector2(300f, 50f));
            Text pauseVerTxt = CreateText("PauseVersionText", pausePanel.transform, GameVersion.DisplayVersion, 16, TextAnchor.LowerRight,
                new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(320f, 32f), new Color(0.58f, 0.6f, 0.65f, 0.85f));
            pauseVerTxt.rectTransform.pivot = new Vector2(1f, 0f);
            pauseVerTxt.rectTransform.anchoredPosition = new Vector2(-28f, 20f);

            TrilogyHubBuilder.AttachKeypadUI(canvas);
            GameObject settingsPanel = TrilogyHubBuilder.BuildFullSettingsPanel(canvas, out Button setBackBtn, out Slider masterSl, out Slider sfxSl, out Slider musicSl, out Slider mouseSl, out Slider gamepadSl, out Toggle invertToggle);

            // Game Over Panel
            GameObject goPanel = CreatePanel("GameOverPanel", canvas, Vector2.zero, Vector2.one, new Color(0.14f, 0.01f, 0.01f, 0.9f));
            CreateText("GameOverTitle", goPanel.transform, "YOU WERE CAUGHT", 56, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.66f), new Vector2(0.5f, 0.66f), new Vector2(820f, 80f), new Color(0.95f, 0.2f, 0.2f));
            Button retryBtn = CreateButton("RetryCheckpointBtn", goPanel.transform, "RETRY LAST CHECKPOINT", new Vector2(0.5f, 0.46f), Vector2.zero, new Vector2(340f, 54f));
            Button goMainBtn = CreateButton("GameOverMainBtn", goPanel.transform, "MAIN MENU", new Vector2(0.5f, 0.36f), Vector2.zero, new Vector2(340f, 54f));

            // Victory Panel
            GameObject vicPanel = CreatePanel("VictoryPanel", canvas, Vector2.zero, Vector2.one, new Color(0.02f, 0.07f, 0.05f, 0.92f));
            CreateText("VictoryTitle", vicPanel.transform, "YOU ESCAPED", 58, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.66f), new Vector2(0.5f, 0.66f), new Vector2(820f, 80f), new Color(0.35f, 0.95f, 0.55f));
            CreateText("VictorySub", vicPanel.transform, "Generator powered and Exit Airlock breached. Core gameplay loop complete!", 22, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.58f), new Vector2(0.5f, 0.58f), new Vector2(920f, 44f), new Color(0.84f, 0.9f, 0.86f));
            Button vicAgainBtn = CreateButton("VictoryPlayAgainBtn", vicPanel.transform, "PLAY AGAIN", new Vector2(0.5f, 0.44f), Vector2.zero, new Vector2(300f, 54f));
            Button vicMainBtn = CreateButton("VictoryMainBtn", vicPanel.transform, "MAIN MENU", new Vector2(0.5f, 0.34f), Vector2.zero, new Vector2(300f, 54f));

            MenuManager menuMgr = canvas.gameObject.AddComponent<MenuManager>();
            menuMgr.ConfigurePanels(mainPanel, pausePanel, settingsPanel, goPanel, vicPanel);
            menuMgr.ConfigureMainButtons(contBtn, newBtn, mainSetBtn, quitBtn);
            menuMgr.ConfigurePauseButtons(resumeBtn, pauseSetBtn, pauseRestartBtn, pauseMainBtn);
            menuMgr.ConfigureEndButtons(retryBtn, goMainBtn, vicAgainBtn, vicMainBtn);
            menuMgr.ConfigureSettings(masterSl, sfxSl, musicSl, mouseSl, gamepadSl, invertToggle, setBackBtn);
            menuMgr.ConfigureVersionLabels(mainVerTxt, pauseVerTxt);
        }

        private static GameObject CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            Image img = go.AddComponent<Image>();
            img.color = color;
            return go;
        }

        private static Image CreateFillBar(string name, Transform parent, Color fillColor)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            Image img = go.AddComponent<Image>();
            img.color = fillColor;
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillAmount = 1f;
            return img;
        }

        private static Text CreateText(string name, Transform parent, string text, int fontSize, TextAnchor align,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 sizeDelta, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.sizeDelta = sizeDelta;
            rt.anchoredPosition = Vector2.zero;
            Text t = go.AddComponent<Text>();
            t.font = _uiFont;
            t.fontSize = fontSize;
            t.alignment = align;
            t.text = text;
            t.color = color;
            t.raycastTarget = false;
            return t;
        }

        private static Button CreateButton(string name, Transform parent, string label, Vector2 anchor, Vector2 offset, Vector2 size)
        {
            GameObject go = CreatePanel(name, parent, anchor, anchor, new Color(0.15f, 0.16f, 0.19f, 0.95f));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = size;
            rt.anchoredPosition = offset;

            Button btn = go.AddComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.normalColor = new Color(0.15f, 0.16f, 0.19f, 0.95f);
            cb.highlightedColor = new Color(0.32f, 0.14f, 0.14f, 1f);
            cb.selectedColor = new Color(0.36f, 0.16f, 0.16f, 1f);
            cb.pressedColor = new Color(0.45f, 0.18f, 0.18f, 1f);
            cb.disabledColor = new Color(0.1f, 0.1f, 0.11f, 0.45f);
            btn.colors = cb;

            CreateText("Label", go.transform, label, 20, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Color.white);
            return btn;
        }

        private static Slider CreateLabeledSlider(string name, Transform parent, string label, float min, float max, float val, float yOffset)
        {
            GameObject row = new GameObject(name + "_Row");
            row.transform.SetParent(parent, false);
            RectTransform rowRt = row.AddComponent<RectTransform>();
            rowRt.anchorMin = new Vector2(0.5f, 0.5f);
            rowRt.anchorMax = new Vector2(0.5f, 0.5f);
            rowRt.sizeDelta = new Vector2(580f, 44f);
            rowRt.anchoredPosition = new Vector2(0f, yOffset);

            Text lbl = CreateText("Label", row.transform, label, 20, TextAnchor.MiddleLeft,
                new Vector2(0f, 0f), new Vector2(0.45f, 1f), Vector2.zero, Color.white);

            GameObject slGo = new GameObject(name);
            slGo.transform.SetParent(row.transform, false);
            RectTransform slRt = slGo.AddComponent<RectTransform>();
            slRt.anchorMin = new Vector2(0.46f, 0.25f);
            slRt.anchorMax = new Vector2(1f, 0.75f);
            slRt.offsetMin = Vector2.zero;
            slRt.offsetMax = Vector2.zero;

            CreatePanel("Background", slGo.transform, Vector2.zero, Vector2.one, new Color(0.16f, 0.17f, 0.2f, 1f));

            GameObject fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(slGo.transform, false);
            RectTransform faRt = fillArea.AddComponent<RectTransform>();
            faRt.anchorMin = Vector2.zero;
            faRt.anchorMax = Vector2.one;
            faRt.offsetMin = Vector2.zero;
            faRt.offsetMax = Vector2.zero;
            GameObject fill = CreatePanel("Fill", fillArea.transform, Vector2.zero, Vector2.one, new Color(0.75f, 0.22f, 0.2f, 1f));

            GameObject handleArea = new GameObject("Handle Slide Area");
            handleArea.transform.SetParent(slGo.transform, false);
            RectTransform haRt = handleArea.AddComponent<RectTransform>();
            haRt.anchorMin = Vector2.zero;
            haRt.anchorMax = Vector2.one;
            haRt.offsetMin = Vector2.zero;
            haRt.offsetMax = Vector2.zero;
            GameObject handle = CreatePanel("Handle", handleArea.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Color.white);
            handle.GetComponent<RectTransform>().sizeDelta = new Vector2(18f, 28f);

            Slider slider = slGo.AddComponent<Slider>();
            slider.fillRect = fill.GetComponent<RectTransform>();
            slider.handleRect = handle.GetComponent<RectTransform>();
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = val;
            return slider;
        }

        private static Toggle CreateLabeledToggle(string name, Transform parent, string label, float yOffset)
        {
            GameObject row = new GameObject(name + "_Row");
            row.transform.SetParent(parent, false);
            RectTransform rowRt = row.AddComponent<RectTransform>();
            rowRt.anchorMin = new Vector2(0.5f, 0.5f);
            rowRt.anchorMax = new Vector2(0.5f, 0.5f);
            rowRt.sizeDelta = new Vector2(580f, 44f);
            rowRt.anchoredPosition = new Vector2(0f, yOffset);

            CreateText("Label", row.transform, label, 20, TextAnchor.MiddleLeft,
                new Vector2(0f, 0f), new Vector2(0.45f, 1f), Vector2.zero, Color.white);

            GameObject box = CreatePanel(name, row.transform, new Vector2(0.48f, 0.5f), new Vector2(0.48f, 0.5f), new Color(0.18f, 0.19f, 0.22f, 1f));
            box.GetComponent<RectTransform>().sizeDelta = new Vector2(32f, 32f);

            GameObject check = CreatePanel("Checkmark", box.transform, new Vector2(0.2f, 0.2f), new Vector2(0.8f, 0.8f), new Color(0.85f, 0.25f, 0.22f, 1f));

            Toggle toggle = box.AddComponent<Toggle>();
            toggle.targetGraphic = box.GetComponent<Image>();
            toggle.graphic = check.GetComponent<Image>();
            toggle.isOn = false;
            return toggle;
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach (var s in scenes)
            {
                if (s.path == scenePath) return;
            }
            scenes.Insert(0, new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
#endif
