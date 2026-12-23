#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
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
using HorrorFramework.Story.Jilid3;
using HorrorFramework.UI;

namespace HorrorFramework.EditorTools
{
    /// <summary>
    /// 1-click Unity 6 URP Scene Builder for Jilid III: Rumah Tanpa Dinding (Trilogy Finale).
    /// Constructs seamless Dorm -> Faceless Campus -> Hospital Ward -> Behind-The-Throne Childhood Room ->
    /// Zero Point Final Mirror -> Kintsugi Wall Dissolve & Morning Hospital Reunion with all 3 Endings.
    /// </summary>
    public static class Jilid3HouseWithoutWallsBuilder
    {
        private const string BasePath = "Assets/HorrorFramework";
        private const string DataPath = BasePath + "/Data/Jilid3";
        private const string MaterialsPath = BasePath + "/Materials/Jilid3";
        private const string SettingsPath = BasePath + "/Settings";
        private const string ScenesPath = BasePath + "/Scenes";
        private const string SceneFile = ScenesPath + "/Jilid3_RumahTanpaDinding.unity";

        private static Font _uiFont;

        [MenuItem("Tools/Horror Game/Build Jilid III: Rumah Tanpa Dinding Scene", priority = 0)]
        public static void BuildJilid3Scene()
        {
            HorrorPrototypeBuilder.SyncProjectVersion();
            EnsureDirs();
            EnsureURP();
            _uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Font.CreateDynamicFontFromOSFont("Arial", 16);

            // Notes & Items
            var note1 = CreateNote("Note_J3_DormMsg", "j3_note_01", "Layar Ponsel yang Memutih", "Nara (20 Tahun)",
                "Pesan dari Ibu: \"Nara, akhir pekan ini pulang ya...\"\n\n" +
                "[Sebagian besar teks pada layar ponsel telah memudar menjadi kotak putih kosong. " +
                "Suara hujan di luar jendela kos terhenti mendadak tanpa gema.]");

            var note2 = CreateNote("Note_J3_HospitalChart", "j3_note_02", "Rekam Medis Bangsal Sunyi", "Perawat Jaga",
                "Pasien: Nara (20 Tahun)\n" +
                "Kondisi: Disosiasi katatonik berat. Mata terbuka menatap langit-langit, tidak merespons panggilan.\n" +
                "Catatan: Monitor detak jantung terus melambat setiap kali pasien kehilangan kontak dengan kenangan emosionalnya.");

            var note3 = CreateNote("Note_J3_Kintsugi", "j3_note_03", "Halaman Terakhir Buku Sketsa", "Nara",
                "Keramik yang pecah tidak pernah menjadi utuh kembali dengan membuang kepingannya...\n" +
                "maupun dengan menghancurkan cangkangnya.\n" +
                "Ia hanya utuh ketika retakannya disambung dengan emas, dan dinding-dinding penyekat di dalam kepala diruntuhkan.");

            var allNotes = new List<NoteData> { note1, note2, note3 };
            var allItems = new List<ItemData>();

            // Materials + Procedural PBR Albedo & Normal Maps
            Material dormWallMat = CreateMat("J3_DormWall", new Color(0.32f, 0.31f, 0.29f), 0.05f, 0.25f);
            Material woodMat = CreateMat("J3_Wood", new Color(0.28f, 0.21f, 0.16f), 0.05f, 0.3f);
            Material marbleMat = CreateMat("J3_WhiteMarble", new Color(0.92f, 0.94f, 0.96f), 0.15f, 0.72f);
            Material mudMat = CreateMat("J3_BlackMud", new Color(0.1f, 0.09f, 0.1f), 0.15f, 0.6f);
            HorrorPolishFactory.ApplyProceduralPBR(dormWallMat, ProceduralTextureStyle.MoldPlaster, new Vector2(4f, 1.5f));
            HorrorPolishFactory.ApplyProceduralPBR(woodMat, ProceduralTextureStyle.WoodPlanks, new Vector2(4f, 4f));
            HorrorPolishFactory.ApplyProceduralPBR(marbleMat, ProceduralTextureStyle.WhiteMarble, new Vector2(6f, 6f));
            HorrorPolishFactory.ApplyProceduralPBR(mudMat, ProceduralTextureStyle.WetMud, new Vector2(6f, 6f));
            Material hospitalMat = CreateMat("J3_Hospital", new Color(0.62f, 0.68f, 0.7f), 0.1f, 0.45f);
            Material rustDoorMat = CreateMat("J3_RustDoor", new Color(0.32f, 0.16f, 0.12f), 0.55f, 0.25f);
            Material whiteWaveMat = CreateMat("J3_WhiteWave", Color.white, 0f, 0.9f, Color.white * 3.8f);
            Material anchorGoldMat = CreateMat("J3_AnchorWarm", new Color(1f, 0.78f, 0.36f), 0.2f, 0.7f, new Color(1f, 0.72f, 0.28f) * 1.4f);
            Material kintsugiGoldMat = CreateMat("J3_KintsugiGold", new Color(1f, 0.84f, 0.26f), 0.7f, 0.9f, new Color(1f, 0.8f, 0.2f) * 3.2f);
            HorrorPolishFactory.ApplyKintsugiTexture(kintsugiGoldMat);
            Material mirrorMat = CreateMat("J3_FinalMirror", new Color(0.84f, 0.9f, 0.96f), 0.95f, 0.96f, new Color(0.6f, 0.72f, 0.85f) * 0.9f);
            Material ampasMat = CreateMat("J3_AmpasBurned", new Color(0.24f, 0.21f, 0.24f), 0.05f, 0.35f);
            Material aksaMat = CreateMat("J3_AksaPerfect", new Color(0.96f, 0.98f, 1f), 0.2f, 0.85f);
            Material childMat = CreateMat("J3_AksaChild", new Color(0.88f, 0.78f, 0.66f), 0f, 0.35f);
            Material morningMat = CreateMat("J3_MorningSun", new Color(0.96f, 0.92f, 0.82f), 0f, 0.3f);
            Material noteMat = CreateMat("J3_Note", new Color(0.92f, 0.88f, 0.76f), 0f, 0.2f);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.14f, 0.15f, 0.17f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.12f, 0.13f, 0.16f);
            RenderSettings.fogDensity = 0.024f;

            GameObject worldRoot = new GameObject("Jilid3_SeamlessWorld");
            var dissolveWalls = new List<GameObject>();
            var goldCracks = new List<GameObject>();

            // --- PROLOGUE: DORM ROOM (Z = -8..2) ---
            GameObject dormDoor = BuildDormRoom(worldRoot.transform, dormWallMat, woodMat, noteMat, note1);

