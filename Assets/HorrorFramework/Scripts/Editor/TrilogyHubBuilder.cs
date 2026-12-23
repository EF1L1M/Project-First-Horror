#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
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
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.UI;

namespace HorrorFramework.EditorTools
{
    /// <summary>
    /// 1-Click Master Beta Builder:
    /// Builds the dedicated Trilogy Main Menu Hub (Photosensitivity Warning, Chapter Select,
    /// Full Graphics/Gamma Calibration/Accessibility/Key Rebind Settings, Credits) AND
    /// builds & registers ALL 5 scenes in Unity Build Settings in exact play order!
    /// </summary>
    public static class TrilogyHubBuilder
    {
        private const string ScenesPath = "Assets/HorrorFramework/Scenes";
        private const string HubScenePath = ScenesPath + "/TrilogyMainMenu.unity";

        private static Font _uiFont;

        [MenuItem("Tools/Horror Game/Build Full Trilogy + Main Hub (Beta 1-Click)", priority = -10)]
        public static void BuildEntireTrilogyBeta()
        {
            // Build all playable chapters + sandbox first so every asset & scene is fresh
            HorrorPrototypeBuilder.BuildPlayablePrototype();
            Jilid1PorcelainBuilder.BuildJilid1Scene();
            Jilid2UnderfloorBuilder.BuildJilid2Scene();
            Jilid3HouseWithoutWallsBuilder.BuildJilid3Scene();

            // Build Trilogy Main Menu Hub and set exact Build Settings order
            BuildTrilogyMainMenuScene();

            var orderedScenes = new List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(HubScenePath, true),
                new EditorBuildSettingsScene(ScenesPath + "/Jilid1_BengkelPorselen.unity", true),
                new EditorBuildSettingsScene(ScenesPath + "/Jilid2_ParaPenghuniBawahLantai.unity", true),
                new EditorBuildSettingsScene(ScenesPath + "/Jilid3_RumahTanpaDinding.unity", true),
                new EditorBuildSettingsScene(ScenesPath + "/HorrorPrototype.unity", true),
            };
            EditorBuildSettings.scenes = orderedScenes.ToArray();
            AssetDatabase.SaveAssets();

            EditorUtility.DisplayDialog(
                "BETA v" + GameVersion.SemanticVersion + " — Full Trilogy Ready!",
                "Seluruh 5 scene telah dibangun & didaftarkan ke Build Settings secara berurutan:\n\n" +
                "0. TrilogyMainMenu (Peringatan, Pilih Chapter, Settings Grafis/Gamma/Rebind, Kredit)\n" +
                "1. Jilid I: Bengkel Porselen (termasuk Keypad PIN & Tutorial Alami)\n" +
                "2. Jilid II: Para Penghuni Bawah Lantai\n" +
                "3. Jilid III: Rumah Tanpa Dinding (3 Ending & Kintsugi)\n" +
                "4. HorrorPrototype (Sandbox)\n\n" +
                "Tekan PLAY dari scene TrilogyMainMenu sekarang!",
                "Mulai Main!");
        }

        [MenuItem("Tools/Horror Game/Build Trilogy Main Menu Hub Only", priority = 5)]
        public static void BuildTrilogyMainMenuScene()
        {
            HorrorPrototypeBuilder.SyncProjectVersion();
            if (!Directory.Exists(ScenesPath)) Directory.CreateDirectory(ScenesPath);
            _uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Font.CreateDynamicFontFromOSFont("Arial", 16);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.05f, 0.055f, 0.07f);

