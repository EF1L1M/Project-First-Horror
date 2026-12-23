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
using HorrorFramework.Story.Jilid2;
using HorrorFramework.UI;

namespace HorrorFramework.EditorTools
{
    /// <summary>
    /// 1-click Unity 6 URP Scene Builder for Jilid II: Para Penghuni Bawah Lantai (Survival-Empathy).
    /// Builds Mud Cocoon & Exhaustion Drain, Salt Tear Pool + Living Glass Shards, Ampas Companion & Sacrifice Gate,
    /// Towering White Cathedral + Overseer Mannequins + Optical Illusions, Altar Jendela Mata + Api Putih,
    /// and the Real-World Classroom Reality-Fracture Epilogue.
    /// </summary>
    public static class Jilid2UnderfloorBuilder
    {
        private const string BasePath = "Assets/HorrorFramework";
        private const string DataPath = BasePath + "/Data/Jilid2";
        private const string MaterialsPath = BasePath + "/Materials/Jilid2";
        private const string SettingsPath = BasePath + "/Settings";
        private const string ScenesPath = BasePath + "/Scenes";
        private const string SceneFile = ScenesPath + "/Jilid2_ParaPenghuniBawahLantai.unity";

        private static Font _uiFont;

        [MenuItem("Tools/Horror Game/Build Jilid II: Para Penghuni Bawah Lantai Scene", priority = 0)]
        public static void BuildJilid2Scene()
        {
            HorrorPrototypeBuilder.SyncProjectVersion();
            EnsureDirs();
            EnsureURP();
            _uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Font.CreateDynamicFontFromOSFont("Arial", 16);

            // Items & Lore Notes for Jilid II (including Ampas scar twist & Aksa's social success)
            var medkit = CreateItem("Item_J2_Bandage", "item_medkit", "Benang & Kain Hangat",
                "Memulihkan 2 tingkat kesehatan Nara.", ItemType.Medkit, 2f, new Color(1f, 0.55f, 0.48f), "KAIN");
            var battery = CreateItem("Item_J2_Battery", "item_battery", "Baterai Redup",
                "Mengisi daya senter +65%.", ItemType.Battery, 65f, new Color(0.4f, 0.85f, 1f), "BAT");

            var note1 = CreateNote("Note_J2_Birthday", "j2_note_01", "Kartu Ulang Tahun ke-16 yang Sobek", "Ibu",
                "Selamat ulang tahun ke-16, Nara.\n\n" +
                "Ibu tahu akhir-akhir ini kamu sibuk sekali menang lomba dan selalu tersenyum di depan guru-guru... " +
                "tapi kalau kamu lelah, pulanglah ke kamar ibu seperti dulu ya.\n" +
                "(Sudut kartu ini terpotong rapi oleh gunting bedah dan dibuang ke bawah lantai.)");

            var note2 = CreateNote("Note_J2_AmpasScars", "j2_note_02", "Catatan Bekas Luka Ampas", "Nara (16 Tahun)",
                "Aku baru sadar kenapa tubuh Ampas membengkak begitu besar selama enam tahun ini.\n\n" +
                "Bukan karena ia menyimpan dendam — melainkan karena setiap kali Aksa membuang rasa sakit baru dari atas, " +
                "Ampas selalu menelannya lebih dulu dengan tubuhnya sendiri agar rasa sakit itu tidak pernah menimpaku di dasar lubang.");

            var note3 = CreateNote("Note_J2_CathedralRule", "j2_note_03", "Protokol Katedral Putih", "Aksa",
                "PROSEDUR PENGAWASAN EMOSI:\n" +
                "1. Para Pengawas tidak memburu bentuk fisik, melainkan gejala emosi (gemetar, tangisan, keraguan).\n" +
                "2. Menahan napas sementara waktu dapat menekan gejala tersebut dari sensor Pengawas.\n" +
                "3. Pintu di belakang takhta altar DILARANG dibuka oleh siapa pun — bahkan oleh diriku sendiri.");

            var allItems = new List<ItemData> { medkit, battery };
            var allNotes = new List<NoteData> { note1, note2, note3 };

            // Materials + Procedural PBR Albedo & Normal Maps
            Material mudMat = CreateMat("J2_MudFloor", new Color(0.14f, 0.12f, 0.11f), 0.1f, 0.35f);
            Material drainWallMat = CreateMat("J2_DrainWall", new Color(0.22f, 0.2f, 0.18f), 0.12f, 0.25f);
            Material brickWallMat = CreateMat("J2_FalseBrick", new Color(0.32f, 0.17f, 0.14f), 0.05f, 0.2f);
            Material waterMat = CreateMat("J2_SaltPool", new Color(0.07f, 0.15f, 0.24f), 0.3f, 0.88f);
            Material marbleMat = CreateMat("J2_WhiteMarble", new Color(0.92f, 0.94f, 0.96f), 0.18f, 0.72f);
            HorrorPolishFactory.ApplyProceduralPBR(mudMat, ProceduralTextureStyle.WetMud, new Vector2(8f, 18f));
            HorrorPolishFactory.ApplyProceduralPBR(drainWallMat, ProceduralTextureStyle.MoldPlaster, new Vector2(10f, 2f));
            HorrorPolishFactory.ApplyProceduralPBR(marbleMat, ProceduralTextureStyle.WhiteMarble, new Vector2(6f, 6f));
            Material glassShardMat = CreateMat("J2_GlassShard", new Color(0.95f, 0.35f, 0.45f), 0.75f, 0.95f, new Color(0.9f, 0.2f, 0.32f) * 1.6f);
            Material ampasMat = CreateMat("J2_AmpasCompanion", new Color(0.36f, 0.32f, 0.36f), 0.05f, 0.42f);
            Material tearEyeMat = CreateMat("J2_TearEye", new Color(0.75f, 0.9f, 1f), 0f, 0.95f, new Color(0.7f, 0.88f, 1f) * 2.4f);
            Material overseerMat = CreateMat("J2_OverseerSuit", new Color(0.12f, 0.13f, 0.16f), 0.2f, 0.45f);
            Material whiteFireMat = CreateMat("J2_ApiPutih", Color.white, 0f, 0.9f, Color.white * 4.5f);
            Material redCordMat = CreateMat("J2_RedCord", new Color(0.92f, 0.12f, 0.15f), 0.1f, 0.6f, new Color(0.95f, 0.12f, 0.15f) * 2.2f);
            Material aksaMat = CreateMat("J2_AksaTall", new Color(0.95f, 0.97f, 1f), 0.2f, 0.78f);
            Material woodDeskMat = CreateMat("J2_ClassDesk", new Color(0.45f, 0.32f, 0.2f), 0.05f, 0.35f);
            Material classWallMat = CreateMat("J2_ClassWall", new Color(0.78f, 0.76f, 0.7f), 0f, 0.25f);
            Material noteMat = CreateMat("J2_Note", new Color(0.9f, 0.86f, 0.74f), 0f, 0.2f);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.035f, 0.04f, 0.055f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.015f, 0.018f, 0.025f);
            RenderSettings.fogDensity = 0.045f;

            // 1. Level Geometry (Underfloor Labyrinth + Towering White Cathedral + Real-World Classroom)
            GameObject levelRoot = new GameObject("Jilid2_WorldGeometry");