            // --- BABAK 1: FACELESS CAMPUS CORRIDOR (Z = 2..36) ---
            GameObject campusDoor = BuildFacelessCampus(worldRoot.transform, marbleMat, mudMat, whiteWaveMat, anchorGoldMat, ampasMat);

            // --- BABAK 2: HOSPITAL WARD & RISING MUD (Z = 36..56) ---
            GameObject hospDoor = BuildHospitalWard(worldRoot.transform, hospitalMat, mudMat, ampasMat, noteMat, note2);

            // --- BABAK 3: DYING CATHEDRAL & BEHIND THE THRONE (Z = 56..78) ---
            GameObject bossDoor = BuildBehindTheThrone(worldRoot.transform, marbleMat, rustDoorMat, woodMat, childMat, noteMat, note3);

            // --- BABAK 4: ZERO POINT FINAL MIRROR & KINTSUGI (Z = 78..104) ---
            BuildZeroPointBossArena(worldRoot.transform, marbleMat, mudMat, mirrorMat, aksaMat, childMat, ampasMat, kintsugiGoldMat, dissolveWalls, goldCracks);

            // --- TRUE ENDING EPILOGUE: SUNLIT MORNING HOSPITAL WARD (X = 45, Z = 0) ---
            Transform morningSpawn = BuildMorningReunionRoom(worldRoot.transform, morningMat, woodMat);

            HorrorPolishFactory.MarkHierarchyStaticForGI(worldRoot);
            HorrorPolishFactory.CreateDustMotes(worldRoot.transform, new Vector3(0, 2.5f, 45f), new Vector3(22, 4.5f, 92), new Color(1f, 0.96f, 0.85f, 0.32f), 200);
            HorrorPolishFactory.CreateReverbZone(worldRoot.transform, "Reverb_CampusHospital", new Vector3(0, 2f, 30f), 16f, 36f, AudioReverbPreset.Hallway);
            HorrorPolishFactory.CreateReverbZone(worldRoot.transform, "Reverb_ZeroPoint", new Vector3(0, 4f, 90f), 14f, 28f, AudioReverbPreset.Auditorium);
            HorrorPolishFactory.CreateReflectionProbe(worldRoot.transform, "Probe_ZeroPoint", new Vector3(0, 4f, 91f), new Vector3(26, 12, 28));
            NavMeshSurface nav = worldRoot.AddComponent<NavMeshSurface>();
            nav.collectObjects = CollectObjects.Children;
            nav.BuildNavMesh();

            // Player (Nara age 20 — starts in Dorm Room)
            PlayerContext player = BuildPlayer(new Vector3(0f, 0.08f, -5.5f), allItems, allNotes);

            // Systems & UI
            GameObject sysRoot = new GameObject("GameSystems");
            Volume ppVol = BuildPostProcessing(sysRoot.transform);
            HorrorAtmosphereController atmos = sysRoot.AddComponent<HorrorAtmosphereController>();
            atmos.Configure(ppVol, null, player);
            HorrorAudioManager audioMgr = sysRoot.AddComponent<HorrorAudioManager>();
            HorrorPolishFactory.AutoAssignWavAudioLibrary(audioMgr);
            sysRoot.AddComponent<GameManager>();

            SubtitleUI subUI = BuildJilid3UI();
            Jilid3StateManager j3Mgr = sysRoot.AddComponent<Jilid3StateManager>();
            j3Mgr.Configure(player, subUI, dormDoor, campusDoor, hospDoor, bossDoor, dissolveWalls, goldCracks, morningSpawn);

            SceneOptimizationTool.OptimizeActiveScene(bakeOcclusion: false);
            EditorSceneManager.SaveScene(scene, SceneFile);
            if (SceneOptimizationTool.BakeOcclusionForSavedScene()) EditorSceneManager.SaveScene(scene, SceneFile);
            AddSceneToBuildSettings(SceneFile);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[Jilid3HouseWithoutWallsBuilder] Scene built at " + SceneFile);
            EditorUtility.DisplayDialog(
                "Jilid III: Rumah Tanpa Dinding Siap!",
                "Scene 'Jilid3_RumahTanpaDinding.unity' (v" + GameVersion.SemanticVersion + ") telah dibangun!\n\n" +
                "Penutup Trilogi Lengkap yang Bisa Dimainkan:\n" +
                "• Prolog: Kamar Kos (Usia 20) — Telepon Ibu meledak jadi Prosedur Putih\n" +
                "• Babak 1: Lorong Kampus Tanpa Wajah — Gelombang Putih (Meta-UI Erasure) & 3 Jangkar Ingatan\n" +
                "• Babak 2: Bangsal Rumah Sakit — Monitor ECG & Terjang Pasang Lumpur untuk Memeluk Ampas\n" +
                "• Babak 3: Ruang di Balik Takhta — Twist Asal-Usul Inti Aksa (Anak 10 Tahun di Lemari)\n" +
                "• Babak 4: Cermin Terakhir — Jangan Serang Aksa, Hancurkan Cermin & Pilih 1 dari 3 Ending:\n" +
                "  (Putih / Hitam / True Ending: Retakan Emas — Dinding Meluruh ke Langit Terbuka!)\n\n" +
                "Tekan PLAY untuk memainkan Jilid III!",
                "Mulai Main!");
        }

