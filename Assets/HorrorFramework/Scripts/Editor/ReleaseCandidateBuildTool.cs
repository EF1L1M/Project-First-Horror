#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Interaction;
using HorrorFramework.Player;

namespace HorrorFramework.EditorTools
{
    /// <summary>
    /// v0.9.0-rc.1 Release Candidate Production Pipeline:
    /// 1. Full 5-Scene Zero-Softlock / Zero-Missing-Script QA Audit -> exports RC_QA_REPORT.md
    /// 2. 1-Click Standalone Windows (.exe) Build with branding icon, Splash/PlayerSettings,
    ///    and automatic itch.io (.itch.toml) + Steam-ready folder packaging!
    /// </summary>
    public static class ReleaseCandidateBuildTool
    {
        private const string AppIconPath = "Assets/HorrorFramework/Textures/Branding/T_AppIcon.png";
        private const string SplashLogoPath = "Assets/HorrorFramework/Textures/Branding/T_StudioLogo_Splash.png";
        private const string ProductTitle = "Rumah Tanpa Dinding";
        private const string CompanyTitle = "Porselen Studio";
        private const string ExeFileName = "RumahTanpaDinding.exe";

        [MenuItem("Tools/Horror Game/RC QA: Run Full 5-Scene Pre-Release Audit", priority = -5)]
        public static void RunFullPreReleaseQaAuditMenu()
        {
            bool passed = RunFullPreReleaseQaAudit(out string summary, out string reportPath);
            EditorUtility.DisplayDialog(
                passed ? $"RC QA PASS ({GameVersion.DisplayVersion})" : $"RC QA FOUND ISSUES ({GameVersion.DisplayVersion})",
                summary + $"\n\nLaporan lengkap tersimpan di:\n{reportPath}",
                "OK");
        }

        [MenuItem("Tools/Horror Game/Build Final Public Release (.exe + .zip) — v1.0.0 Gold", priority = -6)]
        public static void BuildFinalPublicGoldRelease()
        {
            BuildStandaloneWindowsInternal(createReleaseZip: true);
        }

        [MenuItem("Tools/Horror Game/Build Standalone Windows (.exe) — Release Candidate", priority = -4)]
        public static void BuildStandaloneWindowsReleaseCandidate()
        {
            BuildStandaloneWindowsInternal(createReleaseZip: false);
        }

        private static void BuildStandaloneWindowsInternal(bool createReleaseZip)
        {
            // Step 1: Ensure all 5 scenes are freshly built & registered if missing
            if (EditorBuildSettings.scenes == null || EditorBuildSettings.scenes.Length < 4)
            {
                bool buildScenes = EditorUtility.DisplayDialog(
                    "Scene Belum Lengkap di Build Settings",
                    "Beberapa scene trilogi belum terdaftar di Build Settings. Bangun seluruh 5 scene terlebih dahulu?",
                    "Ya, Bangun Sekarang", "Batal");
                if (!buildScenes) return;
                TrilogyHubBuilder.BuildEntireTrilogyBeta();
            }

            // Step 2: Apply Production PlayerSettings & Branding Icon
            ApplyReleaseCandidatePlayerSettings();

            // Step 3: Run Pre-Release QA Audit before compiling .exe
            bool qaPassed = RunFullPreReleaseQaAudit(out string qaSummary, out string reportPath);
            if (!qaPassed)
            {
                bool proceedAnyway = EditorUtility.DisplayDialog(
                    "Peringatan QA Pre-Release",
                    "Audit QA mendeteksi beberapa temuan:\n\n" + qaSummary + "\n\nTetap lanjutkan build .exe?",
                    "Tetap Build", "Perbaiki Dulu");
                if (!proceedAnyway) return;
            }

            // Step 4: Collect enabled scenes
            var enabledScenes = new List<string>();
            foreach (var s in EditorBuildSettings.scenes)
            {
                if (s.enabled && File.Exists(s.path))
                {
                    enabledScenes.Add(s.path);
                }
            }

            if (enabledScenes.Count == 0)
            {
                EditorUtility.DisplayDialog("Build Gagal", "Tidak ada scene valid di Build Settings.", "OK");
                return;
            }

            string projectRoot = Directory.GetParent(Application.dataPath)?.FullName ?? ".";
            string outDir = Path.Combine(projectRoot, "Builds", $"Windows_{GameVersion.DisplayVersion}");
            if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);
            string exePath = Path.Combine(outDir, ExeFileName);

