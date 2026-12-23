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
using HorrorFramework.Story;
using HorrorFramework.UI;

namespace HorrorFramework.EditorTools
{
    /// <summary>
    /// 1-click Unity 6 URP Scene Builder for Jilid I: Bengkel Porselen (Reverse-Horror Story Campaign).
    /// Constructs Prologue Bathroom, 3-Floor Rumah Pikiran, Ampas AI + Director, Aksa Betrayal Workshop,
    /// Epilogue Pit with 24 pairs of tearful eyes, and complete Subtitle/Choice/HUD/Menu UI.
    /// </summary>
    public static class Jilid1PorcelainBuilder
    {
        private const string BasePath = "Assets/HorrorFramework";
        private const string DataPath = BasePath + "/Data/Jilid1";
        private const string MaterialsPath = BasePath + "/Materials/Jilid1";
        private const string SettingsPath = BasePath + "/Settings";
        private const string ScenesPath = BasePath + "/Scenes";
        private const string SceneFile = ScenesPath + "/Jilid1_BengkelPorselen.unity";

        private static Font _uiFont;

        [MenuItem("Tools/Horror Game/Build Jilid I: Bengkel Porselen Scene", priority = 0)]
        public static void BuildJilid1Scene()
        {
            HorrorPrototypeBuilder.SyncProjectVersion();
            EnsureDirs();
            EnsureURP();
            _uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Font.CreateDynamicFontFromOSFont("Arial", 16);

            // Create Jilid I Story Items & Notes
            var tongueItem = CreateItem("Item_Shame_Tongue", "shame_tongue", "Potongan: Gumpalan Lidah",
                "Bagian gagap yang telah dipotong dengan Gunting Bedah. Buang ke Lubang Pembuangan.", ItemType.Misc, 0f, new Color(0.85f, 0.35f, 0.4f), "LIDAH");
            var dollItem = CreateItem("Item_Shame_Doll", "shame_doll", "Potongan: Boneka Kain Basah",
                "Sisa tangisan yang masih basah oleh air asin. Buang ke Lubang Pembuangan.", ItemType.Misc, 0f, new Color(0.5f, 0.72f, 0.95f), "BONEKA");
            var batteryItem = CreateItem("Item_J1_Battery", "item_battery", "Baterai Senter",
                "Mengisi daya senter +65%.", ItemType.Battery, 65f, new Color(0.35f, 0.85f, 1f), "BAT");
            var medkitItem = CreateItem("Item_J1_Medkit", "item_medkit", "Perban Porselen",
                "Memulihkan 2 tingkat kesehatan Nara.", ItemType.Medkit, 2f, new Color(1f, 0.45f, 0.45f), "PERBAN");

            var note1 = CreateNote("Note_J1_AksaRule", "j1_note_01", "Catatan Pemahat #1", "Aksa",
                "Nara,\n\n" +
                "Bagian yang layak hidup harus dipisahkan dari bagian yang memalukan.\n" +
                "Jangan pernah biarkan suara gagap itu terdengar lagi di lantai satu.\n" +
                "Aku tidak akan menyentuh kotoran itu dengan tanganku sendiri — kamulah yang harus memotongnya agar tanganmu belajar menjadi bersih.");

            var note2 = CreateNote("Note_J1_FloorScratch", "j1_note_02", "Kertas Basah di Meja Makan", "Nara (Tulisan Anak-Anak)",
                "Kenapa dari bawah lantai dapur selalu ada suara ketukan pelan?\n" +
                "Aksa bilang itu cuma sisa kotoran yang belum terurai.\n" +
                "Tapi kemarin aku dengar mereka memanggil namaku pelan sekali... seperti suara aku sendiri waktu menangis di kamar mandi.");

            var note3 = CreateNote("Note_J1_PorcelainCracks", "j1_note_03", "Cermin Lantai Tiga", "Aksa",
                "Kesempurnaan absolut tidak menyisakan ruang untuk keretakan.\n" +
                "Setiap potongan yang sudah dibuang membuat rumah ini semakin putih dan ringan.\n" +
                "Tinggal satu langkah terakhir di Bengkel Porselen. Kembalikan Gunting Bedah padaku, lalu beristirahatlah selamanya.");

            var allItems = new List<ItemData> { tongueItem, dollItem, batteryItem, medkitItem };
            var allNotes = new List<NoteData> { note1, note2, note3 };

            // Materials + Procedural PBR Albedo & Normal Maps
            Material moldWallMat = CreateMat("J1_MoldWall", new Color(0.24f, 0.23f, 0.2f), 0.05f, 0.2f);
            Material woodFloorMat = CreateMat("J1_WoodFloor", new Color(0.24f, 0.19f, 0.15f), 0.1f, 0.28f);
            Material ceilingMat = CreateMat("J1_Ceiling", new Color(0.1f, 0.1f, 0.11f), 0.05f, 0.15f);
            Material sterileWhiteMat = CreateMat("J1_SterileWhite", new Color(0.88f, 0.9f, 0.92f), 0.1f, 0.55f);
            HorrorPolishFactory.ApplyProceduralPBR(moldWallMat, ProceduralTextureStyle.MoldPlaster, new Vector2(4f, 1.5f));
            HorrorPolishFactory.ApplyProceduralPBR(woodFloorMat, ProceduralTextureStyle.WoodPlanks, new Vector2(8f, 8f));
            HorrorPolishFactory.ApplyProceduralPBR(sterileWhiteMat, ProceduralTextureStyle.WhiteMarble, new Vector2(5f, 5f));
            Material saltWaterMat = CreateMat("J1_SaltWater", new Color(0.08f, 0.14f, 0.2f), 0.25f, 0.85f);
            Material bathroomTileMat = CreateMat("J1_BathTile", new Color(0.24f, 0.27f, 0.28f), 0.15f, 0.45f);
            Material mirrorMat = CreateMat("J1_Mirror", new Color(0.65f, 0.72f, 0.78f), 0.92f, 0.95f);
            Material metalMat = CreateMat("J1_Metal", new Color(0.26f, 0.27f, 0.29f), 0.65f, 0.45f);
            Material lockerMat = CreateMat("J1_Locker", new Color(0.17f, 0.22f, 0.25f), 0.5f, 0.35f);
            Material tvGlowMat = CreateMat("J1_TvScreen", new Color(0.75f, 0.82f, 0.9f), 0f, 0.8f, new Color(0.45f, 0.55f, 0.68f) * 1.4f);
            Material tongueMat = CreateMat("J1_Tongue", new Color(0.62f, 0.22f, 0.26f), 0.1f, 0.75f);
            Material dollMat = CreateMat("J1_WetDoll", new Color(0.32f, 0.38f, 0.46f), 0.05f, 0.5f);
            Material shadowMat = CreateMat("J1_ShadowChild", new Color(0.04f, 0.04f, 0.06f), 0f, 0.2f);
            Material aksaMat = CreateMat("J1_Aksa", new Color(0.92f, 0.94f, 0.96f), 0.15f, 0.65f);
            Material ampasMat = CreateMat("J1_Ampas", new Color(0.42f, 0.38f, 0.4f), 0.05f, 0.45f);
            Material tearEyeMat = CreateMat("J1_TearEye", new Color(0.72f, 0.88f, 1f), 0f, 0.95f, new Color(0.65f, 0.86f, 1f) * 2.8f);
            Material pitBlackMat = CreateMat("J1_PitBlack", new Color(0.02f, 0.02f, 0.025f), 0f, 0.1f);
            Material noteMat = CreateMat("J1_Note", new Color(0.88f, 0.84f, 0.74f), 0f, 0.2f);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.04f, 0.042f, 0.055f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.015f, 0.017f, 0.024f);
            RenderSettings.fogDensity = 0.042f;

            // 1. Level Geometry (Prologue Bathroom + 3-Floor Rumah Pikiran + Epilogue Pit)
            GameObject levelRoot = new GameObject("RumahPikiran_Geometry");
            var bleachWalls = new List<Renderer>();
            var clinicalLights = new List<Light>();
            var tvObjects = new List<GameObject>();

            // --- PROLOGUE BATHROOM (-32..-26, Z: -3..3, Y: 0) ---
            BuildPrologueBathroom(levelRoot.transform, bathroomTileMat, mirrorMat, aksaMat);

            // --- FLOOR 1: RUANG TAMU, DAPUR, RUANG MAKAN (Y = 0) ---
            BuildFloor1(levelRoot.transform, moldWallMat, woodFloorMat, ceilingMat, saltWaterMat, tvGlowMat, bleachWalls, clinicalLights, tvObjects);

            // --- RAMP 1 -> 2 (X = 11, Y: 0 -> 4.2, Z: -10 -> 2) ---
            BuildRamp("Ramp_F1_to_F2", levelRoot.transform, new Vector3(11f, 0f, -10f), new Vector3(11f, 4.2f, 2f), 3.2f, woodFloorMat);

            // --- FLOOR 2: LORONG KAMAR TIDUR (Y = 4.2) ---
            BuildFloor2(levelRoot.transform, moldWallMat, sterileWhiteMat, woodFloorMat, ceilingMat, bleachWalls, clinicalLights);

            // --- RAMP 2 -> 3 (X = -11, Y: 4.2 -> 8.4, Z: -10 -> 2) ---
            BuildRamp("Ramp_F2_to_F3", levelRoot.transform, new Vector3(-11f, 4.2f, -10f), new Vector3(-11f, 8.4f, 2f), 3.2f, sterileWhiteMat);

            // --- FLOOR 3: BENGKEL PORSELEN (Y = 8.4) ---
            GameObject trapdoorFloor = BuildFloor3Workshop(levelRoot.transform, sterileWhiteMat, mirrorMat);

            // --- EPILOGUE: DASAR LUBANG (Y = -12) ---
            BuildEpiloguePit(levelRoot.transform, pitBlackMat, sterileWhiteMat, aksaMat, tearEyeMat);