            BuildUnderfloorLabyrinth(levelRoot.transform, mudMat, drainWallMat, waterMat, marbleMat);
            GameObject collapseFloor = BuildWhiteCathedral(levelRoot.transform, marbleMat, out List<GameObject> whiteFirePillars);
            BuildClassroomEpilogue(levelRoot.transform, classWallMat, woodDeskMat, marbleMat, mudMat);

            // Bake NavMesh across Underfloor Labyrinth AND White Cathedral + GI/Particles/Reverb polish!
            HorrorPolishFactory.MarkHierarchyStaticForGI(levelRoot);
            HorrorPolishFactory.CreateDustMotes(levelRoot.transform, new Vector3(0, 2f, 8f), new Vector3(18, 3.6f, 48), new Color(0.65f, 0.78f, 0.92f, 0.32f), 180);
            HorrorPolishFactory.CreateSparkEmitter(levelRoot.transform, new Vector3(0, 3.4f, 31.5f), Color.white);
            HorrorPolishFactory.CreateReverbZone(levelRoot.transform, "Reverb_UnderfloorDrain", new Vector3(0, 2f, 8f), 14f, 34f, AudioReverbPreset.SewerPipe);
            HorrorPolishFactory.CreateReverbZone(levelRoot.transform, "Reverb_WhiteCathedral", new Vector3(0, 16f, 24f), 16f, 36f, AudioReverbPreset.Auditorium);
            HorrorPolishFactory.CreateReflectionProbe(levelRoot.transform, "Probe_Cathedral", new Vector3(0, 16f, 24f), new Vector3(26, 14, 52));
            NavMeshSurface nav = levelRoot.AddComponent<NavMeshSurface>();
            nav.collectObjects = CollectObjects.Children;
            nav.BuildNavMesh();

            // 2. Player (Nara 16yo — starts in Mud Cocoon!)
            PlayerContext player = BuildPlayer(new Vector3(0f, 0.08f, -16.5f), allItems, allNotes);

            // 3. Ampas Companion (Protector!)
            AmpasCompanionAI ampas = BuildAmpasCompanion(player, ampasMat, tearEyeMat);

            // 4. Story Interactables & Hazards
            GameObject storyRoot = new GameObject("Jilid2_StoryObjects");

            // Prologue: Fallen Birthday Card & Sculpted 3D Large Sewing Needle (.obj)
            BuildStitchModel("Prologue_JarumJahit", storyRoot.transform, new Vector3(0f, 0.25f, -11.5f), Quaternion.Euler(0, 25f, 12f), Vector3.one * 2.2f,
                "SM_SewingNeedle.obj", CreateMat("J2_Needle", new Color(0.85f, 0.88f, 0.92f), 0.85f, 0.8f, new Color(0.5f, 0.65f, 0.8f) * 0.9f),
                StitchableKind.PrologueNeedleDrop, 0.6f);

            // Babak 1: Trembling Hand Stitch + False Brick Wall
            BuildStitchObject("Stitch_TanganGemetar", storyRoot.transform, new Vector3(-5.2f, 0.45f, -3.5f), new Vector3(0.42f, 0.42f, 0.42f),
                PrimitiveType.Sphere, CreateMat("J2_Hand", new Color(0.88f, 0.72f, 0.64f), 0.1f, 0.4f, new Color(0.65f, 0.42f, 0.3f) * 0.6f),
                StitchableKind.TremblingHand, 2.6f);

            GameObject falseWall = CreateBox("FalseWall_Babak1", storyRoot.transform, new Vector3(0f, 2.0f, 3.8f), new Vector3(5.6f, 4.0f, 0.55f), new Material(brickWallMat));
            falseWall.isStatic = false;
            falseWall.AddComponent<FalseWallResonance>().Configure(falseWall.GetComponent<Renderer>(), true);

            // Babak 2: Living Glass Shards + Sculpted 3D Reunited Wet Doll (.obj) + Optical Illusion Door + Ampas Sacrifice Gate
            CreateGlassShard("LivingGlassShard_1", storyRoot.transform, new Vector3(-3.5f, 1.2f, 10.5f), glassShardMat);
            CreateGlassShard("LivingGlassShard_2", storyRoot.transform, new Vector3(3.5f, 1.2f, 14.5f), glassShardMat);
            CreateGlassShard("LivingGlassShard_3", storyRoot.transform, new Vector3(-2.5f, 1.2f, 20.5f), glassShardMat);

            BuildStitchModel("Stitch_BonekaMataMenangis", storyRoot.transform, new Vector3(0f, 0.04f, 16.0f), Quaternion.Euler(0, 180f, 0), Vector3.one * 1.45f,
                "SM_WetClothDoll.obj", CreateMat("J2_BigDoll", new Color(0.32f, 0.44f, 0.58f), 0.05f, 0.65f, new Color(0.2f, 0.45f, 0.75f) * 0.5f),
                StitchableKind.WeepingEyesDoll, 3.2f);

            CreateIllusionDoor("IllusionDoor_PoolExit", storyRoot.transform, new Vector3(0f, 2.0f, 25.5f), new Vector3(5.4f, 4.0f, 0.4f), new Material(marbleMat));

            // Ampas Sacrifice Hydraulic Gate at end of Underfloor (Z = 32)
            GameObject gateRoot = new GameObject("AmpasSacrificeGate");
            gateRoot.transform.SetParent(storyRoot.transform, false);
            gateRoot.transform.position = new Vector3(0f, 0f, 32f);
            GameObject sealedMesh = CreateBox("SealedWhiteGate", gateRoot.transform, new Vector3(0f, 2.0f, 32.5f), new Vector3(5.0f, 4.0f, 0.45f), marbleMat);
            sealedMesh.isStatic = false;
            CreateLight("BlindingGateBeam", gateRoot.transform, new Vector3(0f, 3.6f, 31.5f), Color.white, 6.0f, 14f);
            GameObject leverAnchor = new GameObject("LeverSpot"); leverAnchor.transform.SetParent(gateRoot.transform, false); leverAnchor.transform.position = new Vector3(1.8f, 0.1f, 31.2f);
            GameObject cathedralSpawn = new GameObject("CathedralEntrySpawn"); cathedralSpawn.transform.position = new Vector3(0f, 12.1f, 3.5f);
            BoxCollider gateCol = gateRoot.AddComponent<BoxCollider>(); gateCol.isTrigger = true; gateCol.center = new Vector3(0, 1.5f, 0); gateCol.size = new Vector3(4.5f, 3f, 2.5f);
            gateRoot.AddComponent<AmpasSacrificeGate>().Configure(ampas, leverAnchor.transform, sealedMesh, cathedralSpawn.transform);

            // Babak 3: White Cathedral Optical Illusion Door, Light Traps, & 2 Overseer Mannequins
            CreateIllusionDoor("IllusionDoor_CathedralAltar", storyRoot.transform, new Vector3(0f, 14.5f, 31.5f), new Vector3(6.5f, 5.0f, 0.4f), new Material(marbleMat));
            CreateLightTrap("Cathedral_LightTrap_1", storyRoot.transform, new Vector3(-3.5f, 12.6f, 16f), whiteFireMat);
            CreateLightTrap("Cathedral_LightTrap_2", storyRoot.transform, new Vector3(3.5f, 12.6f, 24f), whiteFireMat);

