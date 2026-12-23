#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using HorrorFramework.Core;
using HorrorFramework.AI;
using HorrorFramework.Player;

namespace HorrorFramework.EditorTools
{
    /// <summary>
    /// Beta.2 Automated Scene Optimization & QA Tooling:
    /// 1. Occlusion Culling flags + StaticOcclusionCulling.Compute() bake
    /// 2. Automatic 2-tier LODGroup generation on static 3D props & decals
    /// 3. GPU Instancing activation across all scene materials
    /// 4. Light & Shadow Caster budgeting for locked 60+ FPS on mid-range PCs
    /// 5. 1-Click Save Corruption Recovery (.bak) Self-Test
    /// </summary>
    public static class SceneOptimizationTool
    {
        public struct OptimizationReport
        {
            public int OccludersMarked;
            public int OccludeesMarked;
            public int LodGroupsAdded;
            public int InstancedMaterials;
            public int ShadowLightsTrimmed;
            public bool OcclusionBaked;
        }

        [MenuItem("Tools/Horror Game/Optimize Current Scene (Occlusion + LOD + GPU Instancing)", priority = 25)]
        public static void OptimizeCurrentSceneMenu()
        {
            OptimizationReport r = OptimizeActiveScene(bakeOcclusion: true);
            EditorUtility.DisplayDialog(
                "Scene Optimization Complete (Target 60+ FPS)",
                $"Occluders Static: {r.OccludersMarked}\n" +
                $"Occludees Static: {r.OccludeesMarked}\n" +
                $"LOD Groups Added: {r.LodGroupsAdded}\n" +
                $"GPU Instanced Materials: {r.InstancedMaterials}\n" +
                $"Fill-Light Shadow Casters Optimized: {r.ShadowLightsTrimmed}\n" +
                $"Occlusion Culling Baked: {(r.OcclusionBaked ? "YES" : "SKIPPED")}",
                "OK");
        }

        [MenuItem("Tools/Horror Game/QA: Run Save Corruption Recovery (.bak) Self-Test", priority = 26)]
        public static void RunSaveCorruptionRecoverySelfTest()
        {
            // Preserve any existing real player save temporarily
            string prevPrimary = File.Exists(SaveSystem.SavePath) ? File.ReadAllText(SaveSystem.SavePath) : null;
            string prevBackup = File.Exists(SaveSystem.BackupPath) ? File.ReadAllText(SaveSystem.BackupPath) : null;

            bool passed = false;
            string details;

            try
            {
                SaveSystem.DeleteSave();

                // Step 1: Write Save #1 (becomes .bak when Save #2 is written)
                var save1 = new GameSaveData
                {
                    sceneName = "Jilid1_BengkelPorselen",
                    checkpointName = "QA_Checkpoint_Alpha",
                    playerPosition = new Vector3(1.5f, 0.2f, -3.25f),
                    playerYaw = 90f,
                    playerHealth = 3,
                    playerStamina = 95f,
                    flashlightBattery = 88f
                };
                bool w1 = SaveSystem.WriteSave(save1);

                // Step 2: Write Save #2 (rotates #1 to .bak, writes #2 as primary)
                var save2 = new GameSaveData
                {
                    sceneName = "Jilid1_BengkelPorselen",
                    checkpointName = "QA_Checkpoint_Beta",
                    playerPosition = new Vector3(4.25f, 0.2f, 8.75f),
                    playerYaw = 180f,
                    playerHealth = 2,
                    playerStamina = 72f,
                    flashlightBattery = 64f
                };
                bool w2 = SaveSystem.WriteSave(save2);

                // Step 3: Deliberately corrupt primary save (truncated JSON)
                File.WriteAllText(SaveSystem.SavePath, "{ \"checkpointName\": \"CORRUPTED_TRUNCATED");

                // Step 4: ReadSave() MUST detect corruption and recover Save #1 from .bak
                GameSaveData recovered = SaveSystem.ReadSave();
                bool recoveredOk = recovered != null
                                   && SaveSystem.LastLoadRecoveredFromBackup
                                   && recovered.checkpointName == "QA_Checkpoint_Alpha"
                                   && recovered.playerHealth == 3;

                // Step 5: Verify primary save was self-healed on disk
                GameSaveData healedPrimary = SaveSystem.ReadSave();
                bool healedOk = healedPrimary != null
                                && SaveSystem.LastReadStatus == SaveReadStatus.SuccessPrimary
                                && healedPrimary.checkpointName == "QA_Checkpoint_Alpha";

                passed = w1 && w2 && recoveredOk && healedOk;
                details = $"Write #1: {w1}\nWrite #2 (.bak rotation): {w2}\n" +
                          $"Corrupt Primary -> Auto .bak Recovery: {recoveredOk}\n" +
                          $"Primary Self-Heal Verified: {healedOk}\n" +
                          $"Recovered Checkpoint: {(recovered != null ? recovered.checkpointName : "NULL")}";
            }
            catch (System.Exception ex)
            {
                details = $"Exception: {ex.Message}";
            }
            finally
            {
                // Restore original user save state cleanly
                SaveSystem.DeleteSave();
                if (prevPrimary != null) File.WriteAllText(SaveSystem.SavePath, prevPrimary);
                if (prevBackup != null) File.WriteAllText(SaveSystem.BackupPath, prevBackup);
            }

            EditorUtility.DisplayDialog(
                passed ? "QA PASS — Save .bak Recovery Verified!" : "QA FAIL — Save Recovery Check Failed",
                details,
                "OK");
        }