            // Atmospheric 3D Menu Backdrop: cracked ornate mirror + floating dust motes!
            GameObject camGo = new GameObject("MenuCamera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0, 1.45f, -3.2f);
            Camera cam = camGo.AddComponent<Camera>();
            cam.backgroundColor = new Color(0.02f, 0.022f, 0.03f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;

            GameObject backdrop = new GameObject("MenuBackdrop3D");
            Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Material mirrorMat = new Material(lit) { color = new Color(0.68f, 0.74f, 0.8f) };
            HorrorPolishFactory.InstantiateModel("SM_OrnateMirror.obj", "MenuCrackedMirror", backdrop.transform, new Vector3(1.4f, 0f, 0.5f), Quaternion.Euler(0, 165f, 0), Vector3.one, mirrorMat);
            HorrorPolishFactory.CreateAlphaDecal(backdrop.transform, "T_PorcelainCrack_Decal.png", new Vector3(1.36f, 1.15f, 0.35f), Quaternion.Euler(0, 165f, 0), new Vector3(1.2f, 1.2f, 1f));
            HorrorPolishFactory.CreateDustMotes(backdrop.transform, new Vector3(0, 1.4f, -0.5f), new Vector3(5, 3, 5), new Color(0.95f, 0.9f, 0.75f, 0.45f), 90);

            GameObject keyLight = new GameObject("MenuSpotLight");
            keyLight.transform.position = new Vector3(1.5f, 3.2f, -1.5f);
            keyLight.transform.LookAt(new Vector3(1.4f, 1.2f, 0.5f));
            Light l = keyLight.AddComponent<Light>();
            l.type = LightType.Spot; l.intensity = 5f; l.range = 12f; l.spotAngle = 45f; l.color = new Color(0.95f, 0.9f, 0.8f);

            // Ambient piano in Main Menu
            GameObject audioGo = new GameObject("MenuAudio");
            AudioSource musSrc = audioGo.AddComponent<AudioSource>();
            musSrc.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/HorrorFramework/Audio/WAV/MUS_PianoSoft.wav");
            musSrc.loop = true; musSrc.volume = 0.48f; musSrc.playOnAwake = true;

            // EventSystem & Canvas
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif

            GameObject cGo = new GameObject("TrilogyHubCanvas");
            var canvas = cGo.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var sc = cGo.AddComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1920, 1080); sc.matchWidthOrHeight = 0.5f;
            cGo.AddComponent<GraphicRaycaster>();

            // 0. Studio Splash Logo Panel (Fade-in/out on launch, skippable)
            GameObject splashP = CreatePanel("StudioSplashPanel", cGo.transform, Vector2.zero, Vector2.one, new Color(0.008f, 0.009f, 0.013f, 1f));
            CanvasGroup splashCg = splashP.AddComponent<CanvasGroup>();
            GameObject logoGo = new GameObject("StudioLogoRaw");
            logoGo.transform.SetParent(splashP.transform, false);
            var logoRt = logoGo.AddComponent<RectTransform>();
            logoRt.anchorMin = logoRt.anchorMax = new Vector2(0.5f, 0.56f);
            logoRt.sizeDelta = new Vector2(680, 340);
            var logoImg = logoGo.AddComponent<RawImage>();
            Texture2D splashTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/HorrorFramework/Textures/Branding/T_StudioLogo_Splash.png");
            if (splashTex != null) logoImg.texture = splashTex;
            else logoImg.color = new Color(0.16f, 0.14f, 0.1f, 0.9f);
            CreateText("SplashStudioName", splashP.transform, "PORSELEN STUDIO", 34, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.25f), new Vector2(0.5f, 0.25f), new Vector2(780, 48), new Color(0.98f, 0.88f, 0.54f));
            CreateText("SplashTagline", splashP.transform, "Mempersembahkan Trilogi Horor Psikologis  •  [Klik / Spasi untuk Lewati]", 16, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.18f), new Vector2(0.5f, 0.18f), new Vector2(820, 30), new Color(0.68f, 0.72f, 0.78f));

            // 1. Photosensitivity & Psychological Content Warning Panel
            GameObject warnP = CreatePanel("WarningPanel", cGo.transform, Vector2.zero, Vector2.one, new Color(0.01f, 0.01f, 0.015f, 0.98f));
            CreateText("WT", warnP.transform, "PERINGATAN FOTOSENSITIVITAS & KONTEN PSIKOLOGIS", 34, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.73f), new Vector2(0.5f, 0.73f), new Vector2(1200, 56), new Color(1f, 0.84f, 0.42f));
            CreateText("WB", warnP.transform,
                "Sebagian kecil orang dapat mengalami kejang atau ketidaknyamanan akibat kilatan cahaya terang (Prosedur Putih).\n" +
                "Game ini juga mengangkat tema kesehatan mental, rasa malu, disosiasi, dan suara mengejutkan.\n\n" +
                "Anda dapat langsung mengaktifkan opsi pengurang guncangan kamera di bawah ini atau mengatur Gamma di Pengaturan.\n" +
                "Direkomendasikan memakai headphone untuk pengalaman audio 3D terbaik.",
                20, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.54f), new Vector2(0.5f, 0.54f), new Vector2(1180, 190), new Color(0.86f, 0.88f, 0.92f));
            Toggle warnReduceMot = CreateToggle("WarnReduceMotionTog", warnP.transform, "Aktifkan 'Kurangi Camera Shake & Headbob' sekarang", -135f);
            Button accWarn = CreateButton("AcceptWarningBtn", warnP.transform, "MENGERTI — MASUK KE MENU UTAMA", new Vector2(0.5f, 0.24f), Vector2.zero, new Vector2(420, 54));

            // 2. Main Hub Panel
            GameObject mainP = CreatePanel("HubMainPanel", cGo.transform, Vector2.zero, Vector2.one, new Color(0.01f, 0.01f, 0.02f, 0.55f));
            CreateText("GameTitle", mainP.transform, "RUMAH TANPA DINDING", 62, TextAnchor.MiddleLeft, new Vector2(0, 0.80f), new Vector2(0, 0.80f), new Vector2(960, 82), new Color(0.98f, 0.92f, 0.76f));
            mainP.transform.Find("GameTitle").GetComponent<RectTransform>().pivot = new Vector2(0, 0.5f);
            mainP.transform.Find("GameTitle").GetComponent<RectTransform>().anchoredPosition = new Vector2(120, 0);
            Text sub = CreateText("Sub", mainP.transform, "TRILOGI HOROR PSIKOLOGIS — Jilid I, II, & III", 22, TextAnchor.MiddleLeft, new Vector2(0, 0.72f), new Vector2(0, 0.72f), new Vector2(900, 38), new Color(0.76f, 0.8f, 0.88f));
            sub.rectTransform.pivot = new Vector2(0, 0.5f); sub.rectTransform.anchoredPosition = new Vector2(124, 0);

            Button contBtn = CreateLeftButton("ContinueSaveBtn", mainP.transform, "LANJUTKAN CHECKPOINT TERAKHIR", 0.60f);
            Button startTril = CreateLeftButton("StartTrilogyBtn", mainP.transform, "MULAI TRILOGI BARU (DARI JILID I)", 0.51f);
            Button openChap = CreateLeftButton("ChaptersBtn", mainP.transform, "PILIH CHAPTER (JILID I / II / III)", 0.42f);
            Button openSet = CreateLeftButton("SettingsBtn", mainP.transform, "PENGATURAN (AUDIO, GRAFIS, GAMMA, REBIND)", 0.33f);
            Button openCred = CreateLeftButton("CreditsBtn", mainP.transform, "KREDIT", 0.24f);
            Button quitBtn = CreateLeftButton("QuitBtn", mainP.transform, "KELUAR", 0.15f);

            Text saveSum = CreateText("SaveSummaryTxt", mainP.transform, "", 16, TextAnchor.MiddleLeft, new Vector2(0, 0.07f), new Vector2(0, 0.07f), new Vector2(880, 30), new Color(0.74f, 0.84f, 0.74f));
            saveSum.rectTransform.pivot = new Vector2(0, 0.5f); saveSum.rectTransform.anchoredPosition = new Vector2(124, 0);

            Text platTxt = CreateText("PlatformStatusTxt", mainP.transform, "Platform: Standalone PC  |  Trofi: 0/10", 17, TextAnchor.UpperRight, new Vector2(1, 1), new Vector2(1, 1), new Vector2(640, 34), new Color(0.95f, 0.86f, 0.56f));
            platTxt.rectTransform.pivot = new Vector2(1, 1); platTxt.rectTransform.anchoredPosition = new Vector2(-32, -22);

            Text ver = CreateText("HubVer", mainP.transform, $"{GameVersion.DisplayVersion}  ({GameVersion.StageLabel})", 17, TextAnchor.LowerRight, new Vector2(1, 0), new Vector2(1, 0), new Vector2(780, 34), new Color(0.7f, 0.72f, 0.76f));
            ver.rectTransform.pivot = new Vector2(1, 0); ver.rectTransform.anchoredPosition = new Vector2(-32, 22);

            // 3. Chapter Select Panel
            GameObject chapP = CreatePanel("ChapterSelectPanel", cGo.transform, Vector2.zero, Vector2.one, new Color(0.02f, 0.02f, 0.03f, 0.94f));
            CreateText("CT", chapP.transform, "PILIH CHAPTER TRILOGI", 42, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.82f), new Vector2(0.5f, 0.82f), new Vector2(820, 60), Color.white);
            Button j1Btn = CreateButton("J1Btn", chapP.transform, "JILID I: BENGKEL PORSELEN (Reverse-Horror)", new Vector2(0.5f, 0.64f), Vector2.zero, new Vector2(680, 64));
            Button j2Btn = CreateButton("J2Btn", chapP.transform, "JILID II: PARA PENGHUNI BAWAH LANTAI (Survival-Empathy)", new Vector2(0.5f, 0.52f), Vector2.zero, new Vector2(680, 64));
            Button j3Btn = CreateButton("J3Btn", chapP.transform, "JILID III: RUMAH TANPA DINDING (Penutup & 3 Ending)", new Vector2(0.5f, 0.40f), Vector2.zero, new Vector2(680, 64));
            Button sandBtn = CreateButton("SandBtn", chapP.transform, "SANDBOX PROTOTYPE (Uji Mekanik Stealth & Generator)", new Vector2(0.5f, 0.28f), Vector2.zero, new Vector2(680, 56));
            Button chapBack = CreateButton("ChapBack", chapP.transform, "KEMBALI", new Vector2(0.5f, 0.14f), Vector2.zero, new Vector2(260, 48));

            // 4. Full Beta Settings Panel (Audio + Graphics & Gamma Calibration + Accessibility & Key Rebind)
            GameObject setP = BuildFullSettingsPanel(cGo.transform, out Button setBack, out Slider mSl, out Slider sfxSl, out Slider musSl, out Slider moSl, out Slider gpSl, out Toggle invT);

            // 5. Auto-Scrolling Credits Panel
            GameObject credP = CreatePanel("CreditsPanel", cGo.transform, Vector2.zero, Vector2.one, new Color(0.015f, 0.016f, 0.024f, 0.97f));
            CreateText("CrT", credP.transform, "KREDIT — RUMAH TANPA DINDING", 38, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.86f), new Vector2(0.5f, 0.86f), new Vector2(960, 54), new Color(1f, 0.88f, 0.46f));
            GameObject credMask = CreatePanel("CreditsViewport", credP.transform, new Vector2(0.5f, 0.50f), new Vector2(0.5f, 0.50f), new Color(0, 0, 0, 0.02f));
            credMask.GetComponent<RectTransform>().sizeDelta = new Vector2(1140, 520);
            credMask.AddComponent<RectMask2D>();
            Text crBody = CreateText("CrB", credMask.transform,
                "CERITA, KONSEP TRILOGI & ARAH KREATIF\n" +
                "Jilid I: Bengkel Porselen\n" +
                "Jilid II: Para Penghuni Bawah Lantai\n" +
                "Jilid III: Rumah Tanpa Dinding\n" +
                "Karya Anda — Porselen Studio\n\n" +
                "SISTEM GAMEPLAY & ENGINE\n" +
                "Unity 6 URP  •  New Input System  •  AI Navigation\n" +
                "Stalker Sight & Sound AI  •  AI Director  •  Save .bak SHA-256\n\n" +
                "ASET 3D, TEKSTUR PBR & ANIMASI\n" +
                "16 Model 3D (.obj)  •  13 Peta PBR 512×512 & Decal Kintsugi\n" +
                "ProceduralCharacterAnimator  •  FPS Viewmodel\n\n" +
                "DESAIN AUDIO & MUSIK SEAMLESS\n" +
                "57 Klip 44.1 kHz WAV (Circular Reverb Loop)  •  HorrorAudioMixer\n" +
                "Langkah 6 Permukaan Anti-Repetisi  •  Reverb Zones  •  Low-Pass Lemari\n\n" +
                "QA, OPTIMASI 60+ FPS & PLATFORM\n" +
                "Occlusion Culling  •  LOD Group  •  GPU Instancing\n" +
                "Steamworks.NET & itch.io Distribution Ready\n\n" +
                "\"Kesehatan jiwa bukanlah membangun benteng putih yang tak tertembus,\n" +
                "melainkan meruntuhkan dinding penyekat agar seluruh bagian diri bisa tinggal bersama.\"\n\n" +
                "Terima kasih telah bermain hingga akhir.",
                21, TextAnchor.UpperCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1060, 820), Color.white);
            crBody.rectTransform.anchoredPosition = new Vector2(0, -190f);
            Button credBack = CreateButton("CredBack", credP.transform, "KEMBALI", new Vector2(0.5f, 0.10f), Vector2.zero, new Vector2(260, 48));

            TrilogyHubController hub = cGo.AddComponent<TrilogyHubController>();
            hub.ConfigurePanels(warnP, mainP, chapP, setP, credP);
            hub.ConfigureReleaseCandidateUI(splashP, splashCg, warnReduceMot, contBtn, platTxt, saveSum, crBody.rectTransform);
            hub.ConfigureButtons(accWarn, startTril, openChap, openSet, openCred, quitBtn, j1Btn, j2Btn, j3Btn, sandBtn, chapBack, setBack, credBack);
            hub.ConfigureAudioSliders(mSl, sfxSl, musSl, moSl, gpSl, invT);

            SceneOptimizationTool.OptimizeActiveScene(bakeOcclusion: false);
            EditorSceneManager.SaveScene(scene, HubScenePath);
            Debug.Log("[TrilogyHubBuilder] Saved TrilogyMainMenu.unity at " + HubScenePath);
        }

        /// <summary>
        /// Reusable full Beta Settings panel builder (Audio/Controls + Graphics/Gamma Calibration + Accessibility/Key Rebind).
        /// </summary>
        public static GameObject BuildFullSettingsPanel(Transform canvas, out Button backBtn,
            out Slider masterSl, out Slider sfxSl, out Slider musicSl, out Slider mouseSl, out Slider gamepadSl, out Toggle invertToggle)
        {
            if (_uiFont == null) _uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Font.CreateDynamicFontFromOSFont("Arial", 16);

            GameObject setP = CreatePanel("SettingsPanel", canvas, Vector2.zero, Vector2.one, new Color(0.025f, 0.028f, 0.038f, 0.96f));
            CreateText("ST", setP.transform, "PENGATURAN LENGKAP", 38, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.89f), new Vector2(0.5f, 0.89f), new Vector2(600, 52), Color.white);

            // 3 Tab Buttons
            Button tabAudio = CreateButton("TabAudioBtn", setP.transform, "AUDIO & KONTROL", new Vector2(0.5f, 0.80f), new Vector2(-280, 0), new Vector2(250, 44));
            Button tabGfx = CreateButton("TabGfxBtn", setP.transform, "GRAFIS & GAMMA", new Vector2(0.5f, 0.80f), new Vector2(0, 0), new Vector2(250, 44));
            Button tabAcc = CreateButton("TabAccBtn", setP.transform, "AKSESIBILITAS & REBIND", new Vector2(0.5f, 0.80f), new Vector2(280, 0), new Vector2(270, 44));

            // TAB 1: Audio & Controls
            GameObject pAudio = CreatePanel("Tab_Audio", setP.transform, Vector2.zero, Vector2.one, new Color(0, 0, 0, 0));
            masterSl = CreateSlider("Master", pAudio.transform, "Master Volume", 0, 1, 0.85f, 150);
            sfxSl = CreateSlider("SFX", pAudio.transform, "SFX Volume", 0, 1, 0.9f, 88);
            musicSl = CreateSlider("Music", pAudio.transform, "Musik & Ambience", 0, 1, 0.75f, 26);
            mouseSl = CreateSlider("Mouse", pAudio.transform, "Sensitivitas Mouse", 0.2f, 3f, 1f, -36);
            gamepadSl = CreateSlider("Gamepad", pAudio.transform, "Sensitivitas Gamepad", 0.2f, 3f, 1f, -98);
            invertToggle = CreateToggle("InvertY", pAudio.transform, "Balik Kamera Y", -158);

            // TAB 2: Graphics & Gamma Calibration
            GameObject pGfx = CreatePanel("Tab_Graphics", setP.transform, Vector2.zero, Vector2.one, new Color(0, 0, 0, 0));
            Button resBtn = CreateButton("ResCycleBtn", pGfx.transform, "Resolusi: 1920 x 1080", new Vector2(0.5f, 0.5f), new Vector2(-170, 165), new Vector2(310, 44));
            Button qualBtn = CreateButton("QualCycleBtn", pGfx.transform, "Kualitas Grafis: High", new Vector2(0.5f, 0.5f), new Vector2(170, 165), new Vector2(310, 44));
            Button fpsBtn = CreateButton("FpsCycleBtn", pGfx.transform, "Batas FPS: Tanpa Batas", new Vector2(0.5f, 0.5f), new Vector2(-170, 108), new Vector2(310, 44));
            Toggle fsTog = CreateToggle("FullscreenTog", pGfx.transform, "Fullscreen", 54);
            Toggle vsTog = CreateToggle("VSyncTog", pGfx.transform, "V-Sync", 2);
            Slider fovSl = CreateSlider("FovSlider", pGfx.transform, "Field of View (60°-100°)", 60f, 100f, 70f, -54);
            Text fovTxt = CreateText("FovVal", pGfx.transform, "FOV: 70°", 17, TextAnchor.MiddleLeft, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(180, 32), Color.yellow);
            fovTxt.rectTransform.anchoredPosition = new Vector2(385, -54);

            Slider gamSl = CreateSlider("GammaSlider", pGfx.transform, "Kalibrasi Gamma / Brightness", -0.8f, 1.4f, 0f, -112);
            Text gamTxt = CreateText("GamVal", pGfx.transform, "Gamma: +0.00 EV", 17, TextAnchor.MiddleLeft, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(240, 32), Color.yellow);
            gamTxt.rectTransform.anchoredPosition = new Vector2(415, -112);

            // Interactive Gamma Calibration Preview Strip
            GameObject calBg = CreatePanel("GammaCalBox", pGfx.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Color(0.01f, 0.01f, 0.015f, 1f));
            calBg.GetComponent<RectTransform>().sizeDelta = new Vector2(640, 74);
            calBg.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -184);
            Image darkBox = CreatePanel("DarkSample", calBg.transform, new Vector2(0.2f, 0.5f), new Vector2(0.2f, 0.5f), new Color(0.07f, 0.07f, 0.08f)).GetComponent<Image>();
            darkBox.GetComponent<RectTransform>().sizeDelta = new Vector2(160, 44);
            CreateText("DL", darkBox.transform, "HAMPIR TAK TERLIHAT", 12, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Color.black);
            Image midBox = CreatePanel("MidSample", calBg.transform, new Vector2(0.52f, 0.5f), new Vector2(0.52f, 0.5f), new Color(0.25f, 0.25f, 0.28f)).GetComponent<Image>();
            midBox.GetComponent<RectTransform>().sizeDelta = new Vector2(160, 44);
            CreateText("ML", midBox.transform, "SAMAR", 13, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Color.white);
            CreateText("CalHint", calBg.transform, "Sesuaikan Gamma\nhingga kiri samar", 13, TextAnchor.MiddleLeft, new Vector2(0.84f, 0.5f), new Vector2(0.84f, 0.5f), new Vector2(180, 56), new Color(0.75f, 0.78f, 0.82f));

            // TAB 3: Accessibility & Interactive Key Remapping
            GameObject pAcc = CreatePanel("Tab_Accessibility", setP.transform, Vector2.zero, Vector2.one, new Color(0, 0, 0, 0));
            Button subBtn = CreateButton("SubSizeBtn", pAcc.transform, "Ukuran Subtitel: Sedang", new Vector2(0.5f, 0.5f), new Vector2(0, 165), new Vector2(420, 44));
            Toggle redMotTog = CreateToggle("ReduceMotionTog", pAcc.transform, "Kurangi Camera Shake & Headbob", 108);

            Button[] rebBtns = new Button[6];
            Text[] rebLbls = new Text[6];
            for (int i = 0; i < 6; i++)
            {
                float colX = (i % 2 == 0) ? -175f : 175f;
                float rowY = 36f - (i / 2) * 58f;
                rebBtns[i] = CreateButton($"RebindBtn_{i}", pAcc.transform, $"Tombol {i + 1}", new Vector2(0.5f, 0.5f), new Vector2(colX, rowY), new Vector2(325, 44));
                rebLbls[i] = rebBtns[i].GetComponentInChildren<Text>();
            }
            Button resetRebind = CreateButton("ResetRebindBtn", pAcc.transform, "RESET SEMUA TOMBOL KE DEFAULT", new Vector2(0.5f, 0.5f), new Vector2(0, -150), new Vector2(380, 42));

            backBtn = CreateButton("SettingsBackBtn", setP.transform, "SIMPAN & KEMBALI", new Vector2(0.5f, 0.10f), Vector2.zero, new Vector2(280, 50));

            ExtendedSettingsUI ext = setP.AddComponent<ExtendedSettingsUI>();
            ext.ConfigureTabs(pAudio, pGfx, pAcc, tabAudio, tabGfx, tabAcc);
            ext.ConfigureGraphics(resBtn, resBtn.GetComponentInChildren<Text>(), fsTog, vsTog, qualBtn, qualBtn.GetComponentInChildren<Text>(),
                fpsBtn, fpsBtn.GetComponentInChildren<Text>(), fovSl, fovTxt, gamSl, gamTxt, darkBox, midBox);
            ext.ConfigureAccessibility(subBtn, subBtn.GetComponentInChildren<Text>(), redMotTog, rebBtns, rebLbls, resetRebind);

            return setP;
        }

        /// <summary>
        /// Reusable 4-Digit Keypad UI overlay attached to any chapter Canvas.
        /// </summary>
        public static KeypadUI AttachKeypadUI(Transform canvas)
        {
            if (_uiFont == null) _uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Font.CreateDynamicFontFromOSFont("Arial", 16);

            GameObject root = CreatePanel("KeypadPanel", canvas, Vector2.zero, Vector2.one, new Color(0, 0, 0, 0.78f));
            GameObject card = CreatePanel("KeypadCard", root.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Color(0.09f, 0.1f, 0.12f, 0.98f));
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(440, 560);

            Text title = CreateText("KPTitle", card.transform, "KEYPAD PIN", 24, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.90f), new Vector2(0.5f, 0.90f), new Vector2(380, 38), Color.white);
            GameObject lcd = CreatePanel("LCD", card.transform, new Vector2(0.5f, 0.77f), new Vector2(0.5f, 0.77f), new Color(0.04f, 0.08f, 0.06f, 1f));
            lcd.GetComponent<RectTransform>().sizeDelta = new Vector2(300, 54);
            Text disp = CreateText("PinDisp", lcd.transform, "_  _  _  _", 30, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, new Color(0.45f, 1f, 0.6f));
            Text status = CreateText("KPStatus", card.transform, "", 15, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.67f), new Vector2(0.5f, 0.67f), new Vector2(380, 28), new Color(1f, 0.82f, 0.5f));

            Button[] digits = new Button[10];
            for (int d = 1; d <= 9; d++)
            {
                int r = (d - 1) / 3;
                int c = (d - 1) % 3;
                digits[d] = CreateButton($"Key_{d}", card.transform, d.ToString(), new Vector2(0.5f, 0.5f), new Vector2((c - 1) * 95f, 45f - r * 72f), new Vector2(82, 60));
            }
            Button clr = CreateButton("Key_CLR", card.transform, "CLR", new Vector2(0.5f, 0.5f), new Vector2(-95f, -171f), new Vector2(82, 60));
            digits[0] = CreateButton("Key_0", card.transform, "0", new Vector2(0.5f, 0.5f), new Vector2(0f, -171f), new Vector2(82, 60));
            Button ok = CreateButton("Key_OK", card.transform, "OK", new Vector2(0.5f, 0.5f), new Vector2(95f, -171f), new Vector2(82, 60));
            Button close = CreateButton("Key_Close", card.transform, "BATAL", new Vector2(0.5f, 0.07f), Vector2.zero, new Vector2(180, 40));

            KeypadUI ui = canvas.gameObject.AddComponent<KeypadUI>();
            ui.Configure(root, title, disp, status, digits, clr, ok, close);
            return ui;
        }

        private static Button CreateLeftButton(string n, Transform p, string lbl, float anchorY)
        {
            Button b = CreateButton(n, p, lbl, new Vector2(0, anchorY), new Vector2(124, 0), new Vector2(540, 56));
            b.GetComponent<RectTransform>().pivot = new Vector2(0, 0.5f);
            return b;
        }

        private static GameObject CreatePanel(string n, Transform p, Vector2 aMin, Vector2 aMax, Color c)
        {
            var g = new GameObject(n); g.transform.SetParent(p, false);
            var rt = g.AddComponent<RectTransform>(); rt.anchorMin = aMin; rt.anchorMax = aMax; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            g.AddComponent<Image>().color = c;
            return g;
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
            var g = CreatePanel(n, p, anchor, anchor, new Color(0.14f, 0.16f, 0.2f, 0.95f));
            var rt = g.GetComponent<RectTransform>(); rt.sizeDelta = size; rt.anchoredPosition = offset;
            var b = g.AddComponent<Button>();
            var cb = b.colors; cb.highlightedColor = new Color(0.38f, 0.32f, 0.18f, 1f); cb.selectedColor = cb.highlightedColor; b.colors = cb;
            CreateText("Lbl", g.transform, lbl, 18, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Color.white);
            return b;
        }

        private static Slider CreateSlider(string n, Transform p, string lbl, float min, float max, float val, float y)
        {
            var row = new GameObject(n + "_Row"); row.transform.SetParent(p, false);
            var rrt = row.AddComponent<RectTransform>(); rrt.anchorMin = rrt.anchorMax = new Vector2(0.5f, 0.5f); rrt.sizeDelta = new Vector2(620, 40); rrt.anchoredPosition = new Vector2(0, y);
            CreateText("L", row.transform, lbl, 18, TextAnchor.MiddleLeft, Vector2.zero, new Vector2(0.46f, 1), Vector2.zero, Color.white);
            var sg = new GameObject(n); sg.transform.SetParent(row.transform, false);
            var srt = sg.AddComponent<RectTransform>(); srt.anchorMin = new Vector2(0.48f, 0.25f); srt.anchorMax = new Vector2(1, 0.75f); srt.offsetMin = srt.offsetMax = Vector2.zero;
            CreatePanel("Bg", sg.transform, Vector2.zero, Vector2.one, new Color(0.16f, 0.17f, 0.2f, 1));
            var fill = CreatePanel("Fill", sg.transform, Vector2.zero, Vector2.one, new Color(0.95f, 0.8f, 0.34f, 1));
            var handle = CreatePanel("Handle", sg.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Color.white);
            handle.GetComponent<RectTransform>().sizeDelta = new Vector2(16, 26);
            var sl = sg.AddComponent<Slider>(); sl.fillRect = fill.GetComponent<RectTransform>(); sl.handleRect = handle.GetComponent<RectTransform>(); sl.minValue = min; sl.maxValue = max; sl.value = val;
            return sl;
        }

        private static Toggle CreateToggle(string n, Transform p, string lbl, float y)
        {
            var row = new GameObject(n + "_Row"); row.transform.SetParent(p, false);
            var rrt = row.AddComponent<RectTransform>(); rrt.anchorMin = rrt.anchorMax = new Vector2(0.5f, 0.5f); rrt.sizeDelta = new Vector2(620, 40); rrt.anchoredPosition = new Vector2(0, y);
            CreateText("L", row.transform, lbl, 18, TextAnchor.MiddleLeft, Vector2.zero, new Vector2(0.46f, 1), Vector2.zero, Color.white);
            var box = CreatePanel(n, row.transform, new Vector2(0.50f, 0.5f), new Vector2(0.50f, 0.5f), new Color(0.18f, 0.19f, 0.22f, 1));
            box.GetComponent<RectTransform>().sizeDelta = new Vector2(28, 28);
            var chk = CreatePanel("Check", box.transform, new Vector2(0.2f, 0.2f), new Vector2(0.8f, 0.8f), new Color(0.95f, 0.8f, 0.34f, 1));
            var t = box.AddComponent<Toggle>(); t.targetGraphic = box.GetComponent<Image>(); t.graphic = chk.GetComponent<Image>(); t.isOn = false;
            return t;
        }
    }
}
#endif