            BuildOverseerMannequin("Overseer_Left", storyRoot.transform, new Vector3(-6.5f, 12.05f, 14f), player, overseerMat,
                new[] { new Vector3(-6.5f, 12.1f, 10f), new Vector3(-6.5f, 12.1f, 27f), new Vector3(-1.5f, 12.1f, 22f) });
            BuildOverseerMannequin("Overseer_Right", storyRoot.transform, new Vector3(6.5f, 12.05f, 22f), player, overseerMat,
                new[] { new Vector3(6.5f, 12.1f, 27f), new Vector3(6.5f, 12.1f, 10f), new Vector3(1.5f, 12.1f, 18f) });

            // Babak 4: Altar Jendela Mata + Red Cord + Aksa + Secret Jilid III Locked Throne Door
            BuildAltarClimax(storyRoot.transform, aksaMat, redCordMat, marbleMat, whiteFirePillars, collapseFloor);

            // Notes & Pickups
            CreateWorldNote("Note_J2_1", storyRoot.transform, new Vector3(1.5f, 0.08f, -11.2f), noteMat, note1);
            CreateWorldNote("Note_J2_2", storyRoot.transform, new Vector3(5.2f, 0.08f, 15.5f), noteMat, note2);
            CreateWorldNote("Note_J2_3", storyRoot.transform, new Vector3(3.5f, 12.08f, 6.0f), noteMat, note3);
            CreatePickup("Pickup_J2_Med", "j2_med_1", storyRoot.transform, new Vector3(-6f, 0.25f, 14f), medkit, new Color(1f, 0.45f, 0.45f));
            CreatePickup("Pickup_J2_Bat", "j2_bat_1", storyRoot.transform, new Vector3(5.5f, 0.25f, -5f), battery, new Color(0.35f, 0.85f, 1f));

            // Natural Tutorial Triggers for Jilid II mechanics
            GameObject tutHold = new GameObject("Tutorial_HoldStitch"); tutHold.transform.SetParent(storyRoot.transform, false); tutHold.transform.position = new Vector3(0, 1.2f, -12.5f);
            var thc = tutHold.AddComponent<BoxCollider>(); thc.isTrigger = true; thc.size = new Vector3(6, 3, 4);
            tutHold.AddComponent<TutorialHintTrigger>().Configure(TutorialTopic.HoldToInteract);

            GameObject tutCat = new GameObject("Tutorial_TearBreath"); tutCat.transform.SetParent(storyRoot.transform, false); tutCat.transform.position = new Vector3(0, 13.2f, 5.5f);
            var tcc = tutCat.AddComponent<BoxCollider>(); tcc.isTrigger = true; tcc.size = new Vector3(8, 3, 4);
            tutCat.AddComponent<TutorialHintTrigger>().Configure(TutorialTopic.TearVisionAndHoldBreath);

            // Epilogue Classroom Spawn
            GameObject classroomSpawn = new GameObject("ClassroomEpilogueSpawn");
            classroomSpawn.transform.position = new Vector3(50f, 0.1f, -2.5f);

            // 5. Systems Root & UI
            GameObject sysRoot = new GameObject("GameSystems");
            Volume ppVol = BuildPostProcessing(sysRoot.transform);
            HorrorAtmosphereController atmos = sysRoot.AddComponent<HorrorAtmosphereController>();
            atmos.Configure(ppVol, null, player);
            HorrorAudioManager audioMgr = sysRoot.AddComponent<HorrorAudioManager>();
            HorrorPolishFactory.AutoAssignWavAudioLibrary(audioMgr);
            sysRoot.AddComponent<GameManager>();

            SubtitleUI subUI = BuildJilid2UI();
            Jilid2StateManager j2Mgr = sysRoot.AddComponent<Jilid2StateManager>();
            j2Mgr.Configure(player, classroomSpawn.transform, subUI);

            SceneOptimizationTool.OptimizeActiveScene(bakeOcclusion: false);
            EditorSceneManager.SaveScene(scene, SceneFile);
            if (SceneOptimizationTool.BakeOcclusionForSavedScene()) EditorSceneManager.SaveScene(scene, SceneFile);
            AddSceneToBuildSettings(SceneFile);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[Jilid2UnderfloorBuilder] Scene built at " + SceneFile);
            EditorUtility.DisplayDialog(
                "Jilid II: Para Penghuni Bawah Lantai Siap!",
                "Scene 'Jilid2_ParaPenghuniBawahLantai.unity' (v" + GameVersion.SemanticVersion + ") telah dibangun!\n\n" +
                "Alur Lengkap Survival-Empathy yang Bisa Dimainkan:\n" +
                "• Prolog: Kepompong hangat Ampas & jatuhnya Jarum Jahit Besar + Kartu Ultah ke-16\n" +
                "• Babak 1: Jahit 'Tangan Gemetar' (Anti-Upgrade) → Resonansi Dinding Palsu\n" +
                "• Babak 2: Berlindung di dekat Ampas dari Pecahan Kaca Hidup → Jahit 'Mata yang Menangis'\n" +
                "• Batas Cahaya: Pengorbanan Ampas menahan tuas hidrolik cahaya putih\n" +
                "• Babak 3: Katedral Putih — Para Pengawas peka emosi (Tahan Napas [Space/LT] + Air Mata [V/R3])\n" +
                "• Babak 4 & Epilog: Jendela Mata, Pemotongan Tali Merah, Api Putih (+ Rahasia Jilid III jika Air Mata aktif!), & Retakan Ruang Kelas!\n\n" +
                "Tekan PLAY untuk memainkan Jilid II!",
                "Mulai Main!");
        }

        private static void BuildUnderfloorLabyrinth(Transform parent, Material mudMat, Material drainMat, Material waterMat, Material marbleMat)
        {
            GameObject u = new GameObject("Underfloor_Labyrinth");
            u.transform.SetParent(parent, false);
            const float H = 4.2f;

            // Floor spanning Z = -20 to +35
            CreateBox("Underfloor_Base", u.transform, new Vector3(0, -0.25f, 7.5f), new Vector3(20f, 0.5f, 56f), mudMat);
            CreateBox("Underfloor_Ceiling", u.transform, new Vector3(0, H + 0.25f, 7.5f), new Vector3(20f, 0.5f, 56f), drainMat);

            // Outer corridor walls
            CreateBox("UF_WallW", u.transform, new Vector3(-9.5f, H * 0.5f, 7.5f), new Vector3(0.5f, H, 56f), drainMat);
            CreateBox("UF_WallE", u.transform, new Vector3(9.5f, H * 0.5f, 7.5f), new Vector3(0.5f, H, 56f), drainMat);
            CreateBox("UF_WallS", u.transform, new Vector3(0, H * 0.5f, -20f), new Vector3(20f, H, 0.5f), drainMat);
            CreateBox("UF_WallN", u.transform, new Vector3(0, H * 0.5f, 35f), new Vector3(20f, H, 0.5f), marbleMat);

            // Babak 1 Divider Wall framing the False Brick Wall at Z = 3.8 (leaving 5.6m center gap)
            CreateBox("UF_Div1_W", u.transform, new Vector3(-6.2f, H * 0.5f, 3.8f), new Vector3(6.8f, H, 0.5f), drainMat);
            CreateBox("UF_Div1_E", u.transform, new Vector3(6.2f, H * 0.5f, 3.8f), new Vector3(6.8f, H, 0.5f), drainMat);

            // Babak 2 Salt Tear Pool reflective water plane (Z = 4.5..25)
            GameObject pool = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pool.name = "SaltTearPool_Water";
            pool.transform.SetParent(u.transform, false);
            pool.transform.position = new Vector3(0, 0.02f, 14.8f);
            pool.transform.localScale = new Vector3(18.5f, 0.04f, 20.5f);
            Object.DestroyImmediate(pool.GetComponent<Collider>());
            pool.GetComponent<Renderer>().sharedMaterial = waterMat;

            // Babak 2 Exit Wall framing Optical Illusion Door at Z = 25.5
            CreateBox("UF_Div2_W", u.transform, new Vector3(-6.2f, H * 0.5f, 25.5f), new Vector3(6.8f, H, 0.5f), marbleMat);
            CreateBox("UF_Div2_E", u.transform, new Vector3(6.2f, H * 0.5f, 25.5f), new Vector3(6.8f, H, 0.5f), marbleMat);

            // Props: piles of discarded exhaustion notebooks & melted clocks in Babak 1
            CreateBox("ScrapPile_1", u.transform, new Vector3(-7f, 0.6f, -8f), new Vector3(2.4f, 1.2f, 3.5f), drainMat);
            CreateBox("ScrapPile_2", u.transform, new Vector3(6.5f, 0.7f, -2f), new Vector3(2.8f, 1.4f, 3.2f), drainMat);

            CreateLight("UF_PitDim", u.transform, new Vector3(0, 3.5f, -13f), new Color(0.55f, 0.62f, 0.78f), 1.4f, 13f);
            CreateLight("UF_DrainAmber", u.transform, new Vector3(-4f, 3.5f, -3f), new Color(0.75f, 0.52f, 0.32f), 1.3f, 12f);
            CreateLight("UF_SaltBlue", u.transform, new Vector3(0, 3.6f, 15f), new Color(0.32f, 0.62f, 0.92f), 1.7f, 16f);
        }