        private static GameObject BuildDormRoom(Transform parent, Material wallMat, Material woodMat, Material noteMat, NoteData note1)
        {
            GameObject d = new GameObject("Prologue_DormRoom");
            d.transform.SetParent(parent, false);
            CreateBox("Dorm_Floor", d.transform, new Vector3(0, -0.25f, -3), new Vector3(8.4f, 0.5f, 10.4f), woodMat);
            CreateBox("Dorm_Ceil", d.transform, new Vector3(0, 3.6f, -3), new Vector3(8.4f, 0.4f, 10.4f), wallMat);
            CreateBox("Dorm_WallS", d.transform, new Vector3(0, 1.7f, -8), new Vector3(8.4f, 3.6f, 0.4f), wallMat);
            CreateBox("Dorm_WallW", d.transform, new Vector3(-4, 1.7f, -3), new Vector3(0.4f, 3.6f, 10.4f), wallMat);
            CreateBox("Dorm_WallE", d.transform, new Vector3(4, 1.7f, -3), new Vector3(0.4f, 3.6f, 10.4f), wallMat);
            CreateBox("Dorm_Desk", d.transform, new Vector3(-2.6f, 0.45f, -3.5f), new Vector3(1.8f, 0.9f, 1.0f), woodMat);
            CreateLight("Dorm_Lamp", d.transform, new Vector3(-2.4f, 2.2f, -3.5f), new Color(1f, 0.88f, 0.68f), 1.8f, 9f);

            // Sculpted Vintage Dorm Phone (.obj) on desk
            GameObject phone = new GameObject("Dorm_RingingPhone");
            phone.transform.SetParent(d.transform, false);
            phone.transform.position = new Vector3(-2.5f, 0.90f, -3.4f);
            HorrorPolishFactory.InstantiateModel("SM_VintagePhone.obj", "PhoneModel", phone.transform, Vector3.zero, Quaternion.Euler(0, 22f, 0), Vector3.one * 1.2f, CreateMat("J3_PhoneWhite", Color.white, 0.1f, 0.8f, Color.white * 1.1f));
            var sc = phone.AddComponent<SphereCollider>(); sc.isTrigger = true; sc.radius = 1.6f;
            phone.AddComponent<DormPhoneInteractable>();

            CreateWorldNote("Note_J3_1", d.transform, new Vector3(-2.0f, 0.93f, -3.5f), noteMat, note1);

            // Dorm bathroom door that opens straight onto Faceless Campus ruins
            GameObject door = CreateBox("DormToCampusDoor", d.transform, new Vector3(0, 1.7f, 2f), new Vector3(8.2f, 3.6f, 0.4f), wallMat);
            door.isStatic = false;
            return door;
        }

        private static GameObject BuildFacelessCampus(Transform parent, Material marbleMat, Material mudMat, Material waveMat, Material goldMat, Material ampasMat)
        {
            GameObject c = new GameObject("Act1_FacelessCampus");
            c.transform.SetParent(parent, false);
            CreateBox("Campus_Floor", c.transform, new Vector3(0, -0.25f, 19), new Vector3(16.4f, 0.5f, 34.4f), marbleMat);
            CreateBox("Campus_Ceil", c.transform, new Vector3(0, 4.8f, 19), new Vector3(16.4f, 0.4f, 34.4f), marbleMat);
            CreateBox("Campus_WallW", c.transform, new Vector3(-8, 2.3f, 19), new Vector3(0.4f, 4.8f, 34.4f), marbleMat);
            CreateBox("Campus_WallE", c.transform, new Vector3(8, 2.3f, 19), new Vector3(0.4f, 4.8f, 34.4f), marbleMat);

            // Overlapping surreal pillars & mud patches
            CreateBox("Campus_MudPatch1", c.transform, new Vector3(-3.5f, 0.04f, 10), new Vector3(5f, 0.08f, 6f), mudMat);
            CreateBox("Campus_MudPatch2", c.transform, new Vector3(3.5f, 0.04f, 24), new Vector3(5.5f, 0.08f, 7f), mudMat);

            // Faceless student mannequins (.obj)
            Vector3[] stuCoords = { new Vector3(-5.2f, 0, 8), new Vector3(5.4f, 0, 15), new Vector3(-5.0f, 0, 23), new Vector3(4.8f, 0, 30) };
            for (int i = 0; i < stuCoords.Length; i++)
            {
                HorrorPolishFactory.InstantiateModel("SM_Overseer_Mannequin.obj", $"FacelessStudent_{i + 1}", c.transform, stuCoords[i], Quaternion.Euler(0, i % 2 == 0 ? 90f : -90f, 0), Vector3.one * 0.95f, marbleMat);
            }

            // Shrunken burned Ampas (.obj) clutching warm memory photos
            GameObject smallAmpas = HorrorPolishFactory.InstantiateModel("SM_Ampas_Body.obj", "Ampas_ShrunkenGuardian", c.transform, new Vector3(2.8f, 0f, 7.5f), Quaternion.Euler(0, -145f, 0), Vector3.one * 0.65f, ampasMat);
            smallAmpas.AddComponent<ProceduralCharacterAnimator>().Configure(CharacterMotionStyle.AmpasShamble, smallAmpas.transform);

            // 3 Memory Anchors
            CreateMemoryAnchor("Anchor_SuaraIbu", c.transform, new Vector3(-4.5f, 0.95f, 12f), "Suara Ibu",
                "\"Ibu di sini, Nak... kalau capek, istirahatlah di rumah.\"", new Material(goldMat));
            CreateMemoryAnchor("Anchor_BukuSketsa", c.transform, new Vector3(4.5f, 0.95f, 20f), "Buku Sketsa Masa Kecil",
                "(Bau krayon hangat — gambar sebuah rumah warna-warni yang dulu kau buat sebelum umur sepuluh tahun.)", new Material(goldMat));
            CreateMemoryAnchor("Anchor_KopiPagi", c.transform, new Vector3(-4.2f, 0.95f, 29f), "Hangat Kopi Pagi",
                "(Uap hangat di cangkir pagi hari — bukti kecil bahwa hidup masih layak dirasakan.)", new Material(goldMat));

            // Periodic White Erasure Wave sweeping down the hall
            GameObject wave = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wave.name = "GelombangPutih_Wave";
            wave.transform.SetParent(c.transform, false);
            wave.transform.position = new Vector3(0, 2.3f, 34f);
            wave.transform.localScale = new Vector3(15.2f, 4.4f, 0.45f);
            Object.DestroyImmediate(wave.GetComponent<Collider>());
            wave.GetComponent<Renderer>().sharedMaterial = waveMat;
            wave.AddComponent<WhiteWaveHazard>().Configure(34f, 4f, 4.2f);

            CreateLight("Campus_L1", c.transform, new Vector3(0, 4.1f, 10), Color.white, 2.4f, 16f);
            CreateLight("Campus_L2", c.transform, new Vector3(0, 4.1f, 24), Color.white, 2.6f, 16f);

            GameObject door = CreateBox("CampusToHospitalDoor", c.transform, new Vector3(0, 2.3f, 36f), new Vector3(16f, 4.6f, 0.4f), marbleMat);
            door.isStatic = false;
            return door;
        }