            // Bake NavMesh across all floors & ramps + GI/Particles/Reverb polish!
            HorrorPolishFactory.MarkHierarchyStaticForGI(levelRoot);
            HorrorPolishFactory.CreateDustMotes(levelRoot.transform, new Vector3(0, 2.2f, 0), new Vector3(26, 4, 22), new Color(0.92f, 0.88f, 0.8f, 0.35f));
            HorrorPolishFactory.CreateDustMotes(levelRoot.transform, new Vector3(0, 6.2f, 0), new Vector3(26, 4, 22), new Color(0.88f, 0.92f, 1f, 0.3f));
            HorrorPolishFactory.CreateReverbZone(levelRoot.transform, "Reverb_RumahPikiran", new Vector3(0, 2f, 0), 10f, 24f, AudioReverbPreset.Hallway);
            HorrorPolishFactory.CreateReverbZone(levelRoot.transform, "Reverb_PorcelainWorkshop", new Vector3(0, 10f, 3f), 8f, 18f, AudioReverbPreset.Bathroom);
            HorrorPolishFactory.CreateReflectionProbe(levelRoot.transform, "Probe_RumahF1", new Vector3(0, 2f, 0), new Vector3(28, 5, 24));
            HorrorPolishFactory.CreateReflectionProbe(levelRoot.transform, "Probe_WorkshopF3", new Vector3(0, 10.2f, 3f), new Vector3(24, 6, 20));
            NavMeshSurface navSurface = levelRoot.AddComponent<NavMeshSurface>();
            navSurface.collectObjects = CollectObjects.Children;
            navSurface.BuildNavMesh();

            // 2. Patrol Waypoints across Floor 1 & Floor 2 for Ampas
            List<Transform> waypoints = BuildAmpasWaypoints();

            // 3. Interactables & Story Objects
            GameObject storyRoot = new GameObject("Jilid1_StoryInteractables");

            // Stairway Doors
            InteractableDoor f2Door = CreateDoor("Door_Stairs_F2", "j1_door_f2", storyRoot.transform, new Vector3(9.4f, 4.2f, 2.2f), 0f, 3.0f, metalMat, startsLocked: true);
            InteractableDoor f3Door = CreateDoor("Door_Stairs_F3", "j1_door_f3", storyRoot.transform, new Vector3(-12.6f, 8.4f, 2.2f), 0f, 3.0f, sterileWhiteMat, startsLocked: true);

            // Hiding Lockers (Floor 1 & Floor 2)
            CreateLocker("Locker_F1_Living", storyRoot.transform, new Vector3(-12.8f, 0f, 10.6f), 180f, lockerMat);
            CreateLocker("Locker_F1_Dining", storyRoot.transform, new Vector3(-12.8f, 0f, -10.6f), 0f, lockerMat);
            CreateLocker("Locker_F2_West", storyRoot.transform, new Vector3(-12.6f, 4.2f, 9.8f), 180f, lockerMat);
            CreateLocker("Locker_F2_Center", storyRoot.transform, new Vector3(0f, 4.2f, 10.6f), 180f, lockerMat);
            CreateLocker("Locker_F2_East", storyRoot.transform, new Vector3(7.5f, 4.2f, -10.5f), 0f, lockerMat);

            // Disposal Chute (Dapur, Floor 1 North-East)
            BuildDisposalChute(storyRoot.transform, metalMat, ampasMat);

            // Manifestation 1: Sculpted 3D Gumpalan Lidah (Floor 1 Living Room)
            BuildManifestation("Manifestation_GumpalanLidah", storyRoot.transform, new Vector3(-6f, 0f, 5f),
                Vector3.one, "SM_GumpalanLidah.obj", tongueMat,
                "Gumpalan Lidah", "shame_tongue", ManifestationBehavior.CrawlAndFlee, tongueItem, 1.35f,
                new[] { new Vector3(-9f, 0f, 8f), new Vector3(-2f, 0f, 8f), new Vector3(-2f, 0f, 2f), new Vector3(-9f, 0f, 2f) },
                false, CharacterMotionStyle.DollWeep);

            // Manifestation 2: Sculpted 3D Boneka Kain Basah (Floor 1 Dining Room - Hold 3.5s)
            GameObject dollGo = BuildManifestation("Manifestation_BonekaKain", storyRoot.transform, new Vector3(-6.5f, 0f, -8.5f),
                Vector3.one * 1.15f, "SM_WetClothDoll.obj", dollMat,
                "Boneka Kain Basah", "shame_doll", ManifestationBehavior.MirrorAndWeep, dollItem, 3.5f,
                new[] { new Vector3(-6.5f, 0f, -8.5f) },
                false, CharacterMotionStyle.DollWeep);

            // Manifestation 3: Bayangan Anak Kecil (Floor 2 Bedroom Hall - Crouch Stealth!)
            GameObject shadowGo = BuildManifestation("Manifestation_BayanganAnak", storyRoot.transform, new Vector3(-3.5f, 4.2f, 6.5f),
                Vector3.one * 0.62f, "SM_Aksa_Porcelain.obj", shadowMat,
                "Bayangan Anak Kecil", "shame_shadow", ManifestationBehavior.HideFromNoise, null, 2.0f,
                new[] { new Vector3(-3.5f, 4.2f, 6.5f), new Vector3(-10.5f, 4.2f, 6.5f), new Vector3(4.5f, 4.2f, 6.5f) },
                triggerEmbraceOnCut: true, CharacterMotionStyle.DollWeep);

            // Act 4: Aksa + Giant Mirror Betrayal (Floor 3)
            GameObject aksaWorkshopGo = BuildAksaWorkshop(storyRoot.transform, aksaMat, metalMat, trapdoorFloor);

            // Pickups & Story Notes
            CreatePickup("Pickup_Battery_F1", "j1_bat_1", storyRoot.transform, new Vector3(5.5f, 0.2f, 0f), batteryItem, new Color(0.25f, 0.8f, 1f));
            CreatePickup("Pickup_Medkit_F2", "j1_med_1", storyRoot.transform, new Vector3(5.5f, 4.4f, 8.5f), medkitItem, new Color(0.9f, 0.2f, 0.22f));
            CreateWorldNote("Note_J1_1", storyRoot.transform, new Vector3(-1f, 0.08f, 0.5f), noteMat, note1);
            CreateWorldNote("Note_J1_2", storyRoot.transform, new Vector3(-4.2f, 0.08f, -6.5f), noteMat, note2);
            CreateWorldNote("Note_J1_3", storyRoot.transform, new Vector3(-4.5f, 8.48f, 1.5f), noteMat, note3);

            // Story Triggers + Natural Tutorial Hints + Keypad PIN 4-Digit Supply Puzzle (PIN: 1016)
            CreateStoryTrigger("Trigger_Floor1Scratch", storyRoot.transform, new Vector3(11f, 1.2f, -9f), new Vector3(3.5f, 2.5f, 2.5f), StoryTriggerKind.Floor1ScratchForeshadow);
            CreateStoryTrigger("Trigger_Floor2Escape", storyRoot.transform, new Vector3(11f, 5.2f, 4.5f), new Vector3(4f, 2.5f, 3f), StoryTriggerKind.ReachedFloor2Escape);
            CreateStoryTrigger("Trigger_Act4Shake", storyRoot.transform, new Vector3(-7f, 9.4f, 2f), new Vector3(4f, 2.5f, 4f), StoryTriggerKind.Act4RealWorldShake);

            GameObject tut1 = new GameObject("Tutorial_MoveFlashlight"); tut1.transform.SetParent(storyRoot.transform, false); tut1.transform.position = new Vector3(0f, 1.2f, -1.5f);
            var t1Col = tut1.AddComponent<BoxCollider>(); t1Col.isTrigger = true; t1Col.size = new Vector3(4f, 3f, 4f);
            tut1.AddComponent<TutorialHintTrigger>().Configure(TutorialTopic.BasicMoveAndFlashlight);

            GameObject tut2 = new GameObject("Tutorial_StealthFloor2"); tut2.transform.SetParent(storyRoot.transform, false); tut2.transform.position = new Vector3(4f, 5.2f, 6f);
            var t2Col = tut2.AddComponent<BoxCollider>(); t2Col.isTrigger = true; t2Col.size = new Vector3(5f, 3f, 5f);
            tut2.AddComponent<TutorialHintTrigger>().Configure(TutorialTopic.StealthCrouchAndHide);

            // Bonus Keypad Supply Cabinet in Kitchen (PIN: 1016)
            GameObject kpBarrier = CreateBox("KeypadSupplyDoor", storyRoot.transform, new Vector3(12.2f, 1.3f, 10.5f), new Vector3(1.6f, 2.6f, 0.25f), metalMat);
            kpBarrier.isStatic = false;
            GameObject kpPanel = CreateBox("Keypad_Kitchen", storyRoot.transform, new Vector3(11.1f, 1.35f, 10.3f), new Vector3(0.32f, 0.42f, 0.1f), metalMat);
            kpPanel.isStatic = false;
            GameObject kpLed = GameObject.CreatePrimitive(PrimitiveType.Sphere); kpLed.transform.SetParent(kpPanel.transform, false); kpLed.transform.localPosition = new Vector3(0, 0.35f, -0.6f); kpLed.transform.localScale = Vector3.one * 0.25f;
            kpPanel.AddComponent<KeypadLockInteractable>().Configure("Lemari Persediaan Dapur (Petunjuk: Usia 10 -> 16)", "1016", null, kpBarrier, kpLed.GetComponent<Renderer>());
            CreatePickup("Pickup_KeypadMedkit", "j1_kp_med", storyRoot.transform, new Vector3(12.2f, 0.3f, 11.2f), medkitItem, new Color(1f, 0.35f, 0.38f));

            // Spawn Anchors
            GameObject houseSpawn = new GameObject("Spawn_RumahPikiran_F1");
            houseSpawn.transform.position = new Vector3(0f, 0.08f, -1.5f);
            GameObject pitSpawn = new GameObject("Spawn_EpiloguePit");
            pitSpawn.transform.position = new Vector3(0f, -11.9f, 0f);

            // 4. Player (starts in Prologue Bathroom!)
            PlayerContext player = BuildPlayer(new Vector3(-29f, 0.06f, -1.5f), allItems, allNotes);

            // 5. Ampas Stalker AI (Multi-eyed giant with OPEN REACHING ARMS — no weapon!) + AI Director
            StalkerAI ampasAI = BuildAmpasStalker(player, waypoints, ampasMat, tearEyeMat);

            // 6. Systems Root
            GameObject systemsRoot = new GameObject("GameSystems");
            AIDirector director = systemsRoot.AddComponent<AIDirector>();
            director.Configure(player, ampasAI);

            Volume ppVol = BuildPostProcessing(systemsRoot.transform);
            HorrorAtmosphereController atmos = systemsRoot.AddComponent<HorrorAtmosphereController>();
            atmos.Configure(ppVol, director, player);

            HorrorAudioManager audioMgr = systemsRoot.AddComponent<HorrorAudioManager>();
            HorrorPolishFactory.AutoAssignWavAudioLibrary(audioMgr);
            systemsRoot.AddComponent<GameManager>();