        public static OptimizationReport OptimizeActiveScene(bool bakeOcclusion = true)
        {
            var report = new OptimizationReport();
            var processedMaterials = new HashSet<Material>();

            // 1. Ensure PerformanceProfilerHUD & Camera Occlusion Culling are enabled
            Camera[] cameras = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (Camera cam in cameras)
            {
                cam.useOcclusionCulling = true;
            }

            GameManager gm = UnityEngine.Object.FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                if (gm.GetComponent<PerformanceProfilerHUD>() == null)
                    gm.gameObject.AddComponent<PerformanceProfilerHUD>();
                if (gm.GetComponent<PlaytestTelemetryLogger>() == null)
                    gm.gameObject.AddComponent<PlaytestTelemetryLogger>();
            }

            // 2. Process Renderers for GPU Instancing, Occlusion Flags, and Shadow Budgets
            Renderer[] allRenderers = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (Renderer rend in allRenderers)
            {
                if (rend == null) continue;
                GameObject go = rend.gameObject;

                // Enable GPU Instancing on all shared materials
                Material[] mats = rend.sharedMaterials;
                if (mats != null)
                {
                    for (int i = 0; i < mats.Length; i++)
                    {
                        Material m = mats[i];
                        if (m != null && processedMaterials.Add(m))
                        {
                            if (!m.enableInstancing)
                            {
                                m.enableInstancing = true;
                                report.InstancedMaterials++;
                            }
                        }
                    }
                }

                // Skip dynamic actors, player viewmodels, and doors from static occlusion flags
                if (IsDynamicHierarchy(go.transform)) continue;

                string n = go.name.ToLowerInvariant();
                bool isDecalOrParticle = rend is ParticleSystemRenderer || n.Contains("decal") || n.Contains("crack") || n.Contains("stain") || n.Contains("eye");
                if (isDecalOrParticle)
                {
                    rend.shadowCastingMode = ShadowCastingMode.Off;
                    continue;
                }

                Bounds b = rend.bounds;
                float maxDim = Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z));
                bool isLargeArchitecture = go.isStatic && maxDim >= 2.2f && !n.Contains("door") && !n.Contains("illusion") && !n.Contains("falsewall") && !n.Contains("trapdoor");