        private static GameObject BuildHospitalWard(Transform parent, Material hospMat, Material mudMat, Material ampasMat, Material noteMat, NoteData note2)
        {
            GameObject h = new GameObject("Act2_HospitalWard");
            h.transform.SetParent(parent, false);
            CreateBox("Hosp_Floor", h.transform, new Vector3(0, -0.25f, 46), new Vector3(20.4f, 0.5f, 20.4f), hospMat);
            CreateBox("Hosp_Ceil", h.transform, new Vector3(0, 4.2f, 46), new Vector3(20.4f, 0.4f, 20.4f), hospMat);
            CreateBox("Hosp_WallW", h.transform, new Vector3(-10, 2.0f, 46), new Vector3(0.4f, 4.2f, 20.4f), hospMat);
            CreateBox("Hosp_WallE", h.transform, new Vector3(10, 2.0f, 46), new Vector3(0.4f, 4.2f, 20.4f), hospMat);

            // Sculpted Hospital Bed (.obj) + Catatonic Nara
            HorrorPolishFactory.InstantiateModel("SM_HospitalBed.obj", "Hospital_Bed", h.transform, new Vector3(-4.5f, 0f, 46), Quaternion.identity, Vector3.one * 1.15f, hospMat, stripColliders: false, markStatic: true);
            CreateWorldNote("Note_J3_2", h.transform, new Vector3(-4.5f, 0.96f, 44.8f), noteMat, note2);

            // Rising Black Mud Plane
            GameObject mud = CreateBox("RisingBlackMud", h.transform, new Vector3(0, -0.2f, 46), new Vector3(19.2f, 0.25f, 19.2f), mudMat);
            mud.isStatic = false;
            Object.DestroyImmediate(mud.GetComponent<Collider>());

            // Panicking Ampas (.obj) in center of swirling mud (Embrace to calm!)
            GameObject ampas = new GameObject("Ampas_HospitalPanic");
            ampas.transform.SetParent(h.transform, false);
            ampas.transform.position = new Vector3(1.2f, 0f, 46.5f);
            ampas.transform.rotation = Quaternion.Euler(0, 180f, 0);
            GameObject ampasMesh = HorrorPolishFactory.InstantiateModel("SM_Ampas_Body.obj", "AmpasPanicModel", ampas.transform, Vector3.zero, Quaternion.identity, Vector3.one, ampasMat);
            HorrorPolishFactory.InstantiateModel("SM_Ampas_Arm.obj", "ArmL", ampasMesh.transform, new Vector3(-0.48f, 1.65f, 0.1f), Quaternion.Euler(22f, 15f, 0f), Vector3.one, ampasMat);
            HorrorPolishFactory.InstantiateModel("SM_Ampas_Arm.obj", "ArmR", ampasMesh.transform, new Vector3(0.48f, 1.65f, 0.1f), Quaternion.Euler(22f, -15f, 0f), Vector3.one, ampasMat);
            var sc = ampas.AddComponent<SphereCollider>(); sc.isTrigger = true; sc.center = new Vector3(0, 1.1f, 0); sc.radius = 2.0f;
            ampas.AddComponent<HospitalMudCalmInteractable>().Configure(mud.transform, 9.5f);
            ampas.AddComponent<ProceduralCharacterAnimator>().Configure(CharacterMotionStyle.AmpasShamble, ampasMesh.transform);

            // Zone trigger entering Hospital Ward
            var trig = new GameObject("Trigger_EnterHospital");
            trig.transform.SetParent(h.transform, false);
            trig.transform.position = new Vector3(0, 1.5f, 38.2f);
            var bc = trig.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.size = new Vector3(14f, 3f, 2.5f);
            trig.AddComponent<Jilid3ActZoneTrigger>().Configure(Jilid3Act.Act2_HospitalWard);

            // Nurse Station Keypad PIN Puzzle (PIN: 2010 — Nara age 20 & 10!)
            GameObject nurseLocker = CreateBox("NurseCabinetDoor", h.transform, new Vector3(8.4f, 1.3f, 46f), new Vector3(0.25f, 2.4f, 1.8f), hospMat);
            nurseLocker.isStatic = false;
            GameObject nurseKp = CreateBox("Keypad_NurseStation", h.transform, new Vector3(8.15f, 1.35f, 44.8f), new Vector3(0.12f, 0.42f, 0.32f), hospMat);
            nurseKp.isStatic = false;
            GameObject nurseLed = GameObject.CreatePrimitive(PrimitiveType.Sphere); nurseLed.transform.SetParent(nurseKp.transform, false); nurseLed.transform.localPosition = new Vector3(-0.6f, 0.35f, 0); nurseLed.transform.localScale = Vector3.one * 0.25f;
            nurseKp.AddComponent<KeypadLockInteractable>().Configure("Lemari Arsip Perawat (Usia 20 & 10)", "2010", null, nurseLocker, nurseLed.GetComponent<Renderer>());

            CreateLight("Hosp_DimBlue", h.transform, new Vector3(0, 3.6f, 46), new Color(0.55f, 0.72f, 0.85f), 1.6f, 15f);

            GameObject door = CreateBox("HospitalToCathedralDoor", h.transform, new Vector3(0, 2.0f, 56f), new Vector3(20f, 4.2f, 0.4f), hospMat);
            door.isStatic = false;
            return door;
        }