            PorcelainStateManager storyMgr = systemsRoot.AddComponent<PorcelainStateManager>();
            storyMgr.ConfigureReferences(
                player,
                houseSpawn.transform,
                pitSpawn.transform,
                f2Door,
                f3Door,
                tvObjects,
                bleachWalls,
                clinicalLights,
                dollGo,
                shadowGo,
                ampasAI.gameObject,
                aksaWorkshopGo);

            // 7. Complete UI (HUD + Subtitle/HoldBar + MirrorChoiceUI + NoteReader + Menus)
            BuildJilid1UI();

            // 8. Beta.2 Optimization (Occlusion + LOD + GPU Instancing + Profiler + Blind Playtest Telemetry)
            SceneOptimizationTool.OptimizeActiveScene(bakeOcclusion: false);
            EditorSceneManager.SaveScene(scene, SceneFile);
            if (SceneOptimizationTool.BakeOcclusionForSavedScene()) EditorSceneManager.SaveScene(scene, SceneFile);
            AddSceneToBuildSettings(SceneFile);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[Jilid1PorcelainBuilder] Scene built at " + SceneFile);
            EditorUtility.DisplayDialog(
                "Jilid I: Bengkel Porselen Siap!",
                "Scene 'Jilid1_BengkelPorselen.unity' (v" + GameVersion.SemanticVersion + ") telah dibangun!\n\n" +
                "Alur Lengkap yang Bisa Dimainkan:\n" +
                "• Prolog: Cermin Retak Kamar Mandi ('Susun Wajah Baru')\n" +
                "• Babak 1: Ruang Tamu TV Bising + Gumpalan Lidah + Lubang Pembuangan (+Ilusi Upgrade)\n" +
                "• Babak 2: Ruang Makan Air Asin + Boneka Kain Basah (Hold 3.5s) + Kemunculan Ampas\n" +
                "• Babak 3: Lantai 2 + Stealth Crouch Bayangan Anak + Pelukan yang Salah & Lampu Sorot Aksa\n" +
                "• Babak 4: Bengkel Porselen Putih + Pengkhianatan Aksa + Trapdoor\n" +
                "• Epilog: Dasar Lubang dengan 24 pasang mata basah di kegelapan\n\n" +
                "Tekan PLAY untuk memainkan Jilid I!",
                "Mulai Main!");
        }

        private static void BuildPrologueBathroom(Transform parent, Material tileMat, Material mirrorMat, Material aksaMat)
        {
            GameObject root = new GameObject("Prologue_Bathroom");
            root.transform.SetParent(parent, false);
            Vector3 c = new Vector3(-29f, 0f, 0f);

            CreateBox("Bath_Floor", root.transform, c + new Vector3(0, -0.25f, 0), new Vector3(6.4f, 0.5f, 6.4f), tileMat);
            CreateBox("Bath_Ceiling", root.transform, c + new Vector3(0, 3.25f, 0), new Vector3(6.4f, 0.5f, 6.4f), tileMat);
            CreateBox("Bath_WallN", root.transform, c + new Vector3(0, 1.5f, 3f), new Vector3(6.4f, 3.2f, 0.3f), tileMat);
            CreateBox("Bath_WallS", root.transform, c + new Vector3(0, 1.5f, -3f), new Vector3(6.4f, 3.2f, 0.3f), tileMat);
            CreateBox("Bath_WallW", root.transform, c + new Vector3(-3f, 1.5f, 0), new Vector3(0.3f, 3.2f, 6.4f), tileMat);
            CreateBox("Bath_WallE", root.transform, c + new Vector3(3f, 1.5f, 0), new Vector3(0.3f, 3.2f, 6.4f), tileMat);
            CreateBox("Bath_Sink", root.transform, c + new Vector3(0, 0.45f, 2.35f), new Vector3(1.5f, 0.9f, 0.7f), tileMat);

            CreateLight("Bath_FlickerLight", root.transform, c + new Vector3(0, 2.85f, 0.5f), new Color(0.75f, 0.85f, 0.95f), 1.6f, 8f);

            // Cracked Ornate Mirror (.obj) + Crack Decal + Desyncing Aksa Reflection (.obj)
            GameObject mirrorGo = new GameObject("CrackedMirror");
            mirrorGo.transform.SetParent(root.transform, false);
            mirrorGo.transform.position = c + new Vector3(0, 0.85f, 2.75f);
            HorrorPolishFactory.InstantiateModel("SM_OrnateMirror.obj", "MirrorFrameModel", mirrorGo.transform, Vector3.zero, Quaternion.Euler(0, 180f, 0), new Vector3(0.85f, 0.78f, 1f), mirrorMat);
            HorrorPolishFactory.CreateAlphaDecal(mirrorGo.transform, "T_PorcelainCrack_Decal.png", c + new Vector3(0, 1.75f, 2.68f), Quaternion.Euler(0, 180f, 0), new Vector3(1.1f, 1.1f, 1f));

            GameObject reflection = HorrorPolishFactory.InstantiateModel("SM_Aksa_Porcelain.obj", "AksaMirrorReflection", mirrorGo.transform, new Vector3(0f, -0.7f, 0.85f), Quaternion.Euler(0, 180f, 0), Vector3.one * 0.82f, aksaMat);

            GameObject reachArm = HorrorPolishFactory.InstantiateModel("SM_Ampas_Arm.obj", "AksaReachingArm", mirrorGo.transform, new Vector3(0.18f, 0.72f, 0.1f), Quaternion.Euler(0, 180f, 0), Vector3.one * 0.85f, aksaMat);

            BoxCollider trigger = mirrorGo.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0, 0.9f, -0.4f);
            trigger.size = new Vector3(1.8f, 2.0f, 1.4f);