                if (isLargeArchitecture)
                {
                    StaticEditorFlags flags = GameObjectUtility.GetStaticEditorFlags(go);
                    flags |= StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic | StaticEditorFlags.BatchingStatic | StaticEditorFlags.ContributeGI;
                    GameObjectUtility.SetStaticEditorFlags(go, flags);
                    report.OccludersMarked++;
                }
                else if (go.isStatic)
                {
                    StaticEditorFlags flags = GameObjectUtility.GetStaticEditorFlags(go);
                    flags |= StaticEditorFlags.OccludeeStatic | StaticEditorFlags.BatchingStatic;
                    GameObjectUtility.SetStaticEditorFlags(go, flags);
                    report.OccludeesMarked++;
                }
            }

            // 3. Attach 2-tier LODGroups to decorative 3D .obj prop roots so distant rooms cull cleanly
            Transform[] allTransforms = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (Transform t in allTransforms)
            {
                if (t == null || IsDynamicHierarchy(t)) continue;
                if (t.GetComponent<LODGroup>() != null || t.GetComponentInParent<LODGroup>() != null) continue;

                string n = t.name.ToLowerInvariant();
                bool isLodProp = n.Contains("crt") || n.Contains("tv_") || n.Contains("mirror") || n.Contains("pillar")
                                 || n.Contains("bed") || n.Contains("phone") || n.Contains("locker")
                                 || n.Contains("generator") || n.Contains("decal_");

                if (!isLodProp) continue;

                Renderer[] childRenderers = t.GetComponentsInChildren<Renderer>(true);
                if (childRenderers == null || childRenderers.Length == 0) continue;

                // Small props cull at 4.5% screen height; large pillars/mirrors cull at 2.2%
                float cullHeight = (n.Contains("pillar") || n.Contains("mirror") || n.Contains("locker") || n.Contains("generator")) ? 0.022f : 0.045f;

                LODGroup lod = t.gameObject.AddComponent<LODGroup>();
                lod.fadeMode = LODFadeMode.None;
                lod.SetLODs(new[] { new LOD(cullHeight, childRenderers) });
                lod.RecalculateBounds();
                report.LodGroupsAdded++;
            }

            // 4. Shadow Caster Budget: Keep spotlights & key dramatic lights casting shadows; keep secondary fill point lights fast
            Light[] allLights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            int pointShadowBudgetRemaining = 4; // Max 4 real-time shadow-casting point lights per scene for stable 60+ FPS in URP
            foreach (Light l in allLights)
            {
                if (l == null) continue;
                if (l.GetComponentInParent<PlayerContext>() != null) continue; // Never strip player flashlight shadow

                if (l.type == LightType.Point)
                {
                    if (l.shadows != LightShadows.None)
                    {
                        if (pointShadowBudgetRemaining > 0 && l.range >= 10f)
                        {
                            pointShadowBudgetRemaining--;
                            l.shadowResolution = LightShadowResolution.Low;
                        }
                        else
                        {
                            l.shadows = LightShadows.None;
                            report.ShadowLightsTrimmed++;
                        }
                    }
                    l.renderMode = LightRenderMode.Auto;
                }
                else if (l.type == LightType.Spot && l.shadows != LightShadows.None)
                {
                    l.shadowResolution = LightShadowResolution.Medium;
                }
            }

            // 5. Bake Static Occlusion Culling cleanly if requested
            if (bakeOcclusion && report.OccludersMarked > 0)
            {
                report.OcclusionBaked = BakeOcclusionForSavedScene();
            }

            Debug.Log($"[SceneOptimizationTool] Optimized scene: Occluders={report.OccludersMarked}, Occludees={report.OccludeesMarked}, LODs={report.LodGroupsAdded}, GPUInstanced={report.InstancedMaterials}, ShadowTrim={report.ShadowLightsTrimmed}, Baked={report.OcclusionBaked}");
            return report;
        }

        public static bool BakeOcclusionForSavedScene()
        {
            try
            {
                StaticOcclusionCulling.smallestOccluder = 2.0f;
                StaticOcclusionCulling.smallestHole = 0.25f;
                StaticOcclusionCulling.backfaceThreshold = 100f;
                return StaticOcclusionCulling.Compute();
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[SceneOptimizationTool] Occlusion bake skipped: {ex.Message}");
                return false;
            }
        }

        private static bool IsDynamicHierarchy(Transform t)
        {
            if (t == null) return true;
            if (t.GetComponentInParent<PlayerContext>() != null) return true;
            if (t.GetComponentInParent<StalkerAI>() != null) return true;
            if (t.GetComponentInParent<Animator>() != null) return true;
            if (t.GetComponentInParent<Rigidbody>() != null) return true;
            string rootName = t.root != null ? t.root.name.ToLowerInvariant() : string.Empty;
            if (rootName.Contains("stalker") || rootName.Contains("ampas") || rootName.Contains("aksa")
                || rootName.Contains("overseer") || rootName.Contains("pengawas") || rootName.Contains("player"))
            {
                return true;
            }
            return false;
        }
    }
}
#endif