        private static GameObject BuildBehindTheThrone(Transform parent, Material marbleMat, Material rustMat, Material woodMat, Material childMat, Material noteMat, NoteData note3)
        {
            GameObject t = new GameObject("Act3_BehindTheThrone");
            t.transform.SetParent(parent, false);
            CreateBox("Throne_Floor", t.transform, new Vector3(0, -0.25f, 67), new Vector3(20.4f, 0.5f, 22.4f), marbleMat);

            var shells = new List<GameObject>();
            shells.Add(CreateBox("Throne_MarbleWallW", t.transform, new Vector3(-10, 3.5f, 67), new Vector3(0.5f, 7f, 22.4f), marbleMat));
            shells.Add(CreateBox("Throne_MarbleWallE", t.transform, new Vector3(10, 3.5f, 67), new Vector3(0.5f, 7f, 22.4f), marbleMat));
            shells.Add(CreateBox("Throne_EmptySeat", t.transform, new Vector3(0, 1.1f, 64f), new Vector3(2.2f, 2.2f, 1.8f), marbleMat));

            // Frozen cracked Overseers
            CreateBox("FrozenOverseer_L", t.transform, new Vector3(-4.5f, 1.0f, 62f), new Vector3(0.6f, 2.0f, 0.5f), marbleMat);
            CreateBox("FrozenOverseer_R", t.transform, new Vector3(4.5f, 1.0f, 62f), new Vector3(0.6f, 2.0f, 0.5f), marbleMat);

            // Revealed 10-year-old bedroom corner & trembling child Aksa inside closet!
            GameObject childRoom = new GameObject("ChildhoodBedroom_Reveal");
            childRoom.transform.SetParent(t.transform, false);
            CreateBox("ChildCloset_Back", childRoom.transform, new Vector3(0, 1.2f, 74.5f), new Vector3(2.6f, 2.4f, 0.2f), woodMat);
            CreateBox("ChildCloset_L", childRoom.transform, new Vector3(-1.3f, 1.2f, 73.5f), new Vector3(0.2f, 2.4f, 2.0f), woodMat);
            CreateBox("ChildCloset_R", childRoom.transform, new Vector3(1.3f, 1.2f, 73.5f), new Vector3(0.2f, 2.4f, 2.0f), woodMat);
            GameObject childAksa = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            childAksa.name = "AksaCore_10YearOldChild";
            childAksa.transform.SetParent(childRoom.transform, false);
            childAksa.transform.position = new Vector3(0f, 0.55f, 73.6f);
            childAksa.transform.localScale = new Vector3(0.65f, 0.85f, 0.65f);
            childAksa.GetComponent<Renderer>().sharedMaterial = childMat;
            CreateLight("ChildRoom_Warm", childRoom.transform, new Vector3(0, 2.4f, 72.5f), new Color(1f, 0.85f, 0.62f), 2.2f, 10f);

            // Small Rusted Forbidden Door behind throne
            GameObject rustDoor = CreateBox("RustedForbiddenDoor", t.transform, new Vector3(0, 1.4f, 70f), new Vector3(2.2f, 2.8f, 0.3f), rustMat);
            rustDoor.isStatic = false;
            var bc = rustDoor.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.size = new Vector3(1.5f, 1.2f, 8f);
            rustDoor.AddComponent<ThroneSecretDoorInteractable>().Configure(shells, childRoom);

            CreateWorldNote("Note_J3_3", t.transform, new Vector3(2.5f, 0.08f, 64f), noteMat, note3);
            CreateLight("Throne_Light", t.transform, new Vector3(0, 5.5f, 64), Color.white, 3.0f, 18f);

            GameObject bossDoor = CreateBox("ThroneToFinalBossDoor", t.transform, new Vector3(0, 3.5f, 78f), new Vector3(20f, 7f, 0.4f), marbleMat);
            bossDoor.isStatic = false;
            return bossDoor;
        }

        private static void BuildZeroPointBossArena(Transform parent, Material marbleMat, Material mudMat, Material mirrorMat,
            Material aksaMat, Material childMat, Material ampasMat, Material goldMat,
            List<GameObject> dissolveWalls, List<GameObject> goldCracks)
        {
            GameObject a = new GameObject("Act4_ZeroPointFinalArena");
            a.transform.SetParent(parent, false);

            // Half white marble / half dark mud floor (remains as open ground in Rumah Tanpa Dinding!)
            CreateBox("Arena_Floor_White", a.transform, new Vector3(-6, -0.25f, 91), new Vector3(12f, 0.5f, 26f), marbleMat);
            CreateBox("Arena_Floor_Mud", a.transform, new Vector3(6, -0.25f, 91), new Vector3(12f, 0.5f, 26f), mudMat);

            // Walls & Ceiling that DISSOLVE away in the True Ending (Rumah Tanpa Dinding)!
            dissolveWalls.Add(CreateBox("Arena_WallW", a.transform, new Vector3(-12, 4.5f, 91), new Vector3(0.5f, 9f, 26.5f), marbleMat));
            dissolveWalls.Add(CreateBox("Arena_WallE", a.transform, new Vector3(12, 4.5f, 91), new Vector3(0.5f, 9f, 26.5f), mudMat));
            dissolveWalls.Add(CreateBox("Arena_WallN", a.transform, new Vector3(0, 4.5f, 104), new Vector3(24.5f, 9f, 0.5f), marbleMat));
            dissolveWalls.Add(CreateBox("Arena_Ceiling", a.transform, new Vector3(0, 9.2f, 91), new Vector3(24.5f, 0.5f, 26.5f), marbleMat));

            // Glowing Kintsugi Golden Crack Lines across the ground (activated on True Ending!)
            for (int i = -2; i <= 2; i++)
            {
                GameObject crack = CreateBox($"KintsugiCrack_{i + 3}", a.transform, new Vector3(i * 3.5f, 0.03f, 91), new Vector3(0.16f, 0.04f, 24f), goldMat);
                crack.transform.rotation = Quaternion.Euler(0, i * 11f, 0);
                Object.DestroyImmediate(crack.GetComponent<Collider>());
                goldCracks.Add(crack);
            }

            // Perfect Porcelain Aksa (.obj) Boss Target (Phase 1 lesson: attacking backfires!)
            GameObject aksaRoot = new GameObject("Aksa_FinalBoss");
            aksaRoot.transform.SetParent(a.transform, false);
            aksaRoot.transform.position = new Vector3(-1.8f, 0, 91.5f);
            aksaRoot.transform.rotation = Quaternion.Euler(0, 180f, 0);
            GameObject shell = HorrorPolishFactory.InstantiateModel("SM_Aksa_Porcelain.obj", "AksaPorcelainShell", aksaRoot.transform, Vector3.zero, Quaternion.identity, Vector3.one * 1.25f, aksaMat);
            GameObject childInside = HorrorPolishFactory.InstantiateModel("SM_WetClothDoll.obj", "AksaChildCore", aksaRoot.transform, new Vector3(0, 0f, 0.2f), Quaternion.identity, Vector3.one * 0.78f, childMat);
            var aksaCol = aksaRoot.AddComponent<BoxCollider>(); aksaCol.isTrigger = true; aksaCol.center = new Vector3(0, 1.3f, 0); aksaCol.size = new Vector3(1.6f, 2.6f, 1.6f);
            FinalAksaBossTarget aksaBoss = aksaRoot.AddComponent<FinalAksaBossTarget>();
            aksaBoss.Configure(shell.transform, childInside);

            // Burned Ampas (.obj) crawling up on Phase 3
            GameObject burnedAmpas = HorrorPolishFactory.InstantiateModel("SM_Ampas_Body.obj", "Ampas_FinalPhase3", a.transform, new Vector3(2.2f, 0f, 91.5f), Quaternion.Euler(0, 180f, 0), Vector3.one * 0.78f, ampasMat);

            // Giant Final Ornate Mirror (.obj) + Crack Decal (Phase 2: Shatter to break the cycle!)
            GameObject mirror = new GameObject("CerminTerakhir_GiantMirror");
            mirror.transform.SetParent(a.transform, false);
            mirror.transform.position = new Vector3(0, 0f, 98.5f);
            HorrorPolishFactory.InstantiateModel("SM_OrnateMirror.obj", "FinalMirrorModel", mirror.transform, Vector3.zero, Quaternion.Euler(0, 180f, 0), new Vector3(3.8f, 2.5f, 1.4f), mirrorMat);
            HorrorPolishFactory.CreateAlphaDecal(mirror.transform, "T_PorcelainCrack_Decal.png", new Vector3(0, 2.8f, 98.1f), Quaternion.Euler(0, 180f, 0), new Vector3(3.6f, 3.6f, 1f));
            var mCol = mirror.AddComponent<BoxCollider>(); mCol.isTrigger = true; mCol.center = new Vector3(0, 2.6f, -0.5f); mCol.size = new Vector3(6.8f, 5.2f, 2.5f);
            mirror.AddComponent<FinalMirrorBossTarget>().Configure(aksaBoss, burnedAmpas);

            CreateLight("Arena_Light", a.transform, new Vector3(0, 7.5f, 93), Color.white, 4.2f, 24f);
        }