        private static GameObject BuildWhiteCathedral(Transform parent, Material marbleMat, out List<GameObject> whiteFirePillars)
        {
            GameObject cat = new GameObject("WhiteCathedral_Upper");
            cat.transform.SetParent(parent, false);
            const float Y = 12f;
            const float H = 12f;

            // Main Nave Floor (Z = 0..36) + Removable Collapse Floor in front of Altar (Z = 36..44) + Altar Platform (Z = 44..50)
            CreateBox("Cat_Floor_Nave", cat.transform, new Vector3(0, Y - 0.25f, 18f), new Vector3(24f, 0.5f, 36f), marbleMat);
            GameObject collapseFloor = CreateBox("Cat_CollapseFloor", cat.transform, new Vector3(0, Y - 0.25f, 40f), new Vector3(24f, 0.5f, 8.2f), marbleMat);
            collapseFloor.isStatic = false;
            CreateBox("Cat_Floor_Altar", cat.transform, new Vector3(0, Y - 0.25f, 47f), new Vector3(24f, 0.5f, 6.5f), marbleMat);

            // Cathedral Ceiling & Walls
            CreateBox("Cat_Ceiling", cat.transform, new Vector3(0, Y + H, 25f), new Vector3(24.5f, 0.6f, 51f), marbleMat);
            CreateBox("Cat_WallW", cat.transform, new Vector3(-12f, Y + H * 0.5f, 25f), new Vector3(0.5f, H, 51f), marbleMat);
            CreateBox("Cat_WallE", cat.transform, new Vector3(12f, Y + H * 0.5f, 25f), new Vector3(0.5f, H, 51f), marbleMat);
            CreateBox("Cat_WallS", cat.transform, new Vector3(0, Y + H * 0.5f, 0f), new Vector3(24.5f, H, 0.5f), marbleMat);
            CreateBox("Cat_WallN", cat.transform, new Vector3(0, Y + H * 0.5f, 50f), new Vector3(24.5f, H, 0.5f), marbleMat);

            // Illusion Partition framing Cathedral Altar entrance at Z = 31.5
            CreateBox("Cat_PartW", cat.transform, new Vector3(-7.6f, Y + H * 0.5f, 31.5f), new Vector3(8.8f, H, 0.5f), marbleMat);
            CreateBox("Cat_PartE", cat.transform, new Vector3(7.6f, Y + H * 0.5f, 31.5f), new Vector3(8.8f, H, 0.5f), marbleMat);

            // 6 Fluted Classical White Marble Pillars (.obj) + 6 Api Putih Fire Columns (initially OFF)
            whiteFirePillars = new List<GameObject>();
            Material fireMat = CreateMat("J2_FireCol", Color.white, 0f, 0.9f, Color.white * 4.5f);
            float[] zCoords = { 12f, 22f, 38f };
            foreach (float z in zCoords)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    HorrorPolishFactory.InstantiateModel("SM_MarblePillar.obj", $"Pillar_{z}_{side}", cat.transform, new Vector3(side * 8.2f, Y, z), Quaternion.identity, new Vector3(1.1f, 3.0f, 1.1f), marbleMat, stripColliders: false, markStatic: true);
                    GameObject fire = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    fire.name = $"ApiPutih_{z}_{side}";
                    fire.transform.SetParent(cat.transform, false);
                    fire.transform.position = new Vector3(side * 6.5f, Y + H * 0.5f, z);
                    fire.transform.localScale = new Vector3(1.5f, H * 0.5f, 1.5f);
                    Object.DestroyImmediate(fire.GetComponent<Collider>());
                    fire.GetComponent<Renderer>().sharedMaterial = fireMat;
                    whiteFirePillars.Add(fire);
                }
            }

            CreateLight("Cat_Bright1", cat.transform, new Vector3(0, Y + 9f, 12f), Color.white, 4.5f, 26f);
            CreateLight("Cat_Bright2", cat.transform, new Vector3(0, Y + 9f, 26f), Color.white, 4.5f, 26f);
            CreateLight("Cat_BrightAltar", cat.transform, new Vector3(0, Y + 9f, 42f), Color.white, 5.2f, 26f);
            return collapseFloor;
        }

        private static void BuildClassroomEpilogue(Transform parent, Material wallMat, Material deskMat, Material marbleMat, Material mudMat)
        {
            GameObject cls = new GameObject("Epilogue_RealWorldClassroom");
            cls.transform.SetParent(parent, false);
            Vector3 c = new Vector3(50f, 0f, 0f);

            CreateBox("Class_Floor", cls.transform, c + new Vector3(0, -0.25f, 0), new Vector3(14f, 0.5f, 14f), wallMat);
            CreateBox("Class_Ceiling", cls.transform, c + new Vector3(0, 3.8f, 0), new Vector3(14f, 0.4f, 14f), wallMat);
            CreateBox("Class_WallN", cls.transform, c + new Vector3(0, 1.8f, 6.8f), new Vector3(14f, 3.8f, 0.4f), wallMat);
            CreateBox("Class_WallS", cls.transform, c + new Vector3(0, 1.8f, -6.8f), new Vector3(14f, 3.8f, 0.4f), wallMat);
            CreateBox("Class_WallW", cls.transform, c + new Vector3(-6.8f, 1.8f, 0), new Vector3(0.4f, 3.8f, 14f), wallMat);
            CreateBox("Class_WallE", cls.transform, c + new Vector3(6.8f, 1.8f, 0), new Vector3(0.4f, 3.8f, 14f), wallMat);

            // Desks
            for (int r = -1; r <= 1; r++)
                for (int col = -1; col <= 1; col++)
                    CreateBox($"Desk_{r}_{col}", cls.transform, c + new Vector3(col * 3.2f, 0.4f, r * 2.6f), new Vector3(1.3f, 0.8f, 0.8f), deskMat);

            // Reality Fracture! White Cathedral Pillar & Black Mud seeping straight through the classroom wall!
            CreateBox("RealityFracture_MarblePillar", cls.transform, c + new Vector3(2.8f, 1.9f, 5.8f), new Vector3(1.4f, 3.8f, 1.4f), marbleMat);
            CreateBox("RealityFracture_BlackMud", cls.transform, c + new Vector3(-2.5f, 0.08f, 4.2f), new Vector3(4.5f, 0.16f, 3.6f), mudMat);
            CreateLight("Class_Daylight", cls.transform, c + new Vector3(0, 3.3f, 0), new Color(1f, 0.96f, 0.88f), 2.8f, 16f);
        }

        private static void BuildAltarClimax(Transform parent, Material aksaMat, Material redCordMat, Material marbleMat,
            List<GameObject> whiteFirePillars, GameObject collapseFloor)
        {
            GameObject altar = new GameObject("Altar_JendelaMata");
            altar.transform.SetParent(parent, false);
            altar.transform.position = new Vector3(0f, 12f, 45.5f);

            // Jendela Mata (Giant translucent window screen)
            GameObject window = CreateBox("JendelaMata_Screen", altar.transform, new Vector3(0f, 15.2f, 47.8f), new Vector3(7.5f, 4.2f, 0.25f),
                CreateMat("J2_EyeWindow", new Color(0.65f, 0.86f, 1f), 0.2f, 0.9f, new Color(0.45f, 0.72f, 0.95f) * 1.3f));

            // Glowing Red Bond Cord (cut by Aksa!)
            GameObject redCord = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            redCord.name = "RedBondCord_KasihSayang";
            redCord.transform.SetParent(altar.transform, false);
            redCord.transform.position = new Vector3(0f, 14.5f, 46.2f);
            redCord.transform.localScale = new Vector3(0.14f, 2.5f, 0.14f);
            Object.DestroyImmediate(redCord.GetComponent<Collider>());
            redCord.GetComponent<Renderer>().sharedMaterial = redCordMat;

            // Tall Porcelain Aksa (.obj) + Trembling Lever Hand (Secret Jilid III Foreshadowing!)
            GameObject aksa = new GameObject("Aksa_TallCathedral");
            aksa.transform.SetParent(altar.transform, false);
            aksa.transform.position = new Vector3(0f, 12f, 45.0f);
            aksa.transform.rotation = Quaternion.Euler(0, 180f, 0);
            GameObject body = HorrorPolishFactory.InstantiateModel("SM_Aksa_Porcelain.obj", "AksaTallModel", aksa.transform, Vector3.zero, Quaternion.identity, Vector3.one * 1.25f, aksaMat);

            GameObject hand = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            hand.name = "AksaLeverHand";
            hand.transform.SetParent(body.transform, false);
            hand.transform.localPosition = new Vector3(0.38f, 1.05f, 0.28f);
            hand.transform.localScale = Vector3.one * 0.16f;
            hand.GetComponent<Renderer>().sharedMaterial = aksaMat;
            aksa.AddComponent<ProceduralCharacterAnimator>().Configure(CharacterMotionStyle.AksaPoised, body.transform);

            // Sterilization Lever Console
            GameObject lever = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lever.name = "SterilisasiTotal_Lever";
            lever.transform.SetParent(altar.transform, false);
            lever.transform.position = new Vector3(-0.75f, 13.1f, 44.5f);
            lever.transform.localScale = new Vector3(0.14f, 0.9f, 0.14f);
            lever.GetComponent<Renderer>().sharedMaterial = redCordMat;

            // Secret Locked Throne Door behind Aksa (source of faint child sobbing in Jilid III!)
            GameObject throneDoor = CreateBox("LockedThroneDoor_Jilid3Secret", altar.transform, new Vector3(0f, 13.8f, 49.4f), new Vector3(2.4f, 3.4f, 0.35f), marbleMat);

            BoxCollider col = altar.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.center = new Vector3(0, 1.6f, -1.5f);
            col.size = new Vector3(6f, 3.5f, 5f);

            altar.AddComponent<AksaCathedralClimax>().Configure(redCord, aksa, hand.transform, lever.transform, throneDoor.transform, whiteFirePillars, collapseFloor);
        }

        private static AmpasCompanionAI BuildAmpasCompanion(PlayerContext player, Material bodyMat, Material eyeMat)
        {
            GameObject go = new GameObject("Ampas_Companion");
            go.transform.position = new Vector3(0f, 0.05f, -13.5f);

            NavMeshAgent agent = go.AddComponent<NavMeshAgent>();
            agent.radius = 0.52f;
            agent.height = 2.5f;
            agent.speed = 3.6f;
            agent.stoppingDistance = 2.0f;

            GameObject torso = HorrorPolishFactory.InstantiateModel("SM_Ampas_Body.obj", "AmpasCompanionModel", go.transform, Vector3.zero, Quaternion.identity, Vector3.one * 1.12f, bodyMat);
            GameObject armL = HorrorPolishFactory.InstantiateModel("SM_Ampas_Arm.obj", "CompanionArm_L", torso.transform, new Vector3(-0.48f, 1.66f, 0.1f), Quaternion.Euler(16f, 10f, 0f), Vector3.one, bodyMat);
            GameObject armR = HorrorPolishFactory.InstantiateModel("SM_Ampas_Arm.obj", "CompanionArm_R", torso.transform, new Vector3(0.48f, 1.66f, 0.1f), Quaternion.Euler(16f, -10f, 0f), Vector3.one, bodyMat);

            for (int side = -1; side <= 1; side += 2)
            {
                GameObject eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                eye.transform.SetParent(torso.transform, false);
                eye.transform.localPosition = new Vector3(side * 0.12f, 2.15f, 0.48f);
                eye.transform.localScale = Vector3.one * 0.08f;
                Object.DestroyImmediate(eye.GetComponent<Collider>());
                eye.GetComponent<Renderer>().sharedMaterial = eyeMat;
            }

            AmpasCompanionAI ai = go.AddComponent<AmpasCompanionAI>();
            ai.Configure(player);
            go.AddComponent<StalkerFootstepAudio>().Configure(FootstepSurface.Mud, 1.75f, 0.6f, 0.76f);
            go.AddComponent<StalkerAnimatorBridge>().SetPlaceholderRoot(torso);
            go.AddComponent<ProceduralCharacterAnimator>().Configure(CharacterMotionStyle.AmpasShamble, torso.transform, armL.transform, armR.transform);
            return ai;
        }

        private static void BuildOverseerMannequin(string name, Transform parent, Vector3 pos, PlayerContext player, Material suitMat, Vector3[] wpCoords)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;

            NavMeshAgent agent = go.AddComponent<NavMeshAgent>();
            agent.radius = 0.4f;
            agent.height = 2.1f;
            agent.speed = 2.6f;

            GameObject suit = HorrorPolishFactory.InstantiateModel("SM_Overseer_Mannequin.obj", "OverseerModel", go.transform, Vector3.zero, Quaternion.identity, Vector3.one, suitMat);

            var wps = new List<Transform>();
            for (int i = 0; i < wpCoords.Length; i++)
            {
                var wp = new GameObject($"{name}_WP_{i}");
                wp.transform.SetParent(parent, false);
                wp.transform.position = wpCoords[i];
                wps.Add(wp.transform);
            }

            go.AddComponent<OverseerMannequinAI>().Configure(player, wps);
            go.AddComponent<StalkerFootstepAudio>().Configure(FootstepSurface.Marble, 1.35f, 1.05f, 1.2f);
            go.AddComponent<StalkerAnimatorBridge>().SetPlaceholderRoot(suit);
            go.AddComponent<ProceduralCharacterAnimator>().Configure(CharacterMotionStyle.OverseerJerky, suit.transform);
        }

        private static void BuildStitchModel(string name, Transform parent, Vector3 pos, Quaternion rot, Vector3 scale, string objFile, Material mat, StitchableKind kind, float holdDur)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false); go.transform.position = pos; go.transform.rotation = rot;
            HorrorPolishFactory.InstantiateModel(objFile, name + "_Model", go.transform, Vector3.zero, Quaternion.identity, scale, mat);
            var sc = go.AddComponent<SphereCollider>(); sc.isTrigger = true; sc.center = new Vector3(0, 0.6f, 0); sc.radius = 1.4f;
            go.AddComponent<StitchPartInteractable>().Configure(kind, holdDur);
        }

        private static void BuildStitchObject(string name, Transform parent, Vector3 pos, Vector3 scale, PrimitiveType prim, Material mat, StitchableKind kind, float holdDur)
        {
            var go = GameObject.CreatePrimitive(prim);
            go.name = name; go.transform.SetParent(parent, false); go.transform.position = pos; go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            var sc = go.AddComponent<SphereCollider>(); sc.isTrigger = true; sc.radius = 1.6f;
            go.AddComponent<StitchPartInteractable>().Configure(kind, holdDur);
        }

        private static void CreateGlassShard(string name, Transform parent, Vector3 pos, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name; go.transform.SetParent(parent, false); go.transform.position = pos;
            go.transform.localScale = new Vector3(0.28f, 1.15f, 0.18f);
            go.transform.rotation = Quaternion.Euler(18f, 35f, 12f);
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = mat;
            go.AddComponent<LivingGlassShard>();
        }

        private static void CreateIllusionDoor(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = CreateBox(name, parent, pos, scale, mat);
            go.isStatic = false;
            go.AddComponent<OpticalIllusionObject>().Configure(OpticalIllusionKind.HiddenDoor, go.GetComponent<Renderer>(), go.GetComponent<Collider>());
        }

        private static void CreateLightTrap(string name, Transform parent, Vector3 pos, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name; go.transform.SetParent(parent, false); go.transform.position = pos;
            go.transform.localScale = new Vector3(2.4f, 0.6f, 2.4f);
            go.GetComponent<Renderer>().sharedMaterial = mat;
            var col = go.GetComponent<Collider>(); col.isTrigger = true;
            go.AddComponent<OpticalIllusionObject>().Configure(OpticalIllusionKind.HiddenLightTrap, go.GetComponent<Renderer>(), col);
        }

        private static PlayerContext BuildPlayer(Vector3 spawnPos, List<ItemData> items, List<NoteData> notes)
        {
            var go = new GameObject("Player_Nara16");
            go.tag = "Player"; go.transform.position = spawnPos;
            var cc = go.AddComponent<CharacterController>(); cc.height = 1.78f; cc.radius = 0.35f; cc.center = new Vector3(0, 0.89f, 0);

            var camGo = new GameObject("Main Camera"); camGo.tag = "MainCamera";
            camGo.transform.SetParent(go.transform, false); camGo.transform.localPosition = new Vector3(0, 1.54f, 0);
            var cam = camGo.AddComponent<Camera>(); cam.nearClipPlane = 0.08f; cam.farClipPlane = 95f; cam.fieldOfView = 68f;
            cam.backgroundColor = new Color(0.01f, 0.012f, 0.018f); cam.clearFlags = CameraClearFlags.SolidColor;
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
            HorrorPolishFactory.AttachPlayerAudioAndViewmodel(cam);

            var lGo = new GameObject("Flashlight"); lGo.transform.SetParent(camGo.transform, false); lGo.transform.localPosition = new Vector3(0.18f, -0.14f, 0.25f);
            var spot = lGo.AddComponent<Light>(); spot.type = LightType.Spot; spot.range = 22f; spot.spotAngle = 54f; spot.intensity = 3.8f; spot.shadows = LightShadows.Soft;
            var fl = lGo.AddComponent<FlashlightController>(); fl.Configure(spot);

            var input = go.AddComponent<PlayerInputHandler>();
            var fps = go.AddComponent<FirstPersonController>(); fps.Configure(camGo.transform);
            var vit = go.AddComponent<PlayerVitals>();
            var inv = go.AddComponent<InventorySystem>(); inv.SetRegistries(items, notes);
            var hide = go.AddComponent<PlayerHidingController>();
            var inter = go.AddComponent<PlayerInteractor>();
            var ctx = go.AddComponent<PlayerContext>();
            ctx.ConfigureReferences(cam, input, fps, vit, fl, inv, hide, inter);
            return ctx;
        }

        private static SubtitleUI BuildJilid2UI()
        {
            var es = new GameObject("EventSystem"); es.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif

            var cGo = new GameObject("Jilid2_UICanvas");
            var canvas = cGo.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var sc = cGo.AddComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1920, 1080); sc.matchWidthOrHeight = 0.5f;
            cGo.AddComponent<GraphicRaycaster>();

            var hudRoot = CreatePanel("HUD_Root", cGo.transform, Vector2.zero, Vector2.one, new Color(0, 0, 0, 0));
            var inj = CreatePanel("InjuryOverlay", hudRoot.transform, Vector2.zero, Vector2.one, new Color(0.55f, 0, 0, 0)).GetComponent<Image>(); inj.raycastTarget = false;
            var cross = CreatePanel("Crosshair", hudRoot.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Color(1, 1, 1, 0.6f));
            cross.GetComponent<RectTransform>().sizeDelta = new Vector2(8, 8); cross.GetComponent<Image>().raycastTarget = false;

            var prompt = CreateText("Prompt", hudRoot.transform, "", 22, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.43f), new Vector2(0.5f, 0.43f), new Vector2(920, 44), new Color(1f, 0.94f, 0.72f));
            var obj = CreateText("Objective", hudRoot.transform, "", 19, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(0, 1), new Vector2(1020, 46), Color.white);
            obj.rectTransform.pivot = new Vector2(0, 1); obj.rectTransform.anchoredPosition = new Vector2(28, -22);

            var hpPips = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                var p = CreatePanel($"HP_{i}", hudRoot.transform, new Vector2(0, 1), new Vector2(0, 1), new Color(0.85f, 0.88f, 0.9f, 0.9f));
                p.GetComponent<RectTransform>().pivot = new Vector2(0, 1); p.GetComponent<RectTransform>().sizeDelta = new Vector2(44, 12); p.GetComponent<RectTransform>().anchoredPosition = new Vector2(28 + i * 52, -72);
                hpPips[i] = p.GetComponent<Image>();
            }

            var batTxt = CreateText("StatusTopRight", hudRoot.transform, "NAPAS 100%", 18, TextAnchor.MiddleRight, new Vector2(1, 1), new Vector2(1, 1), new Vector2(460, 28), new Color(0.82f, 0.94f, 1f));
            batTxt.rectTransform.pivot = new Vector2(1, 1); batTxt.rectTransform.anchoredPosition = new Vector2(-28, -22);
            var batBg = CreatePanel("BreathBg", hudRoot.transform, new Vector2(1, 1), new Vector2(1, 1), new Color(0.1f, 0.1f, 0.12f, 0.85f));
            batBg.GetComponent<RectTransform>().pivot = new Vector2(1, 1); batBg.GetComponent<RectTransform>().sizeDelta = new Vector2(240, 12); batBg.GetComponent<RectTransform>().anchoredPosition = new Vector2(-28, -54);
            var batFill = CreateFillBar("BreathFill", batBg.transform, new Color(0.75f, 0.9f, 1f));

            var stamBg = CreatePanel("StaminaBg", hudRoot.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Color(0.08f, 0.09f, 0.11f, 0.8f));
            stamBg.GetComponent<RectTransform>().sizeDelta = new Vector2(320, 10); stamBg.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 140);
            var stamGrp = stamBg.AddComponent<CanvasGroup>();
            var stamFill = CreateFillBar("StamFill", stamBg.transform, Color.white);

            var slotBgs = new Image[InventorySystem.MaxSlots];
            var slotTxts = new Text[InventorySystem.MaxSlots];
            for (int i = 0; i < InventorySystem.MaxSlots; i++)
            {
                var s = CreatePanel($"Slot_{i}", hudRoot.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Color(0.08f, 0.09f, 0.11f, 0.8f));
                s.GetComponent<RectTransform>().sizeDelta = new Vector2(78, 62); s.GetComponent<RectTransform>().anchoredPosition = new Vector2(-220 + i * 88, 76);
                slotBgs[i] = s.GetComponent<Image>();
                slotTxts[i] = CreateText($"SlotTxt_{i}", s.transform, $"{i + 1}\n-", 15, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Color.white);
            }

            var selTxt = CreateText("Selected", hudRoot.transform, "", 16, TextAnchor.MiddleCenter, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(540, 26), Color.white);
            selTxt.rectTransform.anchoredPosition = new Vector2(0, 120);
            var hintTxt = CreateText("Hints", hudRoot.transform, "", 14, TextAnchor.MiddleCenter, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(1180, 24), new Color(0.72f, 0.74f, 0.78f, 0.8f));
            hintTxt.rectTransform.anchoredPosition = new Vector2(0, 20);

            var toastGo = CreatePanel("Toast", hudRoot.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Color(0.04f, 0.04f, 0.06f, 0.85f));
            toastGo.GetComponent<RectTransform>().sizeDelta = new Vector2(880, 44); toastGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -90);
            var toastGrp = toastGo.AddComponent<CanvasGroup>();
            var toastTxt = CreateText("ToastTxt", toastGo.transform, "", 18, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, new Color(1f, 0.92f, 0.65f));
            var debugTxt = CreateText("Debug", hudRoot.transform, "", 15, TextAnchor.UpperRight, new Vector2(1, 1), new Vector2(1, 1), new Vector2(440, 90), new Color(0.45f, 1f, 0.6f));
            debugTxt.rectTransform.pivot = new Vector2(1, 1); debugTxt.rectTransform.anchoredPosition = new Vector2(-28, -90);

            cGo.AddComponent<HUDController>().Configure(hudRoot, cross.GetComponent<Image>(), prompt, obj, hintTxt, stamFill, stamGrp,
                batFill, batTxt, hpPips, inj, slotBgs, slotTxts, selTxt, toastTxt, toastGrp, debugTxt);

            // Subtitle + Hold Stitch Progress
            var subP = CreatePanel("SubtitleBanner", cGo.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Color(0.02f, 0.02f, 0.03f, 0.84f));
            subP.GetComponent<RectTransform>().sizeDelta = new Vector2(1100, 96); subP.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 205);
            var subGrp = subP.AddComponent<CanvasGroup>();
            var spk = CreateText("Speaker", subP.transform, "", 17, TextAnchor.UpperCenter, new Vector2(0, 1), new Vector2(1, 1), new Vector2(-30, 26), Color.cyan); spk.rectTransform.anchoredPosition = new Vector2(0, -18);
            var line = CreateText("Line", subP.transform, "", 20, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Vector2(-40, -24), Color.white); line.rectTransform.anchoredPosition = new Vector2(0, -8);
            var hRoot = CreatePanel("HoldRoot", cGo.transform, new Vector2(0.5f, 0.36f), new Vector2(0.5f, 0.36f), new Color(0.05f, 0.05f, 0.07f, 0.9f));
            hRoot.GetComponent<RectTransform>().sizeDelta = new Vector2(460, 34);
            var hFill = CreateFillBar("HoldFill", hRoot.transform, new Color(0.42f, 0.78f, 0.98f));
            var hLbl = CreateText("HoldLbl", hRoot.transform, "MENJAHIT...", 16, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Color.white);
            SubtitleUI subUI = cGo.AddComponent<SubtitleUI>();
            subUI.Configure(subGrp, spk, line, hRoot, hFill, hLbl);

            // Note Reader
            var nPanel = CreatePanel("NotePanel", cGo.transform, Vector2.zero, Vector2.one, new Color(0, 0, 0, 0.8f));
            var nCard = CreatePanel("NoteCard", nPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Color(0.11f, 0.1f, 0.09f, 0.97f));
            nCard.GetComponent<RectTransform>().sizeDelta = new Vector2(760, 600);
            var nt = CreateText("NT", nCard.transform, "", 28, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(1, 1), new Vector2(-64, 44), new Color(0.96f, 0.9f, 0.76f)); nt.rectTransform.anchoredPosition = new Vector2(0, -44);
            var na = CreateText("NA", nCard.transform, "", 18, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(1, 1), new Vector2(-64, 28), new Color(0.72f, 0.68f, 0.58f)); na.rectTransform.anchoredPosition = new Vector2(0, -86);
            var nb = CreateText("NB", nCard.transform, "", 20, TextAnchor.UpperLeft, Vector2.zero, Vector2.one, new Vector2(-64, -200), Color.white);
            var nh = CreateText("NH", nCard.transform, "", 16, TextAnchor.MiddleLeft, new Vector2(0, 0), new Vector2(0.65f, 0), new Vector2(-32, 36), Color.gray); nh.rectTransform.anchoredPosition = new Vector2(16, 36);
            var nc = CreateButton("NC", nCard.transform, "TUTUP", new Vector2(1, 0), new Vector2(-100, 38), new Vector2(140, 42));
            cGo.AddComponent<NoteReaderUI>().Configure(nPanel, nt, na, nb, nh, nc);

            // Menus
            var mainP = CreatePanel("MainMenuPanel", cGo.transform, Vector2.zero, Vector2.one, new Color(0.03f, 0.03f, 0.04f, 0.94f));
            CreateText("Title", mainP.transform, "JILID II: PARA PENGHUNI BAWAH LANTAI", 48, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.74f), new Vector2(0.5f, 0.74f), new Vector2(1200, 76), new Color(0.84f, 0.92f, 1f));
            CreateText("Sub", mainP.transform, "Survival-Empathy — Jahit Kembali Ketidaksempurnaan untuk Melihat Kebenaran", 21, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.66f), new Vector2(0.5f, 0.66f), new Vector2(1050, 36), new Color(0.72f, 0.78f, 0.86f));
            var cBtn = CreateButton("Cont", mainP.transform, "LANJUTKAN CHECKPOINT", new Vector2(0.5f, 0.52f), Vector2.zero, new Vector2(340, 52));
            var nBtn = CreateButton("New", mainP.transform, "MULAI JILID II", new Vector2(0.5f, 0.44f), Vector2.zero, new Vector2(340, 52));
            var sBtn = CreateButton("Set", mainP.transform, "PENGATURAN", new Vector2(0.5f, 0.36f), Vector2.zero, new Vector2(340, 52));
            var qBtn = CreateButton("Quit", mainP.transform, "KELUAR", new Vector2(0.5f, 0.28f), Vector2.zero, new Vector2(340, 52));
            var mainVer = CreateText("MVer", mainP.transform, $"{GameVersion.DisplayVersion}  ({GameVersion.StageLabel})", 16, TextAnchor.LowerRight, new Vector2(1, 0), new Vector2(1, 0), new Vector2(640, 32), new Color(0.6f, 0.62f, 0.66f));
            mainVer.rectTransform.pivot = new Vector2(1, 0); mainVer.rectTransform.anchoredPosition = new Vector2(-28, 20);

            var pauseP = CreatePanel("PausePanel", cGo.transform, Vector2.zero, Vector2.one, new Color(0.02f, 0.02f, 0.03f, 0.84f));
            CreateText("PT", pauseP.transform, "JEDA", 46, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.7f), new Vector2(0.5f, 0.7f), new Vector2(500, 64), Color.white);
            var resBtn = CreateButton("Res", pauseP.transform, "LANJUT", new Vector2(0.5f, 0.54f), Vector2.zero, new Vector2(300, 50));
            var pSetBtn = CreateButton("PSet", pauseP.transform, "PENGATURAN", new Vector2(0.5f, 0.46f), Vector2.zero, new Vector2(300, 50));
            var pRestBtn = CreateButton("PRest", pauseP.transform, "ULANGI JILID II", new Vector2(0.5f, 0.38f), Vector2.zero, new Vector2(300, 50));
            var pMainBtn = CreateButton("PMain", pauseP.transform, "MENU UTAMA", new Vector2(0.5f, 0.30f), Vector2.zero, new Vector2(300, 50));
            var pauseVer = CreateText("PVer", pauseP.transform, GameVersion.DisplayVersion, 16, TextAnchor.LowerRight, new Vector2(1, 0), new Vector2(1, 0), new Vector2(300, 32), new Color(0.6f, 0.62f, 0.66f));
            pauseVer.rectTransform.pivot = new Vector2(1, 0); pauseVer.rectTransform.anchoredPosition = new Vector2(-28, 20);

            TrilogyHubBuilder.AttachKeypadUI(cGo.transform);
            var setP = TrilogyHubBuilder.BuildFullSettingsPanel(cGo.transform, out Button backBtn, out Slider mSl, out Slider sfxSl, out Slider musSl, out Slider moSl, out Slider gpSl, out Toggle invT);

            var goP = CreatePanel("GameOverPanel", cGo.transform, Vector2.zero, Vector2.one, new Color(0.12f, 0.01f, 0.02f, 0.92f));
            CreateText("GOT", goP.transform, "TERSTERILISASI", 52, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.66f), new Vector2(0.5f, 0.66f), new Vector2(900, 76), new Color(0.95f, 0.22f, 0.22f));
            var retryBtn = CreateButton("Retry", goP.transform, "ULANGI CHECKPOINT TERAKHIR", new Vector2(0.5f, 0.46f), Vector2.zero, new Vector2(360, 54));
            var goMainBtn = CreateButton("GOMain", goP.transform, "MENU UTAMA", new Vector2(0.5f, 0.36f), Vector2.zero, new Vector2(360, 54));

            var vicP = CreatePanel("VictoryPanel", cGo.transform, Vector2.zero, Vector2.one, new Color(0.01f, 0.01f, 0.02f, 0.96f));
            CreateText("VT", vicP.transform, "JILID II SELESAI", 56, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.68f), new Vector2(0.5f, 0.68f), new Vector2(900, 76), new Color(0.84f, 0.92f, 1f));
            CreateText("VS", vicP.transform, "Retakan Realitas — Pilar marmer & lumpur hitam merembes ke ruang kelas.\nBersambung ke Jilid III: Rumah Tanpa Dinding...", 23, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.56f), new Vector2(0.5f, 0.56f), new Vector2(1020, 76), new Color(0.88f, 0.9f, 0.94f));
            var vNext = CreateButton("VNext", vicP.transform, "LANJUT KE JILID III", new Vector2(0.5f, 0.42f), Vector2.zero, new Vector2(360, 56));
            var vAgain = CreateButton("VA", vicP.transform, "MAIN ULANG JILID II", new Vector2(0.5f, 0.32f), Vector2.zero, new Vector2(360, 50));
            var vMain = CreateButton("VM", vicP.transform, "MENU UTAMA", new Vector2(0.5f, 0.22f), Vector2.zero, new Vector2(360, 50));

            var mm = cGo.AddComponent<MenuManager>();
            mm.ConfigurePanels(mainP, pauseP, setP, goP, vicP);
            mm.ConfigureMainButtons(cBtn, nBtn, sBtn, qBtn);
            mm.ConfigurePauseButtons(resBtn, pSetBtn, pRestBtn, pMainBtn);
            mm.ConfigureEndButtons(retryBtn, goMainBtn, vAgain, vMain, vNext);
            mm.ConfigureSettings(mSl, sfxSl, musSl, moSl, gpSl, invT, backBtn);
            mm.ConfigureVersionLabels(mainVer, pauseVer);
            return subUI;
        }

        // --- Helpers ---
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
            var g = new GameObject(name); g.transform.SetParent(p, false); g.transform.position = pos;
            var l = g.AddComponent<Light>(); l.type = LightType.Point; l.color = col; l.intensity = intensity; l.range = range; l.shadows = LightShadows.Soft;
            return l;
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

        private static Volume BuildPostProcessing(Transform p)
        {
            string path = SettingsPath + "/Jilid2VolumeProfile.asset";
            var prof = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path) ?? ScriptableObject.CreateInstance<VolumeProfile>();
            if (!AssetDatabase.Contains(prof)) AssetDatabase.CreateAsset(prof, path);
            if (!prof.TryGet(out Vignette v)) v = prof.Add<Vignette>(true); v.active = true; v.intensity.Override(0.38f);
            if (!prof.TryGet(out FilmGrain fg)) fg = prof.Add<FilmGrain>(true); fg.active = true; fg.intensity.Override(0.26f);
            if (!prof.TryGet(out ChromaticAberration ca)) ca = prof.Add<ChromaticAberration>(true); ca.active = true; ca.intensity.Override(0.06f);
            if (!prof.TryGet(out ColorAdjustments adj)) adj = prof.Add<ColorAdjustments>(true); adj.active = true; adj.saturation.Override(-70f); adj.postExposure.Override(-0.2f);
            EditorUtility.SetDirty(prof);
            var g = new GameObject("Jilid2_Volume"); g.transform.SetParent(p, false);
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
            list.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
#endif