            PrologueMirrorInteractable mi = mirrorGo.AddComponent<PrologueMirrorInteractable>();
            mi.Configure(reflection.transform, reachArm.transform);
        }

        private static void BuildFloor1(Transform parent, Material wallMat, Material floorMat, Material ceilMat, Material waterMat, Material tvMat,
            List<Renderer> bleachWalls, List<Light> clinicalLights, List<GameObject> tvObjects)
        {
            GameObject f1 = new GameObject("Floor1_RumahPikiran");
            f1.transform.SetParent(parent, false);
            const float H = 4.0f;

            CreateBox("F1_Floor", f1.transform, new Vector3(0, -0.25f, 0), new Vector3(28.5f, 0.5f, 24.5f), floorMat);
            // Ceiling with opening on East side for Ramp 1->2
            CreateBox("F1_Ceiling_Main", f1.transform, new Vector3(-3f, H + 0.1f, 0), new Vector3(22.5f, 0.25f, 24.5f), ceilMat);

            // Outer walls (use unique material instances on bleachable walls so they visibly turn white!)
            bleachWalls.Add(CreateBox("F1_WallN", f1.transform, new Vector3(0, H * 0.5f, 12f), new Vector3(28.4f, H, 0.4f), new Material(wallMat)).GetComponent<Renderer>());
            bleachWalls.Add(CreateBox("F1_WallS", f1.transform, new Vector3(0, H * 0.5f, -12f), new Vector3(28.4f, H, 0.4f), new Material(wallMat)).GetComponent<Renderer>());
            bleachWalls.Add(CreateBox("F1_WallW", f1.transform, new Vector3(-14f, H * 0.5f, 0), new Vector3(0.4f, H, 24.4f), new Material(wallMat)).GetComponent<Renderer>());
            bleachWalls.Add(CreateBox("F1_WallE", f1.transform, new Vector3(14f, H * 0.5f, 0), new Vector3(0.4f, H, 24.4f), new Material(wallMat)).GetComponent<Renderer>());

            // Interior Dividers (wide 3m passages for smooth NavMesh)
            bleachWalls.Add(CreateBox("F1_KitchenDivider", f1.transform, new Vector3(2f, H * 0.5f, 8.5f), new Vector3(0.35f, H, 7f), new Material(wallMat)).GetComponent<Renderer>());
            bleachWalls.Add(CreateBox("F1_DiningDivider", f1.transform, new Vector3(-8.5f, H * 0.5f, -4f), new Vector3(11f, H, 0.35f), new Material(wallMat)).GetComponent<Renderer>());

            // Dining Room Cold Salt Water floor plane
            GameObject water = GameObject.CreatePrimitive(PrimitiveType.Cube);
            water.name = "Dining_SaltWater";
            water.transform.SetParent(f1.transform, false);
            water.transform.position = new Vector3(-6.5f, 0.02f, -8f);
            water.transform.localScale = new Vector3(14f, 0.04f, 7.6f);
            Object.DestroyImmediate(water.GetComponent<Collider>());
            water.GetComponent<Renderer>().sharedMaterial = waterMat;

            // 3 Noisy Retro CRT TVs (.obj) in Living Room + Grime Decals
            Vector3[] tvPositions = { new Vector3(-12.5f, 0f, 6f), new Vector3(-7f, 0f, 11f), new Vector3(-3f, 0f, 11f) };
            for (int i = 0; i < tvPositions.Length; i++)
            {
                GameObject tv = HorrorPolishFactory.InstantiateModel("SM_CRT_TV.obj", $"CRT_TV_{i + 1}", f1.transform, tvPositions[i], Quaternion.Euler(0, i == 0 ? 90f : 180f, 0), Vector3.one, tvMat, stripColliders: false, markStatic: true);
                AudioSource src = tv.AddComponent<AudioSource>();
                src.spatialBlend = 1f;
                src.minDistance = 2f;
                src.maxDistance = 14f;
                src.loop = true;
                src.volume = 0.25f;
                tvObjects.Add(tv);
            }
            HorrorPolishFactory.CreateAlphaDecal(f1.transform, "T_BloodGrime_Decal.png", new Vector3(-6.5f, 0.05f, -8.5f), Quaternion.Euler(90f, 0f, 0f), new Vector3(3.2f, 3.2f, 1f));
            HorrorPolishFactory.CreateAlphaDecal(f1.transform, "T_PorcelainCrack_Decal.png", new Vector3(0f, 1.9f, 11.75f), Quaternion.Euler(0f, 180f, 0f), new Vector3(2.4f, 2.4f, 1f));

            // Warm dim starting lights + hidden sterile clinical lights
            CreateLight("F1_LivingDim", f1.transform, new Vector3(-5f, 3.5f, 5f), new Color(0.82f, 0.68f, 0.48f), 1.4f, 12f);
            CreateLight("F1_DiningCold", f1.transform, new Vector3(-6f, 3.5f, -8f), new Color(0.35f, 0.58f, 0.82f), 1.2f, 11f);
            CreateLight("F1_KitchenDim", f1.transform, new Vector3(7f, 3.5f, 7f), new Color(0.75f, 0.55f, 0.38f), 1.2f, 10f);

            clinicalLights.Add(CreateLight("Clinical_F1_A", f1.transform, new Vector3(-5f, 3.7f, 5f), Color.white, 2.8f, 16f));
            clinicalLights.Add(CreateLight("Clinical_F1_B", f1.transform, new Vector3(6f, 3.7f, 6f), Color.white, 2.4f, 14f));
        }

        private static void BuildFloor2(Transform parent, Material moldMat, Material whiteMat, Material floorMat, Material ceilMat,
            List<Renderer> bleachWalls, List<Light> clinicalLights)
        {
            GameObject f2 = new GameObject("Floor2_BedroomHall");
            f2.transform.SetParent(parent, false);
            const float Y = 4.2f;
            const float H = 4.0f;

            // Floor split to leave stairwell cutouts: East cutout (X: 9..13, Z: -10..2) and West cutout for Ramp 2->3
            CreateBox("F2_Floor_Center", f2.transform, new Vector3(0f, Y - 0.15f, 0f), new Vector3(17.5f, 0.3f, 24.4f), floorMat);
            CreateBox("F2_Floor_EastNorth", f2.transform, new Vector3(11.3f, Y - 0.15f, 7.2f), new Vector3(5.6f, 0.3f, 10.2f), whiteMat);
            CreateBox("F2_Floor_WestNorth", f2.transform, new Vector3(-11.3f, Y - 0.15f, 7.2f), new Vector3(5.6f, 0.3f, 10.2f), floorMat);
            CreateBox("F2_Floor_WestSouth", f2.transform, new Vector3(-11.3f, Y - 0.15f, -11.2f), new Vector3(5.6f, 0.3f, 2.2f), floorMat);

            // Half sterile white (East) vs half dark messy (West)
            CreateBox("F2_WallN_W", f2.transform, new Vector3(-7f, Y + H * 0.5f, 12f), new Vector3(14.2f, H, 0.4f), new Material(moldMat));
            CreateBox("F2_WallN_E", f2.transform, new Vector3(7f, Y + H * 0.5f, 12f), new Vector3(14.2f, H, 0.4f), whiteMat);
            CreateBox("F2_WallS", f2.transform, new Vector3(0f, Y + H * 0.5f, -12f), new Vector3(28.4f, H, 0.4f), new Material(moldMat));
            CreateBox("F2_WallW", f2.transform, new Vector3(-14f, Y + H * 0.5f, 0f), new Vector3(0.4f, H, 24.4f), new Material(moldMat));
            CreateBox("F2_WallE", f2.transform, new Vector3(14f, Y + H * 0.5f, 0f), new Vector3(0.4f, H, 24.4f), whiteMat);

            // Bedroom hall pillars / partitions for stealth loops
            bleachWalls.Add(CreateBox("F2_BedroomWallA", f2.transform, new Vector3(-4f, Y + H * 0.5f, 1f), new Vector3(0.4f, H, 8f), new Material(moldMat)).GetComponent<Renderer>());
            bleachWalls.Add(CreateBox("F2_BedroomWallB", f2.transform, new Vector3(4f, Y + H * 0.5f, -1f), new Vector3(0.4f, H, 8f), whiteMat).GetComponent<Renderer>());

            CreateLight("F2_ClinicalEast", f2.transform, new Vector3(8f, Y + 3.5f, 6f), Color.white, 2.6f, 14f);
            CreateLight("F2_DarkWest", f2.transform, new Vector3(-8f, Y + 3.5f, 5f), new Color(0.45f, 0.52f, 0.72f), 1.1f, 11f);
            clinicalLights.Add(CreateLight("Clinical_F2_A", f2.transform, new Vector3(-4f, Y + 3.6f, 6f), Color.white, 2.5f, 14f));
            clinicalLights.Add(CreateLight("Clinical_F2_B", f2.transform, new Vector3(0f, Y + 3.6f, -4f), Color.white, 2.5f, 14f));
        }

        private static GameObject BuildFloor3Workshop(Transform parent, Material whiteMat, Material mirrorMat)
        {
            GameObject f3 = new GameObject("Floor3_PorcelainWorkshop");
            f3.transform.SetParent(parent, false);
            const float Y = 8.4f;
            const float H = 4.6f;

            // Surrounding white porcelain floor leaving a 5x5 central trapdoor hole at (0, Y, 3)
            CreateBox("F3_Floor_W", f3.transform, new Vector3(-8.5f, Y - 0.15f, 3f), new Vector3(11.5f, 0.3f, 20f), whiteMat);
            CreateBox("F3_Floor_E", f3.transform, new Vector3(7.5f, Y - 0.15f, 3f), new Vector3(10f, 0.3f, 20f), whiteMat);
            CreateBox("F3_Floor_S", f3.transform, new Vector3(0f, Y - 0.15f, -3.5f), new Vector3(6f, 0.3f, 8f), whiteMat);
            CreateBox("F3_Floor_N", f3.transform, new Vector3(0f, Y - 0.15f, 9.2f), new Vector3(6f, 0.3f, 7.5f), whiteMat);

            // Removable Trapdoor right beneath Nara's feet in front of Giant Mirror!
            GameObject trapdoor = CreateBox("F3_PorcelainTrapdoor", f3.transform, new Vector3(0f, Y - 0.15f, 3f), new Vector3(5.6f, 0.3f, 5.6f), whiteMat);
            trapdoor.isStatic = false;

            CreateBox("F3_Ceiling", f3.transform, new Vector3(0f, Y + H, 2f), new Vector3(26f, 0.4f, 22f), whiteMat);
            CreateBox("F3_WallN", f3.transform, new Vector3(0f, Y + H * 0.5f, 12f), new Vector3(26f, H, 0.4f), whiteMat);
            CreateBox("F3_WallS", f3.transform, new Vector3(0f, Y + H * 0.5f, -8f), new Vector3(26f, H, 0.4f), whiteMat);
            CreateBox("F3_WallW", f3.transform, new Vector3(-13.5f, Y + H * 0.5f, 2f), new Vector3(0.4f, H, 20.4f), whiteMat);
            CreateBox("F3_WallE", f3.transform, new Vector3(12f, Y + H * 0.5f, 2f), new Vector3(0.4f, H, 20.4f), whiteMat);

            // Giant Porcelain Mirror
            CreateBox("GiantMirror", f3.transform, new Vector3(0f, Y + 2.2f, 9.2f), new Vector3(5.5f, 4.0f, 0.25f), mirrorMat);

            CreateLight("F3_BrightWhiteA", f3.transform, new Vector3(0f, Y + 4.1f, 3f), Color.white, 4.2f, 22f);
            CreateLight("F3_BrightWhiteB", f3.transform, new Vector3(-6f, Y + 4.1f, 3f), Color.white, 3.0f, 16f);
            return trapdoor;
        }

        private static void BuildEpiloguePit(Transform parent, Material pitBlackMat, Material whiteMat, Material aksaMat, Material eyeMat)
        {
            GameObject pit = new GameObject("Epilogue_DasarLubang");
            pit.transform.SetParent(parent, false);
            const float Y = -12f;

            CreateBox("Pit_Floor", pit.transform, new Vector3(0, Y - 0.25f, 0), new Vector3(16f, 0.5f, 16f), pitBlackMat);
            CreateBox("Pit_WallN", pit.transform, new Vector3(0, Y + 6f, 8f), new Vector3(16f, 12f, 0.4f), pitBlackMat);
            CreateBox("Pit_WallS", pit.transform, new Vector3(0, Y + 6f, -8f), new Vector3(16f, 12f, 0.4f), pitBlackMat);
            CreateBox("Pit_WallW", pit.transform, new Vector3(-8f, Y + 6f, 0), new Vector3(0.4f, 12f, 16f), pitBlackMat);
            CreateBox("Pit_WallE", pit.transform, new Vector3(8f, Y + 6f, 0), new Vector3(0.4f, 12f, 16f), pitBlackMat);

            // Blinding white hatch far overhead with Aksa's silhouette closing the lid
            CreateBox("Pit_BrightHatchTop", pit.transform, new Vector3(0, Y + 11.2f, 0), new Vector3(3.2f, 0.2f, 3.2f), whiteMat);
            CreateLight("Pit_HatchLight", pit.transform, new Vector3(0, Y + 10.6f, 0), Color.white, 4.5f, 12f);

            GameObject aksaTop = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            aksaTop.name = "AksaSilhouetteOverhead";
            aksaTop.transform.SetParent(pit.transform, false);
            aksaTop.transform.position = new Vector3(0.5f, Y + 10.4f, 0.9f);
            aksaTop.transform.localScale = new Vector3(0.45f, 0.9f, 0.45f);
            aksaTop.GetComponent<Renderer>().sharedMaterial = aksaMat;

            // 24 pairs of tearful glowing eyes watching peacefully around Nara in the darkness!
            for (int i = 0; i < 24; i++)
            {
                float angle = (i / 24f) * Mathf.PI * 2f;
                float radius = Random.Range(4.8f, 6.8f);
                float h = Y + Random.Range(0.9f, 2.8f);
                Vector3 center = new Vector3(Mathf.Cos(angle) * radius, h, Mathf.Sin(angle) * radius);
                Vector3 right = Vector3.Cross(Vector3.up, (-center).normalized).normalized;

                for (int e = -1; e <= 1; e += 2)
                {
                    GameObject eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    eye.name = $"TearfulEye_{i}_{(e < 0 ? "L" : "R")}";
                    eye.transform.SetParent(pit.transform, false);
                    eye.transform.position = center + right * (e * 0.11f);
                    eye.transform.localScale = Vector3.one * 0.09f;
                    Object.DestroyImmediate(eye.GetComponent<Collider>());
                    eye.GetComponent<Renderer>().sharedMaterial = eyeMat;
                }
            }
        }

        private static void BuildRamp(string name, Transform parent, Vector3 bottom, Vector3 top, float width, Material mat)
        {
            Vector3 diff = top - bottom;
            float len = diff.magnitude;
            GameObject ramp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ramp.name = name;
            ramp.transform.SetParent(parent, false);
            ramp.transform.position = (bottom + top) * 0.5f - Vector3.up * 0.15f;
            ramp.transform.localScale = new Vector3(width, 0.3f, len);
            ramp.transform.rotation = Quaternion.LookRotation(diff.normalized, Vector3.up);
            ramp.isStatic = true;
            ramp.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private static void BuildDisposalChute(Transform parent, Material metalMat, Material ampasMat)
        {
            GameObject root = new GameObject("LubangPembuangan_Chute");
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(8.2f, 0f, 9.8f);

            CreateBox("ChuteFrame", root.transform, new Vector3(0, 0.5f, 0), new Vector3(1.8f, 1.0f, 1.8f), metalMat);
            GameObject lidPivot = new GameObject("ChuteLidPivot");
            lidPivot.transform.SetParent(root.transform, false);
            lidPivot.transform.localPosition = new Vector3(0, 1.02f, 0.85f);
            GameObject lid = CreateBox("ChuteLid", lidPivot.transform, new Vector3(0, 0.04f, -0.85f), new Vector3(1.65f, 0.08f, 1.65f), metalMat);
            lid.isStatic = false;

            GameObject armsRoot = new GameObject("AmpasStitchedArms");
            armsRoot.transform.SetParent(root.transform, false);
            armsRoot.transform.localPosition = new Vector3(0, 1.3f, 0);
            for (int i = -1; i <= 1; i += 2)
            {
                GameObject arm = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                arm.transform.SetParent(armsRoot.transform, false);
                arm.transform.localPosition = new Vector3(i * 0.45f, 0.35f, -0.25f);
                arm.transform.localRotation = Quaternion.Euler(-25f, 0f, i * 18f);
                arm.transform.localScale = new Vector3(0.22f, 0.85f, 0.22f);
                Object.DestroyImmediate(arm.GetComponent<Collider>());
                arm.GetComponent<Renderer>().sharedMaterial = ampasMat;
            }

            BoxCollider col = root.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.center = new Vector3(0, 0.8f, 0);
            col.size = new Vector3(2.2f, 1.8f, 2.2f);

            DisposalChuteInteractable chute = root.AddComponent<DisposalChuteInteractable>();
            chute.Configure(lidPivot.transform, armsRoot);
        }

        private static GameObject BuildManifestation(string name, Transform parent, Vector3 pos, Vector3 scale, string objFile, Material mat,
            string displayName, string shameId, ManifestationBehavior behavior, ItemData reward, float holdDur, Vector3[] anchorCoords, bool triggerEmbraceOnCut, CharacterMotionStyle animStyle)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            GameObject mesh = HorrorPolishFactory.InstantiateModel(objFile, name + "_Model", go.transform, Vector3.zero, Quaternion.identity, scale, mat);

            SphereCollider trigger = go.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0, 0.6f, 0);
            trigger.radius = 1.35f;

            var anchors = new List<Transform>();
            for (int i = 0; i < anchorCoords.Length; i++)
            {
                GameObject a = new GameObject($"{name}_Anchor_{i}");
                a.transform.SetParent(parent, false);
                a.transform.position = anchorCoords[i];
                anchors.Add(a.transform);
            }

            ShameManifestation sm = go.AddComponent<ShameManifestation>();
            sm.Configure(displayName, shameId, behavior, reward, holdDur, anchors, triggerEmbraceOnCut);
            go.AddComponent<ProceduralCharacterAnimator>().Configure(animStyle, mesh.transform);
            return go;
        }

        private static GameObject BuildAksaWorkshop(Transform parent, Material aksaMat, Material metalMat, GameObject trapdoorFloor)
        {
            GameObject root = new GameObject("Aksa_PorcelainWorkshop");
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(0f, 8.4f, 6.8f);
            root.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

            GameObject body = HorrorPolishFactory.InstantiateModel("SM_Aksa_Porcelain.obj", "AksaModel", root.transform, Vector3.zero, Quaternion.identity, Vector3.one, aksaMat);

            GameObject smile = GameObject.CreatePrimitive(PrimitiveType.Cube);
            smile.name = "AksaSmile";
            smile.transform.SetParent(body.transform, false);
            smile.transform.localPosition = new Vector3(0f, 1.82f, 0.16f);
            smile.transform.localScale = new Vector3(0.10f, 0.025f, 0.03f);
            Object.DestroyImmediate(smile.GetComponent<Collider>());
            smile.GetComponent<Renderer>().sharedMaterial = metalMat;

            GameObject lever = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lever.name = "TrapdoorLever";
            lever.transform.SetParent(root.transform, false);
            lever.transform.localPosition = new Vector3(1.6f, 1.1f, 0.2f);
            lever.transform.localScale = new Vector3(0.12f, 0.75f, 0.12f);
            lever.GetComponent<Renderer>().sharedMaterial = metalMat;

            BoxCollider col = root.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.center = new Vector3(0, 1.1f, 0.4f);
            col.size = new Vector3(2.2f, 2.2f, 2.2f);

            AksaBetrayalInteractable betrayal = root.AddComponent<AksaBetrayalInteractable>();
            betrayal.Configure(trapdoorFloor, lever.transform, smile.transform);
            root.AddComponent<ProceduralCharacterAnimator>().Configure(CharacterMotionStyle.AksaPoised, body.transform);
            return root;
        }

        private static StalkerAI BuildAmpasStalker(PlayerContext player, List<Transform> waypoints, Material bodyMat, Material eyeMat)
        {
            GameObject go = new GameObject("Ampas_Stalker");
            go.transform.position = new Vector3(6.8f, 0f, 8.2f);

            NavMeshAgent agent = go.AddComponent<NavMeshAgent>();
            agent.radius = 0.48f;
            agent.height = 2.4f;
            agent.speed = 2.5f;
            agent.angularSpeed = 300f;
            agent.acceleration = 14f;
            agent.stoppingDistance = 0.6f;

            // Sculpted 3D Ampas with WIDE OPEN REACHING ARMS (.obj) — no weapons!
            GameObject core = HorrorPolishFactory.InstantiateModel("SM_Ampas_Body.obj", "AmpasBodyModel", go.transform, Vector3.zero, Quaternion.identity, Vector3.one, bodyMat);
            GameObject armL = HorrorPolishFactory.InstantiateModel("SM_Ampas_Arm.obj", "ReachingArm_L", core.transform, new Vector3(-0.48f, 1.66f, 0.10f), Quaternion.Euler(14f, 10f, 0f), Vector3.one, bodyMat);
            GameObject armR = HorrorPolishFactory.InstantiateModel("SM_Ampas_Arm.obj", "ReachingArm_R", core.transform, new Vector3(0.48f, 1.66f, 0.10f), Quaternion.Euler(14f, -10f, 0f), Vector3.one, bodyMat);

            // Multiple tearful pale eyes across face/torso
            Vector3[] eyeOffsets =
            {
                new Vector3(-0.10f, 2.15f, 0.48f), new Vector3(0.14f, 2.15f, 0.48f),
                new Vector3(-0.24f, 1.88f, 0.45f), new Vector3(0.24f, 1.88f, 0.45f),
                new Vector3(0.02f, 1.72f, 0.48f)
            };
            for (int i = 0; i < eyeOffsets.Length; i++)
            {
                GameObject eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                eye.transform.SetParent(core.transform, false);
                eye.transform.localPosition = eyeOffsets[i];
                eye.transform.localScale = Vector3.one * 0.08f;
                Object.DestroyImmediate(eye.GetComponent<Collider>());
                eye.GetComponent<Renderer>().sharedMaterial = eyeMat;
            }

            GameObject eyePoint = new GameObject("EyePoint");
            eyePoint.transform.SetParent(go.transform, false);
            eyePoint.transform.localPosition = new Vector3(0, 2.1f, 0.46f);

            StalkerAI ai = go.AddComponent<StalkerAI>();
            ai.Configure(player, eyePoint.transform, waypoints);
            go.AddComponent<StalkerFootstepAudio>().Configure(FootstepSurface.Mud, 1.75f, 0.62f, 0.78f);
            go.AddComponent<StalkerAnimatorBridge>().SetPlaceholderRoot(core);
            go.AddComponent<ProceduralCharacterAnimator>().Configure(CharacterMotionStyle.AmpasShamble, core.transform, armL.transform, armR.transform);
            return ai;
        }

        private static List<Transform> BuildAmpasWaypoints()
        {
            GameObject root = new GameObject("Ampas_Waypoints");
            Vector3[] coords =
            {
                new Vector3(-6f, 0.1f, 6f), new Vector3(5f, 0.1f, 5f), new Vector3(-6f, 0.1f, -8f), new Vector3(6f, 0.1f, -8f),
                new Vector3(11f, 4.3f, 5f), new Vector3(5f, 4.3f, 8f), new Vector3(-6f, 4.3f, 8f), new Vector3(0f, 4.3f, -6f), new Vector3(-6f, 4.3f, -6f)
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

        private static PlayerContext BuildPlayer(Vector3 spawnPos, List<ItemData> items, List<NoteData> notes)
        {
            GameObject go = new GameObject("Player_Nara");
            go.tag = "Player";
            go.transform.position = spawnPos;

            CharacterController cc = go.AddComponent<CharacterController>();
            cc.height = 1.65f; // Nara is 10 years old — slightly shorter eye level for immersion!
            cc.radius = 0.34f;
            cc.center = new Vector3(0, 0.825f, 0);
            cc.stepOffset = 0.35f;

            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(go.transform, false);
            camGo.transform.localPosition = new Vector3(0, 1.42f, 0);
            Camera cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.08f;
            cam.farClipPlane = 80f;
            cam.fieldOfView = 68f;
            cam.backgroundColor = new Color(0.01f, 0.012f, 0.018f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
            HorrorPolishFactory.AttachPlayerAudioAndViewmodel(cam);

            GameObject lightGo = new GameObject("Flashlight");
            lightGo.transform.SetParent(camGo.transform, false);
            lightGo.transform.localPosition = new Vector3(0.16f, -0.14f, 0.25f);
            Light spot = lightGo.AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.range = 20f;
            spot.spotAngle = 52f;
            spot.intensity = 3.8f;
            spot.color = new Color(1f, 0.94f, 0.84f);
            spot.shadows = LightShadows.Soft;
            FlashlightController fl = lightGo.AddComponent<FlashlightController>();
            fl.Configure(spot);

            PlayerInputHandler input = go.AddComponent<PlayerInputHandler>();
            FirstPersonController fps = go.AddComponent<FirstPersonController>();
            fps.Configure(camGo.transform);
            PlayerVitals vitals = go.AddComponent<PlayerVitals>();
            InventorySystem inv = go.AddComponent<InventorySystem>();
            inv.SetRegistries(items, notes);
            PlayerHidingController hide = go.AddComponent<PlayerHidingController>();
            PlayerInteractor interact = go.AddComponent<PlayerInteractor>();
            PlayerContext ctx = go.AddComponent<PlayerContext>();
            ctx.ConfigureReferences(cam, input, fps, vitals, fl, inv, hide, interact);
            return ctx;
        }

        private static void BuildJilid1UI()
        {
            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            esGo.AddComponent<InputSystemUIInputModule>();
#else
            esGo.AddComponent<StandaloneInputModule>();
#endif

            GameObject canvasGo = new GameObject("Jilid1_UICanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            // HUD
            GameObject hudRoot = CreatePanel("HUD_Root", canvasGo.transform, Vector2.zero, Vector2.one, new Color(0, 0, 0, 0));
            Image injuryImg = CreatePanel("InjuryOverlay", hudRoot.transform, Vector2.zero, Vector2.one, new Color(0.55f, 0f, 0f, 0f)).GetComponent<Image>();
            injuryImg.raycastTarget = false;

            GameObject cross = CreatePanel("Crosshair", hudRoot.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Color(1, 1, 1, 0.6f));
            cross.GetComponent<RectTransform>().sizeDelta = new Vector2(8, 8);
            cross.GetComponent<Image>().raycastTarget = false;

            Text promptTxt = CreateText("InteractPrompt", hudRoot.transform, "", 23, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.43f), new Vector2(0.5f, 0.43f), new Vector2(860, 44), new Color(1f, 0.94f, 0.72f));
            Text objTxt = CreateText("ObjectiveText", hudRoot.transform, "", 20, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(0, 1), new Vector2(960, 46), Color.white);
            objTxt.rectTransform.pivot = new Vector2(0, 1);
            objTxt.rectTransform.anchoredPosition = new Vector2(30, -24);

            Image[] hpPips = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                GameObject p = CreatePanel($"HP_{i}", hudRoot.transform, new Vector2(0, 1), new Vector2(0, 1), new Color(0.85f, 0.88f, 0.9f, 0.9f));
                p.GetComponent<RectTransform>().pivot = new Vector2(0, 1);
                p.GetComponent<RectTransform>().sizeDelta = new Vector2(44, 12);
                p.GetComponent<RectTransform>().anchoredPosition = new Vector2(30 + i * 52, -74);
                hpPips[i] = p.GetComponent<Image>();
            }

            Text batTxt = CreateText("BatteryText", hudRoot.transform, "LIGHT ON 100%", 18, TextAnchor.MiddleRight, new Vector2(1, 1), new Vector2(1, 1), new Vector2(260, 28), new Color(0.95f, 0.9f, 0.65f));
            batTxt.rectTransform.pivot = new Vector2(1, 1);
            batTxt.rectTransform.anchoredPosition = new Vector2(-30, -22);
            GameObject batBg = CreatePanel("BatBg", hudRoot.transform, new Vector2(1, 1), new Vector2(1, 1), new Color(0.1f, 0.1f, 0.12f, 0.85f));
            batBg.GetComponent<RectTransform>().pivot = new Vector2(1, 1);
            batBg.GetComponent<RectTransform>().sizeDelta = new Vector2(210, 12);
            batBg.GetComponent<RectTransform>().anchoredPosition = new Vector2(-30, -54);
            Image batFill = CreateFillBar("BatFill", batBg.transform, new Color(1f, 0.9f, 0.45f));

            GameObject stamBg = CreatePanel("StaminaBg", hudRoot.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Color(0.08f, 0.09f, 0.11f, 0.8f));
            stamBg.GetComponent<RectTransform>().sizeDelta = new Vector2(320, 10);
            stamBg.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 140);
            CanvasGroup stamGrp = stamBg.AddComponent<CanvasGroup>();
            Image stamFill = CreateFillBar("StaminaFill", stamBg.transform, new Color(0.85f, 0.9f, 0.96f));

            Image[] slotBgs = new Image[InventorySystem.MaxSlots];
            Text[] slotTxts = new Text[InventorySystem.MaxSlots];
            for (int i = 0; i < InventorySystem.MaxSlots; i++)
            {
                GameObject s = CreatePanel($"Slot_{i}", hudRoot.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Color(0.08f, 0.09f, 0.11f, 0.8f));
                s.GetComponent<RectTransform>().sizeDelta = new Vector2(78, 62);
                s.GetComponent<RectTransform>().anchoredPosition = new Vector2(-220 + i * 88, 76);
                slotBgs[i] = s.GetComponent<Image>();
                slotTxts[i] = CreateText($"SlotTxt_{i}", s.transform, $"{i + 1}\n-", 15, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Color.white);
            }

            Text selTxt = CreateText("SelectedItem", hudRoot.transform, "", 16, TextAnchor.MiddleCenter, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(540, 26), Color.white);
            selTxt.rectTransform.anchoredPosition = new Vector2(0, 120);
            Text hintTxt = CreateText("ControlsHint", hudRoot.transform, "", 14, TextAnchor.MiddleCenter, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(1100, 24), new Color(0.7f, 0.72f, 0.76f, 0.8f));
            hintTxt.rectTransform.anchoredPosition = new Vector2(0, 20);

            GameObject toastGo = CreatePanel("Toast", hudRoot.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Color(0.04f, 0.04f, 0.06f, 0.82f));
            toastGo.GetComponent<RectTransform>().sizeDelta = new Vector2(760, 42);
            toastGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -90);
            CanvasGroup toastGrp = toastGo.AddComponent<CanvasGroup>();
            Text toastTxt = CreateText("ToastTxt", toastGo.transform, "", 19, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, new Color(1f, 0.9f, 0.65f));

            Text debugTxt = CreateText("DebugTelemetry", hudRoot.transform, "", 15, TextAnchor.UpperRight, new Vector2(1, 1), new Vector2(1, 1), new Vector2(440, 90), new Color(0.45f, 1f, 0.6f));
            debugTxt.rectTransform.pivot = new Vector2(1, 1);
            debugTxt.rectTransform.anchoredPosition = new Vector2(-30, -90);

            HUDController hud = canvasGo.AddComponent<HUDController>();
            hud.Configure(hudRoot, cross.GetComponent<Image>(), promptTxt, objTxt, hintTxt, stamFill, stamGrp,
                batFill, batTxt, hpPips, injuryImg, slotBgs, slotTxts, selTxt, toastTxt, toastGrp, debugTxt);

            // Subtitle + Hold-to-Interact Bar
            GameObject subPanel = CreatePanel("SubtitleBanner", canvasGo.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Color(0.02f, 0.02f, 0.03f, 0.82f));
            subPanel.GetComponent<RectTransform>().sizeDelta = new Vector2(1060, 92);
            subPanel.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 205);
            CanvasGroup subGrp = subPanel.AddComponent<CanvasGroup>();
            Text subSpeaker = CreateText("Speaker", subPanel.transform, "AKSA", 17, TextAnchor.UpperCenter, new Vector2(0, 1), new Vector2(1, 1), new Vector2(-30, 26), Color.cyan);
            subSpeaker.rectTransform.anchoredPosition = new Vector2(0, -18);
            Text subLine = CreateText("Line", subPanel.transform, "", 20, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Vector2(-40, -24), Color.white);
            subLine.rectTransform.anchoredPosition = new Vector2(0, -8);

            GameObject holdRoot = CreatePanel("HoldProgressRoot", canvasGo.transform, new Vector2(0.5f, 0.36f), new Vector2(0.5f, 0.36f), new Color(0.05f, 0.05f, 0.07f, 0.9f));
            holdRoot.GetComponent<RectTransform>().sizeDelta = new Vector2(420, 34);
            Image holdFill = CreateFillBar("HoldFill", holdRoot.transform, new Color(0.88f, 0.22f, 0.25f));
            Text holdLbl = CreateText("HoldLabel", holdRoot.transform, "MEMOTONG...", 16, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Color.white);
            canvasGo.AddComponent<SubtitleUI>().Configure(subGrp, subSpeaker, subLine, holdRoot, holdFill, holdLbl);

            // Mirror Choice UI (Prologue)
            GameObject mPanel = CreatePanel("MirrorChoicePanel", canvasGo.transform, Vector2.zero, Vector2.one, new Color(0.02f, 0.03f, 0.04f, 0.82f));
            GameObject mCard = CreatePanel("MirrorCard", mPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Color(0.08f, 0.1f, 0.12f, 0.96f));
            mCard.GetComponent<RectTransform>().sizeDelta = new Vector2(760, 420);
            Text mHdr = CreateText("Header", mCard.transform, "SUSUN WAJAH BARU", 32, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.84f), new Vector2(0.5f, 0.84f), new Vector2(680, 48), new Color(0.78f, 0.92f, 1f));
            Text mDesc = CreateText("Desc", mCard.transform, "", 21, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.65f), new Vector2(0.5f, 0.65f), new Vector2(680, 64), Color.white);
            Button optA = CreateButton("OptA", mCard.transform, "Pilihan A", new Vector2(0.5f, 0.40f), Vector2.zero, new Vector2(600, 56));
            Button optB = CreateButton("OptB", mCard.transform, "Pilihan B", new Vector2(0.5f, 0.20f), Vector2.zero, new Vector2(600, 56));
            canvasGo.AddComponent<MirrorChoiceUI>().Configure(mPanel, mHdr, mDesc, optA, optA.GetComponentInChildren<Text>(), optB, optB.GetComponentInChildren<Text>());

            // Note Reader
            GameObject nPanel = CreatePanel("NotePanel", canvasGo.transform, Vector2.zero, Vector2.one, new Color(0, 0, 0, 0.8f));
            GameObject nCard = CreatePanel("NoteCard", nPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Color(0.11f, 0.1f, 0.09f, 0.97f));
            nCard.GetComponent<RectTransform>().sizeDelta = new Vector2(760, 600);
            Text nTitle = CreateText("NTitle", nCard.transform, "", 28, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(1, 1), new Vector2(-64, 44), new Color(0.96f, 0.9f, 0.76f));
            nTitle.rectTransform.anchoredPosition = new Vector2(0, -44);
            Text nAuth = CreateText("NAuth", nCard.transform, "", 18, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(1, 1), new Vector2(-64, 28), new Color(0.72f, 0.68f, 0.58f));
            nAuth.rectTransform.anchoredPosition = new Vector2(0, -86);
            Text nBody = CreateText("NBody", nCard.transform, "", 20, TextAnchor.UpperLeft, Vector2.zero, Vector2.one, new Vector2(-64, -200), new Color(0.9f, 0.88f, 0.84f));
            Text nHint = CreateText("NHint", nCard.transform, "", 16, TextAnchor.MiddleLeft, new Vector2(0, 0), new Vector2(0.65f, 0), new Vector2(-32, 36), Color.gray);
            nHint.rectTransform.anchoredPosition = new Vector2(16, 36);
            Button nClose = CreateButton("NClose", nCard.transform, "TUTUP", new Vector2(1, 0), new Vector2(-100, 38), new Vector2(140, 42));
            canvasGo.AddComponent<NoteReaderUI>().Configure(nPanel, nTitle, nAuth, nBody, nHint, nClose);

            // Menus (Main, Pause, Settings, GameOver, Victory Jilid I)
            GameObject mainP = CreatePanel("MainMenuPanel", canvasGo.transform, Vector2.zero, Vector2.one, new Color(0.03f, 0.03f, 0.04f, 0.94f));
            CreateText("Title", mainP.transform, "JILID I: BENGKEL PORSELEN", 54, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.74f), new Vector2(0.5f, 0.74f), new Vector2(1050, 78), new Color(0.9f, 0.92f, 0.96f));
            CreateText("Sub", mainP.transform, "Reverse-Horror Psikologis — Rumah Pikiran Nara & Aksa", 21, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.66f), new Vector2(0.5f, 0.66f), new Vector2(900, 36), new Color(0.7f, 0.76f, 0.84f));
            Button cBtn = CreateButton("Continue", mainP.transform, "LANJUTKAN CHECKPOINT", new Vector2(0.5f, 0.52f), Vector2.zero, new Vector2(340, 52));
            Button nBtn = CreateButton("NewGame", mainP.transform, "MULAI JILID I", new Vector2(0.5f, 0.44f), Vector2.zero, new Vector2(340, 52));
            Button sBtn = CreateButton("Settings", mainP.transform, "PENGATURAN", new Vector2(0.5f, 0.36f), Vector2.zero, new Vector2(340, 52));
            Button qBtn = CreateButton("Quit", mainP.transform, "KELUAR", new Vector2(0.5f, 0.28f), Vector2.zero, new Vector2(340, 52));
            Text mainVer = CreateText("MainVer", mainP.transform, $"{GameVersion.DisplayVersion}  ({GameVersion.StageLabel})", 16, TextAnchor.LowerRight, new Vector2(1, 0), new Vector2(1, 0), new Vector2(620, 32), new Color(0.6f, 0.62f, 0.66f));
            mainVer.rectTransform.pivot = new Vector2(1, 0);
            mainVer.rectTransform.anchoredPosition = new Vector2(-28, 20);

            GameObject pauseP = CreatePanel("PausePanel", canvasGo.transform, Vector2.zero, Vector2.one, new Color(0.02f, 0.02f, 0.03f, 0.84f));
            CreateText("PTitle", pauseP.transform, "JEDA", 46, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.7f), new Vector2(0.5f, 0.7f), new Vector2(500, 64), Color.white);
            Button resBtn = CreateButton("Resume", pauseP.transform, "LANJUT", new Vector2(0.5f, 0.54f), Vector2.zero, new Vector2(300, 50));
            Button pSetBtn = CreateButton("PSet", pauseP.transform, "PENGATURAN", new Vector2(0.5f, 0.46f), Vector2.zero, new Vector2(300, 50));
            Button pRestBtn = CreateButton("PRestart", pauseP.transform, "ULANGI JILID I", new Vector2(0.5f, 0.38f), Vector2.zero, new Vector2(300, 50));
            Button pMainBtn = CreateButton("PMain", pauseP.transform, "MENU UTAMA", new Vector2(0.5f, 0.30f), Vector2.zero, new Vector2(300, 50));
            Text pauseVer = CreateText("PauseVer", pauseP.transform, GameVersion.DisplayVersion, 16, TextAnchor.LowerRight, new Vector2(1, 0), new Vector2(1, 0), new Vector2(300, 32), new Color(0.6f, 0.62f, 0.66f));
            pauseVer.rectTransform.pivot = new Vector2(1, 0);
            pauseVer.rectTransform.anchoredPosition = new Vector2(-28, 20);

            // Full Beta Settings Panel (Audio + Graphics/Gamma + Accessibility/Key Rebind) + Keypad UI
            TrilogyHubBuilder.AttachKeypadUI(canvasGo.transform);
            GameObject setP = TrilogyHubBuilder.BuildFullSettingsPanel(canvasGo.transform, out Button backBtn, out Slider mSl, out Slider sfxSl, out Slider musSl, out Slider moSl, out Slider gpSl, out Toggle invT);

            GameObject goP = CreatePanel("GameOverPanel", canvasGo.transform, Vector2.zero, Vector2.one, new Color(0.12f, 0.01f, 0.02f, 0.92f));
            CreateText("GOTitle", goP.transform, "KESADARAN NARA RETAK", 52, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.66f), new Vector2(0.5f, 0.66f), new Vector2(900, 76), new Color(0.95f, 0.22f, 0.22f));
            Button retryBtn = CreateButton("Retry", goP.transform, "ULANGI CHECKPOINT TERAKHIR", new Vector2(0.5f, 0.46f), Vector2.zero, new Vector2(360, 54));
            Button goMainBtn = CreateButton("GOMain", goP.transform, "MENU UTAMA", new Vector2(0.5f, 0.36f), Vector2.zero, new Vector2(360, 54));

            GameObject vicP = CreatePanel("VictoryPanel", canvasGo.transform, Vector2.zero, Vector2.one, new Color(0.01f, 0.01f, 0.02f, 0.96f));
            CreateText("VTitle", vicP.transform, "JILID I SELESAI", 56, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.68f), new Vector2(0.5f, 0.68f), new Vector2(900, 76), new Color(0.75f, 0.88f, 1f));
            CreateText("VSub", vicP.transform, "Dasar Lubang — Puluhan mata basah menatap lega.\nBersambung ke Jilid II: Para Penghuni Bawah Lantai...", 24, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.56f), new Vector2(0.5f, 0.56f), new Vector2(960, 72), new Color(0.84f, 0.88f, 0.92f));
            Button vNext = CreateButton("VNext", vicP.transform, "LANJUT KE JILID II", new Vector2(0.5f, 0.42f), Vector2.zero, new Vector2(360, 56));
            Button vAgain = CreateButton("VAgain", vicP.transform, "MAIN ULANG JILID I", new Vector2(0.5f, 0.32f), Vector2.zero, new Vector2(360, 50));
            Button vMain = CreateButton("VMain", vicP.transform, "MENU UTAMA", new Vector2(0.5f, 0.22f), Vector2.zero, new Vector2(360, 50));

            MenuManager mm = canvasGo.AddComponent<MenuManager>();
            mm.ConfigurePanels(mainP, pauseP, setP, goP, vicP);
            mm.ConfigureMainButtons(cBtn, nBtn, sBtn, qBtn);
            mm.ConfigurePauseButtons(resBtn, pSetBtn, pRestBtn, pMainBtn);
            mm.ConfigureEndButtons(retryBtn, goMainBtn, vAgain, vMain, vNext);
            mm.ConfigureSettings(mSl, sfxSl, musSl, moSl, gpSl, invT, backBtn);
            mm.ConfigureVersionLabels(mainVer, pauseVer);
        }

        // --- Compact Editor Helper Methods ---
        private static void EnsureDirs()
        {
            foreach (string d in new[] { BasePath, DataPath, MaterialsPath, SettingsPath, ScenesPath })
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
            AssetDatabase.Refresh();
        }

        private static void EnsureURP()
        {
            if (GraphicsSettings.defaultRenderPipeline != null) return;
            string p = SettingsPath + "/HorrorURPAsset.asset";
            var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(p);
            if (urp == null)
            {
                var rd = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(rd, SettingsPath + "/HorrorURPRenderer.asset");
                urp = UniversalRenderPipelineAsset.Create(rd);
                AssetDatabase.CreateAsset(urp, p);
                AssetDatabase.SaveAssets();
            }
            GraphicsSettings.defaultRenderPipeline = urp;
            QualitySettings.renderPipeline = urp;
        }

        private static ItemData CreateItem(string file, string id, string name, string desc, ItemType t, float val, Color c, string code)
        {
            string path = $"{DataPath}/{file}.asset";
            var a = AssetDatabase.LoadAssetAtPath<ItemData>(path) ?? ScriptableObject.CreateInstance<ItemData>();
            if (!AssetDatabase.Contains(a)) AssetDatabase.CreateAsset(a, path);
            a.itemId = id; a.displayName = name; a.description = desc; a.itemType = t; a.effectValue = val; a.badgeColor = c; a.shortCode = code;
            EditorUtility.SetDirty(a);
            return a;
        }

        private static NoteData CreateNote(string file, string id, string title, string author, string body)
        {
            string path = $"{DataPath}/{file}.asset";
            var a = AssetDatabase.LoadAssetAtPath<NoteData>(path) ?? ScriptableObject.CreateInstance<NoteData>();
            if (!AssetDatabase.Contains(a)) AssetDatabase.CreateAsset(a, path);
            a.noteId = id; a.title = title; a.author = author; a.bodyText = body;
            EditorUtility.SetDirty(a);
            return a;
        }

        private static Material CreateMat(string name, Color col, float met, float smooth, Color? emit = null)
        {
            string path = $"{MaterialsPath}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                AssetDatabase.CreateAsset(m, path);
            }
            m.color = col;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", met);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
            if (emit.HasValue && m.HasProperty("_EmissionColor")) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", emit.Value); }
            EditorUtility.SetDirty(m);
            return m;
        }

        private static GameObject CreateBox(string name, Transform p, Vector3 pos, Vector3 scale, Material mat)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = name; g.transform.SetParent(p, false); g.transform.position = pos; g.transform.localScale = scale; g.isStatic = true;
            if (mat != null) g.GetComponent<Renderer>().sharedMaterial = mat;
            return g;
        }

        private static Light CreateLight(string name, Transform p, Vector3 pos, Color col, float intensity, float range)
        {
            var g = new GameObject(name);
            g.transform.SetParent(p, false); g.transform.position = pos;
            var l = g.AddComponent<Light>(); l.type = LightType.Point; l.color = col; l.intensity = intensity; l.range = range; l.shadows = LightShadows.Soft;
            return l;
        }

        private static InteractableDoor CreateDoor(string name, string saveId, Transform p, Vector3 hingePos, float rotY, float width, Material mat, bool startsLocked)
        {
            var pivot = new GameObject(name);
            pivot.transform.SetParent(p, false); pivot.transform.position = hingePos; pivot.transform.rotation = Quaternion.Euler(0, rotY, 0);
            var leaf = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leaf.transform.SetParent(pivot.transform, false); leaf.transform.localPosition = new Vector3(width * 0.5f, 1.3f, 0); leaf.transform.localScale = new Vector3(width, 2.6f, 0.14f);
            leaf.GetComponent<Renderer>().sharedMaterial = mat;
            var d = pivot.AddComponent<InteractableDoor>();
            d.Configure(saveId, pivot.transform, 92f, startsLocked);
            return d;
        }

        private static void CreateLocker(string name, Transform p, Vector3 pos, float rotY, Material mat)
        {
            var r = new GameObject(name);
            r.transform.SetParent(p, false); r.transform.position = pos; r.transform.rotation = Quaternion.Euler(0, rotY, 0);

            void Part(string n, Vector3 lp, Vector3 ls)
            {
                var b = GameObject.CreatePrimitive(PrimitiveType.Cube);
                b.name = n; b.transform.SetParent(r.transform, false); b.transform.localPosition = lp; b.transform.localScale = ls;
                b.GetComponent<Renderer>().sharedMaterial = mat;
            }
            Part("Back", new Vector3(0, 1.1f, -0.45f), new Vector3(1.1f, 2.2f, 0.1f));
            Part("Left", new Vector3(-0.5f, 1.1f, 0), new Vector3(0.1f, 2.2f, 1f));
            Part("Right", new Vector3(0.5f, 1.1f, 0), new Vector3(0.1f, 2.2f, 1f));
            Part("Top", new Vector3(0, 2.2f, 0), new Vector3(1.1f, 0.1f, 1f));

            var doorPivot = new GameObject("DoorPivot"); doorPivot.transform.SetParent(r.transform, false); doorPivot.transform.localPosition = new Vector3(-0.48f, 0, 0.48f);
            var dl = GameObject.CreatePrimitive(PrimitiveType.Cube); dl.transform.SetParent(doorPivot.transform, false); dl.transform.localPosition = new Vector3(0.48f, 0.7f, 0); dl.transform.localScale = new Vector3(0.96f, 1.4f, 0.08f); dl.GetComponent<Renderer>().sharedMaterial = mat;

            var obs = r.AddComponent<NavMeshObstacle>(); obs.shape = NavMeshObstacleShape.Box; obs.center = new Vector3(0, 1.1f, 0); obs.size = new Vector3(1.2f, 2.2f, 1.1f); obs.carving = true;
            var col = r.AddComponent<BoxCollider>(); col.isTrigger = true; col.center = new Vector3(0, 1.1f, 0.15f); col.size = new Vector3(1.15f, 2.2f, 1.1f);

            Transform Anchor(string n, Vector3 lp) { var a = new GameObject(n); a.transform.SetParent(r.transform, false); a.transform.localPosition = lp; return a.transform; }
            r.AddComponent<HidingSpot>().Configure("Lemari Kayu", Anchor("Hide", new Vector3(0, 0.05f, 0)), Anchor("Peek", new Vector3(0, 1.45f, 0.34f)), Anchor("Exit", new Vector3(0, 0.08f, 1.35f)), Anchor("Search", new Vector3(0, 0.05f, 1.65f)), doorPivot.transform);
        }

        private static void CreatePickup(string name, string id, Transform p, Vector3 pos, ItemData item, Color col)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = name; g.transform.SetParent(p, false); g.transform.position = pos; g.transform.localScale = new Vector3(0.32f, 0.24f, 0.32f);
            g.GetComponent<Renderer>().sharedMaterial = CreateMat("Mat_" + name, col, 0.3f, 0.6f, col * 0.4f);
            var sc = g.AddComponent<SphereCollider>(); sc.isTrigger = true; sc.radius = 1.4f;
            g.AddComponent<WorldPickup>().Configure(id, item);
        }

        private static void CreateWorldNote(string name, Transform p, Vector3 pos, Material mat, NoteData data)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = name; g.transform.SetParent(p, false); g.transform.position = pos; g.transform.localScale = new Vector3(0.42f, 0.03f, 0.54f);
            g.GetComponent<Renderer>().sharedMaterial = mat;
            var bc = g.GetComponent<BoxCollider>(); bc.isTrigger = true; bc.size = new Vector3(1.5f, 8f, 1.5f);
            g.AddComponent<ReadableNote>().Configure(data);
        }

        private static void CreateStoryTrigger(string name, Transform p, Vector3 pos, Vector3 size, StoryTriggerKind kind)
        {
            var g = new GameObject(name); g.transform.SetParent(p, false); g.transform.position = pos;
            var bc = g.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.size = size;
            g.AddComponent<StoryZoneTrigger>().Configure(kind);
        }

        private static Volume BuildPostProcessing(Transform p)
        {
            string path = SettingsPath + "/Jilid1VolumeProfile.asset";
            var prof = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path) ?? ScriptableObject.CreateInstance<VolumeProfile>();
            if (!AssetDatabase.Contains(prof)) AssetDatabase.CreateAsset(prof, path);
            if (!prof.TryGet(out Vignette v)) v = prof.Add<Vignette>(true); v.active = true; v.intensity.Override(0.36f);
            if (!prof.TryGet(out FilmGrain fg)) fg = prof.Add<FilmGrain>(true); fg.active = true; fg.intensity.Override(0.28f);
            if (!prof.TryGet(out ChromaticAberration ca)) ca = prof.Add<ChromaticAberration>(true); ca.active = true; ca.intensity.Override(0.05f);
            if (!prof.TryGet(out ColorAdjustments adj)) adj = prof.Add<ColorAdjustments>(true); adj.active = true; adj.saturation.Override(-10f); adj.postExposure.Override(-0.15f);
            EditorUtility.SetDirty(prof);
            var g = new GameObject("Jilid1_Volume"); g.transform.SetParent(p, false);
            var vol = g.AddComponent<Volume>(); vol.isGlobal = true; vol.sharedProfile = prof;
            return vol;
        }

        private static GameObject CreatePanel(string n, Transform p, Vector2 aMin, Vector2 aMax, Color c)
        {
            var g = new GameObject(n); g.transform.SetParent(p, false);
            var rt = g.AddComponent<RectTransform>(); rt.anchorMin = aMin; rt.anchorMax = aMax; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            g.AddComponent<Image>().color = c;
            return g;
        }

        private static Image CreateFillBar(string n, Transform p, Color c)
        {
            var g = CreatePanel(n, p, Vector2.zero, Vector2.one, c);
            var img = g.GetComponent<Image>(); img.type = Image.Type.Filled; img.fillMethod = Image.FillMethod.Horizontal; img.fillAmount = 1f;
            return img;
        }

        private static Text CreateText(string n, Transform p, string txt, int size, TextAnchor align, Vector2 aMin, Vector2 aMax, Vector2 sd, Color c)
        {
            var g = new GameObject(n); g.transform.SetParent(p, false);
            var rt = g.AddComponent<RectTransform>(); rt.anchorMin = aMin; rt.anchorMax = aMax; rt.sizeDelta = sd; rt.anchoredPosition = Vector2.zero;
            var t = g.AddComponent<Text>(); t.font = _uiFont; t.fontSize = size; t.alignment = align; t.text = txt; t.color = c; t.raycastTarget = false;
            return t;
        }

        private static Button CreateButton(string n, Transform p, string lbl, Vector2 anchor, Vector2 offset, Vector2 size)
        {
            var g = CreatePanel(n, p, anchor, anchor, new Color(0.15f, 0.16f, 0.19f, 0.95f));
            var rt = g.GetComponent<RectTransform>(); rt.sizeDelta = size; rt.anchoredPosition = offset;
            var b = g.AddComponent<Button>();
            var cb = b.colors; cb.highlightedColor = new Color(0.28f, 0.34f, 0.42f, 1f); cb.selectedColor = cb.highlightedColor; b.colors = cb;
            CreateText("Lbl", g.transform, lbl, 19, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Color.white);
            return b;
        }

        private static Slider CreateSlider(string n, Transform p, string lbl, float min, float max, float val, float y)
        {
            var row = new GameObject(n + "_Row"); row.transform.SetParent(p, false);
            var rrt = row.AddComponent<RectTransform>(); rrt.anchorMin = rrt.anchorMax = new Vector2(0.5f, 0.5f); rrt.sizeDelta = new Vector2(580, 42); rrt.anchoredPosition = new Vector2(0, y);
            CreateText("L", row.transform, lbl, 19, TextAnchor.MiddleLeft, Vector2.zero, new Vector2(0.45f, 1), Vector2.zero, Color.white);
            var sg = new GameObject(n); sg.transform.SetParent(row.transform, false);
            var srt = sg.AddComponent<RectTransform>(); srt.anchorMin = new Vector2(0.46f, 0.25f); srt.anchorMax = new Vector2(1, 0.75f); srt.offsetMin = srt.offsetMax = Vector2.zero;
            CreatePanel("Bg", sg.transform, Vector2.zero, Vector2.one, new Color(0.16f, 0.17f, 0.2f, 1));
            var fill = CreatePanel("Fill", sg.transform, Vector2.zero, Vector2.one, new Color(0.65f, 0.78f, 0.92f, 1));
            var handle = CreatePanel("Handle", sg.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Color.white);
            handle.GetComponent<RectTransform>().sizeDelta = new Vector2(16, 26);
            var sl = sg.AddComponent<Slider>(); sl.fillRect = fill.GetComponent<RectTransform>(); sl.handleRect = handle.GetComponent<RectTransform>(); sl.minValue = min; sl.maxValue = max; sl.value = val;
            return sl;
        }

        private static Toggle CreateToggle(string n, Transform p, string lbl, float y)
        {
            var row = new GameObject(n + "_Row"); row.transform.SetParent(p, false);
            var rrt = row.AddComponent<RectTransform>(); rrt.anchorMin = rrt.anchorMax = new Vector2(0.5f, 0.5f); rrt.sizeDelta = new Vector2(580, 42); rrt.anchoredPosition = new Vector2(0, y);
            CreateText("L", row.transform, lbl, 19, TextAnchor.MiddleLeft, Vector2.zero, new Vector2(0.45f, 1), Vector2.zero, Color.white);
            var box = CreatePanel(n, row.transform, new Vector2(0.48f, 0.5f), new Vector2(0.48f, 0.5f), new Color(0.18f, 0.19f, 0.22f, 1));
            box.GetComponent<RectTransform>().sizeDelta = new Vector2(30, 30);
            var chk = CreatePanel("Check", box.transform, new Vector2(0.2f, 0.2f), new Vector2(0.8f, 0.8f), new Color(0.65f, 0.82f, 0.95f, 1));
            var t = box.AddComponent<Toggle>(); t.targetGraphic = box.GetComponent<Image>(); t.graphic = chk.GetComponent<Image>(); t.isOn = false;
            return t;
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach (var s in list) if (s.path == scenePath) return;
            list.Insert(0, new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
#endif