        private static Transform BuildMorningReunionRoom(Transform parent, Material sunMat, Material woodMat)
        {
            GameObject m = new GameObject("TrueEnding_MorningHospital");
            m.transform.SetParent(parent, false);
            Vector3 c = new Vector3(45f, 0, 0);
            CreateBox("Morn_Floor", m.transform, c + new Vector3(0, -0.25f, 0), new Vector3(10, 0.5f, 10), sunMat);
            CreateBox("Morn_WallN", m.transform, c + new Vector3(0, 1.8f, 5), new Vector3(10, 3.8f, 0.4f), sunMat);
            CreateBox("Morn_Bed", m.transform, c + new Vector3(0, 0.4f, 1.5f), new Vector3(1.8f, 0.8f, 2.8f), woodMat);
            CreateLight("Morn_Sunlight", m.transform, c + new Vector3(0, 3.5f, 0), new Color(1f, 0.92f, 0.74f), 3.6f, 18f);

            var spawn = new GameObject("MorningHospitalSpawn");
            spawn.transform.position = c + new Vector3(0, 0.1f, -2.5f);
            return spawn.transform;
        }

        private static void CreateMemoryAnchor(string name, Transform p, Vector3 pos, string title, string whisper, Material mat)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = name; g.transform.SetParent(p, false); g.transform.position = pos; g.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
            g.GetComponent<Renderer>().sharedMaterial = mat;
            var sc = g.AddComponent<SphereCollider>(); sc.isTrigger = true; sc.radius = 1.9f;
            g.AddComponent<MemoryAnchorInteractable>().Configure(title, whisper, g.GetComponent<Renderer>());
        }

        private static PlayerContext BuildPlayer(Vector3 spawnPos, List<ItemData> items, List<NoteData> notes)
        {
            var go = new GameObject("Player_Nara20");
            go.tag = "Player"; go.transform.position = spawnPos;
            var cc = go.AddComponent<CharacterController>(); cc.height = 1.8f; cc.radius = 0.35f; cc.center = new Vector3(0, 0.9f, 0);

            var camGo = new GameObject("Main Camera"); camGo.tag = "MainCamera";
            camGo.transform.SetParent(go.transform, false); camGo.transform.localPosition = new Vector3(0, 1.55f, 0);
            var cam = camGo.AddComponent<Camera>(); cam.nearClipPlane = 0.08f; cam.farClipPlane = 120f; cam.fieldOfView = 68f;
            cam.backgroundColor = new Color(0.06f, 0.07f, 0.09f); cam.clearFlags = CameraClearFlags.SolidColor;
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
            HorrorPolishFactory.AttachPlayerAudioAndViewmodel(cam);

            var lGo = new GameObject("Flashlight"); lGo.transform.SetParent(camGo.transform, false); lGo.transform.localPosition = new Vector3(0.18f, -0.14f, 0.25f);
            var spot = lGo.AddComponent<Light>(); spot.type = LightType.Spot; spot.range = 22f; spot.spotAngle = 54f; spot.intensity = 3.2f; spot.shadows = LightShadows.Soft;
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

        private static SubtitleUI BuildJilid3UI()
        {
            var es = new GameObject("EventSystem"); es.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
            var cGo = new GameObject("Jilid3_UICanvas");
            var canvas = cGo.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var sc = cGo.AddComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1920, 1080); sc.matchWidthOrHeight = 0.5f;
            cGo.AddComponent<GraphicRaycaster>();

            var hudRoot = CreatePanel("HUD_Root", cGo.transform, Vector2.zero, Vector2.one, new Color(0, 0, 0, 0));
            var inj = CreatePanel("InjuryOverlay", hudRoot.transform, Vector2.zero, Vector2.one, new Color(0.55f, 0, 0, 0)).GetComponent<Image>(); inj.raycastTarget = false;
            var cross = CreatePanel("Crosshair", hudRoot.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Color(1, 1, 1, 0.7f));
            cross.GetComponent<RectTransform>().sizeDelta = new Vector2(8, 8); cross.GetComponent<Image>().raycastTarget = false;

            var prompt = CreateText("Prompt", hudRoot.transform, "", 22, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.43f), new Vector2(0.5f, 0.43f), new Vector2(960, 44), new Color(1f, 0.94f, 0.72f));
            var obj = CreateText("Objective", hudRoot.transform, "", 19, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(0, 1), new Vector2(1080, 46), Color.white);
            obj.rectTransform.pivot = new Vector2(0, 1); obj.rectTransform.anchoredPosition = new Vector2(28, -22);

            var hpPips = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                var p = CreatePanel($"HP_{i}", hudRoot.transform, new Vector2(0, 1), new Vector2(0, 1), new Color(0.85f, 0.88f, 0.9f, 0.9f));
                p.GetComponent<RectTransform>().pivot = new Vector2(0, 1); p.GetComponent<RectTransform>().sizeDelta = new Vector2(44, 12); p.GetComponent<RectTransform>().anchoredPosition = new Vector2(28 + i * 52, -72);
                hpPips[i] = p.GetComponent<Image>();
            }

            var batTxt = CreateText("BatteryTxt", hudRoot.transform, "LIGHT ON 100%", 18, TextAnchor.MiddleRight, new Vector2(1, 1), new Vector2(1, 1), new Vector2(300, 28), Color.white);
            batTxt.rectTransform.pivot = new Vector2(1, 1); batTxt.rectTransform.anchoredPosition = new Vector2(-28, -22);
            var batBg = CreatePanel("BatBg", hudRoot.transform, new Vector2(1, 1), new Vector2(1, 1), new Color(0.1f, 0.1f, 0.12f, 0.85f));
            batBg.GetComponent<RectTransform>().pivot = new Vector2(1, 1); batBg.GetComponent<RectTransform>().sizeDelta = new Vector2(210, 12); batBg.GetComponent<RectTransform>().anchoredPosition = new Vector2(-28, -54);
            var batFill = CreateFillBar("BatFill", batBg.transform, new Color(1f, 0.9f, 0.55f));

            var stamBg = CreatePanel("StamBg", hudRoot.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Color(0.08f, 0.09f, 0.11f, 0.8f));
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
            var hintTxt = CreateText("Hints", hudRoot.transform, "", 14, TextAnchor.MiddleCenter, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(1180, 24), new Color(0.74f, 0.76f, 0.8f, 0.85f));
            hintTxt.rectTransform.anchoredPosition = new Vector2(0, 20);

            var toastGo = CreatePanel("Toast", hudRoot.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Color(0.04f, 0.04f, 0.06f, 0.85f));
            toastGo.GetComponent<RectTransform>().sizeDelta = new Vector2(880, 44); toastGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -90);
            var toastGrp = toastGo.AddComponent<CanvasGroup>();
            var toastTxt = CreateText("ToastTxt", toastGo.transform, "", 18, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, new Color(1f, 0.9f, 0.55f));
            var debugTxt = CreateText("Debug", hudRoot.transform, "", 15, TextAnchor.UpperRight, new Vector2(1, 1), new Vector2(1, 1), new Vector2(440, 90), new Color(0.45f, 1f, 0.6f));
            debugTxt.rectTransform.pivot = new Vector2(1, 1); debugTxt.rectTransform.anchoredPosition = new Vector2(-28, -90);

            cGo.AddComponent<HUDController>().Configure(hudRoot, cross.GetComponent<Image>(), prompt, obj, hintTxt, stamFill, stamGrp,
                batFill, batTxt, hpPips, inj, slotBgs, slotTxts, selTxt, toastTxt, toastGrp, debugTxt);

            // Subtitle + Hold Bar
            var subP = CreatePanel("SubtitleBanner", cGo.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Color(0.02f, 0.02f, 0.03f, 0.84f));
            subP.GetComponent<RectTransform>().sizeDelta = new Vector2(1120, 96); subP.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 205);
            var subGrp = subP.AddComponent<CanvasGroup>();
            var spk = CreateText("Speaker", subP.transform, "", 17, TextAnchor.UpperCenter, new Vector2(0, 1), new Vector2(1, 1), new Vector2(-30, 26), Color.yellow); spk.rectTransform.anchoredPosition = new Vector2(0, -18);
            var line = CreateText("Line", subP.transform, "", 20, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Vector2(-40, -24), Color.white); line.rectTransform.anchoredPosition = new Vector2(0, -8);
            var hRoot = CreatePanel("HoldRoot", cGo.transform, new Vector2(0.5f, 0.36f), new Vector2(0.5f, 0.36f), new Color(0.05f, 0.05f, 0.07f, 0.9f));
            hRoot.GetComponent<RectTransform>().sizeDelta = new Vector2(480, 34);
            var hFill = CreateFillBar("HoldFill", hRoot.transform, new Color(1f, 0.82f, 0.32f));
            var hLbl = CreateText("HoldLbl", hRoot.transform, "", 16, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Color.white);
            SubtitleUI subUI = cGo.AddComponent<SubtitleUI>();
            subUI.Configure(subGrp, spk, line, hRoot, hFill, hLbl);

            // Final 3-Ending Choice UI
            var ePanel = CreatePanel("FinalEndingChoicePanel", cGo.transform, Vector2.zero, Vector2.one, new Color(0.02f, 0.02f, 0.03f, 0.88f));
            var eCard = CreatePanel("EndingCard", ePanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Color(0.08f, 0.08f, 0.1f, 0.97f));
            eCard.GetComponent<RectTransform>().sizeDelta = new Vector2(920, 520);
            CreateText("EHdr", eCard.transform, "TINDAKAN TERAKHIR — PENENTU TRILOGI", 30, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.86f), new Vector2(0.5f, 0.86f), new Vector2(840, 44), new Color(1f, 0.88f, 0.5f));
            var eSummary = CreateText("ESum", eCard.transform, "", 18, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.74f), new Vector2(0.5f, 0.74f), new Vector2(840, 36), Color.white);
            var whiteBtn = CreateButton("EndingWhiteBtn", eCard.transform, "[ENDING 1: PUTIH] Menyerah pada Prosedur Putih — Hentikan Semua Rasa Sakit", new Vector2(0.5f, 0.54f), Vector2.zero, new Vector2(800, 62));
            var blackBtn = CreateButton("EndingBlackBtn", eCard.transform, "[ENDING 2: HITAM] Hancurkan Aksa Sepenuhnya — Balas Pengkhianatan Jilid I", new Vector2(0.5f, 0.36f), Vector2.zero, new Vector2(800, 62));
            var goldBtn = CreateButton("EndingGoldBtn", eCard.transform, "[TRUE ENDING: RETAKAN EMAS] Jatuhkan Semua Alat — Rangkul Aksa & Ampas", new Vector2(0.5f, 0.18f), Vector2.zero, new Vector2(800, 66));
            cGo.AddComponent<FinalEndingChoiceUI>().Configure(ePanel, eSummary, whiteBtn, blackBtn, goldBtn, goldBtn.GetComponentInChildren<Text>());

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

            // Menus + Dynamic Ending Victory Panel
            var mainP = CreatePanel("MainMenuPanel", cGo.transform, Vector2.zero, Vector2.one, new Color(0.04f, 0.04f, 0.05f, 0.94f));
            CreateText("Title", mainP.transform, "JILID III: RUMAH TANPA DINDING", 50, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.74f), new Vector2(0.5f, 0.74f), new Vector2(1150, 76), new Color(1f, 0.9f, 0.56f));
            CreateText("Sub", mainP.transform, "Penutup Trilogi — Horor Ketiadaan, Prosedur Putih & Retakan Emas (Kintsugi)", 21, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.66f), new Vector2(0.5f, 0.66f), new Vector2(1050, 36), new Color(0.8f, 0.82f, 0.86f));
            var cBtn = CreateButton("Cont", mainP.transform, "LANJUTKAN CHECKPOINT", new Vector2(0.5f, 0.52f), Vector2.zero, new Vector2(340, 52));
            var nBtn = CreateButton("New", mainP.transform, "MULAI JILID III", new Vector2(0.5f, 0.44f), Vector2.zero, new Vector2(340, 52));
            var sBtn = CreateButton("Set", mainP.transform, "PENGATURAN", new Vector2(0.5f, 0.36f), Vector2.zero, new Vector2(340, 52));
            var qBtn = CreateButton("Quit", mainP.transform, "KELUAR", new Vector2(0.5f, 0.28f), Vector2.zero, new Vector2(340, 52));
            var mainVer = CreateText("MVer", mainP.transform, $"{GameVersion.DisplayVersion}  ({GameVersion.StageLabel})", 16, TextAnchor.LowerRight, new Vector2(1, 0), new Vector2(1, 0), new Vector2(640, 32), new Color(0.65f, 0.67f, 0.72f));
            mainVer.rectTransform.pivot = new Vector2(1, 0); mainVer.rectTransform.anchoredPosition = new Vector2(-28, 20);

            var pauseP = CreatePanel("PausePanel", cGo.transform, Vector2.zero, Vector2.one, new Color(0.02f, 0.02f, 0.03f, 0.84f));
            CreateText("PT", pauseP.transform, "JEDA", 46, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.7f), new Vector2(0.5f, 0.7f), new Vector2(500, 64), Color.white);
            var resBtn = CreateButton("Res", pauseP.transform, "LANJUT", new Vector2(0.5f, 0.54f), Vector2.zero, new Vector2(300, 50));
            var pSetBtn = CreateButton("PSet", pauseP.transform, "PENGATURAN", new Vector2(0.5f, 0.46f), Vector2.zero, new Vector2(300, 50));
            var pRestBtn = CreateButton("PRest", pauseP.transform, "ULANGI JILID III", new Vector2(0.5f, 0.38f), Vector2.zero, new Vector2(300, 50));
            var pMainBtn = CreateButton("PMain", pauseP.transform, "MENU UTAMA", new Vector2(0.5f, 0.30f), Vector2.zero, new Vector2(300, 50));
            var pauseVer = CreateText("PVer", pauseP.transform, GameVersion.DisplayVersion, 16, TextAnchor.LowerRight, new Vector2(1, 0), new Vector2(1, 0), new Vector2(300, 32), new Color(0.65f, 0.67f, 0.72f));
            pauseVer.rectTransform.pivot = new Vector2(1, 0); pauseVer.rectTransform.anchoredPosition = new Vector2(-28, 20);

            TrilogyHubBuilder.AttachKeypadUI(cGo.transform);
            var setP = TrilogyHubBuilder.BuildFullSettingsPanel(cGo.transform, out Button backBtn, out Slider mSl, out Slider sfxSl, out Slider musSl, out Slider moSl, out Slider gpSl, out Toggle invT);

            var goP = CreatePanel("GameOverPanel", cGo.transform, Vector2.zero, Vector2.one, new Color(0.12f, 0.01f, 0.02f, 0.92f));
            CreateText("GOT", goP.transform, "TERHAPUS DALAM KEHENINGAN", 50, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.66f), new Vector2(0.5f, 0.66f), new Vector2(960, 76), Color.white);
            var retryBtn = CreateButton("Retry", goP.transform, "ULANGI CHECKPOINT TERAKHIR", new Vector2(0.5f, 0.46f), Vector2.zero, new Vector2(360, 54));
            var goMainBtn = CreateButton("GOMain", goP.transform, "MENU UTAMA", new Vector2(0.5f, 0.36f), Vector2.zero, new Vector2(360, 54));

            var vicP = CreatePanel("VictoryPanel", cGo.transform, Vector2.zero, Vector2.one, new Color(0.02f, 0.02f, 0.03f, 0.96f));
            var vTitle = CreateText("VT", vicP.transform, "TRILOGI SELESAI", 46, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.68f), new Vector2(0.5f, 0.68f), new Vector2(1200, 76), new Color(1f, 0.88f, 0.42f));
            var vSub = CreateText("VS", vicP.transform, "", 23, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.55f), new Vector2(0.5f, 0.55f), new Vector2(1080, 110), new Color(0.9f, 0.92f, 0.95f));
            var vAgain = CreateButton("VA", vicP.transform, "MAIN ULANG (COBA ENDING LAIN)", new Vector2(0.5f, 0.36f), Vector2.zero, new Vector2(380, 52));
            var vMain = CreateButton("VM", vicP.transform, "MENU UTAMA", new Vector2(0.5f, 0.26f), Vector2.zero, new Vector2(380, 52));

            var mm = cGo.AddComponent<MenuManager>();
            mm.ConfigurePanels(mainP, pauseP, setP, goP, vicP);
            mm.ConfigureMainButtons(cBtn, nBtn, sBtn, qBtn);
            mm.ConfigurePauseButtons(resBtn, pSetBtn, pRestBtn, pMainBtn);
            mm.ConfigureEndButtons(retryBtn, goMainBtn, vAgain, vMain);
            mm.ConfigureSettings(mSl, sfxSl, musSl, moSl, gpSl, invT, backBtn);
            mm.ConfigureVersionLabels(mainVer, pauseVer, vTitle, vSub);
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
            string path = SettingsPath + "/Jilid3VolumeProfile.asset";
            var prof = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path) ?? ScriptableObject.CreateInstance<VolumeProfile>();
            if (!AssetDatabase.Contains(prof)) AssetDatabase.CreateAsset(prof, path);
            if (!prof.TryGet(out Vignette v)) v = prof.Add<Vignette>(true); v.active = true; v.intensity.Override(0.32f);
            if (!prof.TryGet(out FilmGrain fg)) fg = prof.Add<FilmGrain>(true); fg.active = true; fg.intensity.Override(0.24f);
            if (!prof.TryGet(out ChromaticAberration ca)) ca = prof.Add<ChromaticAberration>(true); ca.active = true; ca.intensity.Override(0.04f);
            if (!prof.TryGet(out ColorAdjustments adj)) adj = prof.Add<ColorAdjustments>(true); adj.active = true; adj.saturation.Override(-12f); adj.postExposure.Override(-0.12f);
            EditorUtility.SetDirty(prof);
            var g = new GameObject("Jilid3_Volume"); g.transform.SetParent(p, false);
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
            var cb = b.colors; cb.highlightedColor = new Color(0.36f, 0.32f, 0.18f, 1f); cb.selectedColor = cb.highlightedColor; cb.disabledColor = new Color(0.12f, 0.12f, 0.14f, 0.45f); b.colors = cb;
            CreateText("Lbl", g.transform, lbl, 18, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Color.white);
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
            var fill = CreatePanel("Fill", sg.transform, Vector2.zero, Vector2.one, new Color(0.95f, 0.8f, 0.32f, 1));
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
            var chk = CreatePanel("Check", box.transform, new Vector2(0.2f, 0.2f), new Vector2(0.8f, 0.8f), new Color(0.95f, 0.8f, 0.32f, 1));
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