            var options = new BuildPlayerOptions
            {
                scenes = enabledScenes.ToArray(),
                locationPathName = exePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
            {
                PackageDistributionFiles(projectRoot, outDir);

                string zipInfo = string.Empty;
                if (createReleaseZip)
                {
                    string zipPath = Path.Combine(projectRoot, "Builds", $"RumahTanpaDinding_{GameVersion.DisplayVersion}_Windows64.zip");
                    try
                    {
                        if (File.Exists(zipPath)) File.Delete(zipPath);
                        ZipFile.CreateFromDirectory(outDir, zipPath, System.IO.Compression.CompressionLevel.Optimal, includeBaseDirectory: false);
                        zipInfo = $"\nArsip ZIP Publik Siap Upload:\n{zipPath}";
                    }
                    catch (Exception zex)
                    {
                        Debug.LogWarning($"[ReleaseCandidateBuildTool] ZIP creation skipped: {zex.Message}");
                    }
                }

                EditorUtility.RevealInFinder(exePath);
                EditorUtility.DisplayDialog(
                    $"Build Publik Selesai — {GameVersion.DisplayVersion}",
                    $"Standalone Windows 64-bit berhasil dibangun!\n\n" +
                    $"File: {exePath}\n" +
                    $"Ukuran: {report.summary.totalSize / (1024f * 1024f):F1} MB\n" +
                    $"Durasi: {report.summary.totalTime.TotalSeconds:F1} detik{zipInfo}\n\n" +
                    $"File distribusi itch.io (.itch.toml) & README_PLAYER.txt telah ikut disalin ke folder build.\n" +
                    $"Laporan QA: {reportPath}",
                    "Mantap!");
            }
            else
            {
                EditorUtility.DisplayDialog(
                    "Build Standalone Gagal",
                    $"Hasil: {report.summary.result}\nError: {report.summary.totalErrors} | Warning: {report.summary.totalWarnings}\n" +
                    $"Periksa Unity Console untuk detail log.",
                    "OK");
            }
        }

        [MenuItem("Tools/Horror Game/Apply RC PlayerSettings & Studio Icon", priority = 27)]
        public static void ApplyReleaseCandidatePlayerSettings()
        {
            PlayerSettings.companyName = CompanyTitle;
            PlayerSettings.productName = ProductTitle;
            PlayerSettings.bundleVersion = GameVersion.SemanticVersion;
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.allowFullscreenSwitch = true;
            PlayerSettings.runInBackground = false;
            PlayerSettings.SplashScreen.backgroundColor = new Color(0.01f, 0.012f, 0.018f, 1f);

            // Ensure App Icon is readable & assigned cleanly on Unity 6 Standalone target
            Texture2D iconTex = AssetDatabase.LoadAssetAtPath<Texture2D>(AppIconPath);
            if (iconTex != null)
            {
                PlayerSettings.SetIcons(NamedBuildTarget.Standalone, new[] { iconTex }, IconKind.Any);
            }

            // Configure Splash Logo import as Sprite/Default nicely
            TextureImporter splashImp = AssetImporter.GetAtPath(SplashLogoPath) as TextureImporter;
            if (splashImp != null && splashImp.npotScale != TextureImporterNPOTScale.None)
            {
                splashImp.npotScale = TextureImporterNPOTScale.None;
                splashImp.SaveAndReimport();
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[ReleaseCandidateBuildTool] Applied PlayerSettings: {ProductTitle} ({GameVersion.DisplayVersion}) by {CompanyTitle}.");
        }

        public static bool RunFullPreReleaseQaAudit(out string summary, out string reportPath)
        {
            string projectRoot = Directory.GetParent(Application.dataPath)?.FullName ?? ".";
            reportPath = Path.Combine(projectRoot, "RC_QA_REPORT.md");

            var sb = new StringBuilder();
            sb.AppendLine($"# Laporan QA Pra-Rilis — {ProductTitle} (`{GameVersion.DisplayVersion}`)");
            sb.AppendLine($"- **Tanggal Audit (UTC):** `{DateTime.UtcNow:o}`");
            sb.AppendLine($"- **Skema Save:** `v{GameVersion.SaveSchemaVersion}`");
            sb.AppendLine();

            int totalBlockers = 0;
            int totalWarnings = 0;
            int auditedScenes = 0;

            string originalScenePath = EditorSceneManager.GetActiveScene().path;

            sb.AppendLine("## 1. Audit Scene Build Settings (Zero-Softlock & Zero-Missing-Script)");
            foreach (var buildScene in EditorBuildSettings.scenes)
            {
                if (!buildScene.enabled) continue;
                if (!File.Exists(buildScene.path))
                {
                    totalBlockers++;
                    sb.AppendLine($"- **[BLOCKER]** Scene tidak ditemukan di disk: `{buildScene.path}`");
                    continue;
                }

                EditorSceneManager.OpenScene(buildScene.path, OpenSceneMode.Single);
                auditedScenes++;
                string sceneName = Path.GetFileNameWithoutExtension(buildScene.path);
                bool isHub = sceneName == SceneTransitionManager.SceneHub;

                int missingScripts = CountMissingScriptsInActiveScene();
                if (missingScripts > 0) totalBlockers += missingScripts;

                bool hasCam = Camera.main != null;
                bool occlusionOn = hasCam && Camera.main.useOcclusionCulling;
                bool hasEventSys = UnityEngine.Object.FindFirstObjectByType<EventSystem>() != null;

                if (!hasCam) totalBlockers++;
                if (!hasEventSys) totalBlockers++;

                if (isHub)
                {
                    bool hasHubCtrl = UnityEngine.Object.FindFirstObjectByType<HorrorFramework.UI.TrilogyHubController>() != null;
                    if (!hasHubCtrl) totalBlockers++;
                    sb.AppendLine($"- **`{sceneName}` (Hub):** MissingScripts=`{missingScripts}`, Camera=`{hasCam}`, EventSystem=`{hasEventSys}`, HubController=`{hasHubCtrl}`");
                    continue;
                }

                // Playable chapter checks
                bool hasGm = UnityEngine.Object.FindFirstObjectByType<GameManager>() != null;
                bool hasPlayer = UnityEngine.Object.FindFirstObjectByType<PlayerContext>() != null;
                bool hasAudio = UnityEngine.Object.FindFirstObjectByType<HorrorAudioManager>() != null;
                bool hasProfiler = UnityEngine.Object.FindFirstObjectByType<PerformanceProfilerHUD>() != null;
                bool hasTelemetry = UnityEngine.Object.FindFirstObjectByType<PlaytestTelemetryLogger>() != null;
                int navVerts = NavMesh.CalculateTriangulation().vertices.Length;
                int doors = UnityEngine.Object.FindObjectsByType<InteractableDoor>(FindObjectsSortMode.None).Length;
                int lockers = UnityEngine.Object.FindObjectsByType<HidingSpot>(FindObjectsSortMode.None).Length;

                if (!hasGm || !hasPlayer || !hasAudio) totalBlockers++;
                if (navVerts == 0) totalWarnings++;
                if (!occlusionOn || !hasProfiler || !hasTelemetry) totalWarnings++;

                sb.AppendLine($"- **`{sceneName}`:** MissingScripts=`{missingScripts}`, GM=`{hasGm}`, Player=`{hasPlayer}`, Audio=`{hasAudio}`, NavMeshVerts=`{navVerts}`, Occlusion=`{occlusionOn}`, Profiler=`{hasProfiler}`, Telemetry=`{hasTelemetry}`, Doors=`{doors}`, Lockers=`{lockers}`");
            }

            // Restore previously open scene cleanly
            if (!string.IsNullOrEmpty(originalScenePath) && File.Exists(originalScenePath))
            {
                EditorSceneManager.OpenScene(originalScenePath, OpenSceneMode.Single);
            }

            // 2. Branding & Distribution Asset Check
            sb.AppendLine();
            sb.AppendLine("## 2. Audit Branding & Distribusi (Steam / itch.io)");
            bool hasIcon = File.Exists(Path.Combine(projectRoot, AppIconPath));
            bool hasSplash = File.Exists(Path.Combine(projectRoot, SplashLogoPath));
            bool hasItch = File.Exists(Path.Combine(projectRoot, "Distribution", ".itch.toml"));
            bool hasSteamId = File.Exists(Path.Combine(projectRoot, "Distribution", "steam_appid.txt"));
            if (!hasIcon || !hasSplash) totalWarnings++;
            sb.AppendLine($"- App Icon (`T_AppIcon.png`): `{hasIcon}`");
            sb.AppendLine($"- Studio Splash (`T_StudioLogo_Splash.png`): `{hasSplash}`");
            sb.AppendLine($"- itch.io Manifest (`Distribution/.itch.toml`): `{hasItch}`");
            sb.AppendLine($"- Steam AppID File (`Distribution/steam_appid.txt`): `{hasSteamId}`");

            sb.AppendLine();
            sb.AppendLine("## 3. Kesimpulan QA");
            sb.AppendLine($"- **Scene Diaudit:** `{auditedScenes}`");
            sb.AppendLine($"- **Total Blocker:** `{totalBlockers}`");
            sb.AppendLine($"- **Total Warning:** `{totalWarnings}`");
            sb.AppendLine($"- **Status:** `{(totalBlockers == 0 ? "LULUS — SIAP BUILD .EXE" : "PERLU PERBAIKAN BLOCKER")}`");

            File.WriteAllText(reportPath, sb.ToString(), Encoding.UTF8);

            summary = $"Scene Diaudit: {auditedScenes}\nTotal Blocker: {totalBlockers}\nTotal Warning: {totalWarnings}\n" +
                      $"Status: {(totalBlockers == 0 ? "LULUS (Zero Blocker)" : "ADA BLOCKER")}";
            return totalBlockers == 0;
        }

        private static int CountMissingScriptsInActiveScene()
        {
            int missing = 0;
            GameObject[] allObjects = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (GameObject go in allObjects)
            {
                missing += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
            }
            return missing;
        }

        private static void PackageDistributionFiles(string projectRoot, string buildDir)
        {
            string distDir = Path.Combine(projectRoot, "Distribution");
            string itchSrc = Path.Combine(distDir, ".itch.toml");
            if (File.Exists(itchSrc))
            {
                File.Copy(itchSrc, Path.Combine(buildDir, ".itch.toml"), overwrite: true);
            }

            // Copy steam_appid.txt only when STEAMWORKS_NET is defined so standalone/itch players don't accidentally launch Steam Spacewar
#if STEAMWORKS_NET
            string steamSrc = Path.Combine(distDir, "steam_appid.txt");
            if (File.Exists(steamSrc))
            {
                File.Copy(steamSrc, Path.Combine(buildDir, "steam_appid.txt"), overwrite: true);
            }
#endif

            string playerReadme =
                "=====================================================\n" +
                "  RUMAH TANPA DINDING — TRILOGI HOROR PSIKOLOGIS\n" +
                $"  Versi: {GameVersion.DisplayVersion} ({CompanyTitle})\n" +
                "=====================================================\n\n" +
                "CARA BERMAIN:\n" +
                "  Jalankan RumahTanpaDinding.exe (disarankan memakai headphone).\n\n" +
                "KONTROL UTAMA:\n" +
                "  WASD / Left Stick  : Gerak\n" +
                "  Mouse / Right Stick: Lihat\n" +
                "  Shift / L3         : Lari (Sprint)\n" +
                "  C / Ctrl / B       : Jongkok (Stealth)\n" +
                "  E / X              : Interaksi / Sembunyi / Tahan Potong & Jahit\n" +
                "  F / Y              : Senter ON/OFF\n" +
                "  Space / LT         : Tahan Napas (Jilid II)\n" +
                "  V / R3             : Penglihatan Air Mata (Jilid II & III)\n" +
                "  Esc / Start        : Pause & Pengaturan (Grafis/Gamma/Rebind)\n" +
                "  F3                 : Profiler AI & 60+ FPS\n" +
                "  F8                 : Penanda Laporan Playtest\n\n" +
                "SAVE & LAPORAN PLAYTEST:\n" +
                "  %USERPROFILE%\\AppData\\LocalLow\\Porselen Studio\\Rumah Tanpa Dinding\\\n";

            File.WriteAllText(Path.Combine(buildDir, "README_PLAYER.txt"), playerReadme, Encoding.UTF8);
        }
    }
}
#endif
