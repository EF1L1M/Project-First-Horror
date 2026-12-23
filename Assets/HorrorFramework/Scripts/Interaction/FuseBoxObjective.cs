using System;
using System.Collections.Generic;
using UnityEngine;
using HorrorFramework.Atmosphere;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Inventory;
using HorrorFramework.Player;

namespace HorrorFramework.Interaction
{
    /// <summary>
    /// Core escape objective: insert required fuses, then pull the generator lever.
    /// Activating the generator emits a huge acoustic pulse attracting the Stalker AI and unlocks the Exit Door.
    /// </summary>
    public class FuseBoxObjective : MonoBehaviour, IInteractable
    {
        [Header("Objective Settings")]
        [SerializeField] private int requiredFuses = 3;
        [SerializeField] private float generatorNoiseRadius = 42f;

        [Header("Visual Feedback")]
        [SerializeField] private List<Renderer> fuseIndicatorRenderers = new List<Renderer>();
        [SerializeField] private List<Light> poweredEmergencyLights = new List<Light>();
        [SerializeField] private ExitDoor linkedExitDoor;

        [Header("Audio")]
        [SerializeField] private AudioSource generatorLoopSource;

        public int RequiredFuses => requiredFuses;
        public int InsertedFuses { get; private set; }
        public bool IsPowerActivated { get; private set; }

        public event Action<int, int, bool> OnProgressChanged;

        private void Start()
        {
            RefreshVisuals();
            OnProgressChanged?.Invoke(InsertedFuses, requiredFuses, IsPowerActivated);
        }

        public void Configure(int required, List<Renderer> indicators, List<Light> emergencyLights, ExitDoor exitDoor, AudioSource loopSrc)
        {
            requiredFuses = required;
            fuseIndicatorRenderers = indicators ?? new List<Renderer>();
            poweredEmergencyLights = emergencyLights ?? new List<Light>();
            linkedExitDoor = exitDoor;
            generatorLoopSource = loopSrc;
        }

        public bool CanInteract(PlayerContext context)
        {
            return !IsPowerActivated;
        }

        public string GetInteractPrompt(PlayerContext context)
        {
            if (IsPowerActivated)
                return "Generator Running";

            if (InsertedFuses >= requiredFuses)
                return InputDevicePrompt.FormatInteract("Activate Generator (LOUD!)");

            bool hasFuse = context != null && context.Inventory != null && context.Inventory.HasItemType(ItemType.Fuse);
            if (hasFuse)
                return InputDevicePrompt.FormatInteract($"Insert Fuse ({InsertedFuses}/{requiredFuses})");

            return $"Fuse Box ({InsertedFuses}/{requiredFuses}) - Need Fuse";
        }

        public void Interact(PlayerContext context)
        {
            if (IsPowerActivated || context == null || context.Inventory == null) return;

            if (InsertedFuses < requiredFuses)
            {
                if (context.Inventory.ConsumeItemType(ItemType.Fuse))
                {
                    InsertedFuses++;
                    HorrorAudioManager.Instance?.PlayFuseInsert(transform.position);
                    NoiseSystem.EmitNoise(transform.position, 10f, 0.7f, NoiseType.Door);
                    RefreshVisuals();
                    OnProgressChanged?.Invoke(InsertedFuses, requiredFuses, IsPowerActivated);

                    if (InsertedFuses >= requiredFuses)
                    {
                        GameManager.Instance?.ShowToast("All Fuses inserted! Pull the switch to start the Generator.");
                    }
                    else
                    {
                        GameManager.Instance?.ShowToast($"Fuse inserted ({InsertedFuses}/{requiredFuses}).");
                    }

                    GameManager.Instance?.SaveCheckpoint($"Fuse {InsertedFuses}/{requiredFuses}");
                }
                else
                {
                    HorrorAudioManager.Instance?.PlayDoorLocked(transform.position);
                    GameManager.Instance?.ShowToast($"You need a Fuse ({InsertedFuses}/{requiredFuses} installed).");
                }
                return;
            }

            ActivatePower(fromLoad: false);
        }

        private void ActivatePower(bool fromLoad)
        {
            IsPowerActivated = true;
            RefreshVisuals();

            if (linkedExitDoor != null)
            {
                linkedExitDoor.SetPowered(true);
            }

            if (generatorLoopSource != null)
            {
                if (generatorLoopSource.clip == null && HorrorAudioManager.Instance != null)
                {
                    generatorLoopSource.clip = HorrorAudioManager.Instance.Library.GeneratorLoop;
                }
                generatorLoopSource.loop = true;
                if (!generatorLoopSource.isPlaying && generatorLoopSource.clip != null)
                {
                    generatorLoopSource.Play();
                }
            }

            OnProgressChanged?.Invoke(InsertedFuses, requiredFuses, IsPowerActivated);

            if (!fromLoad)
            {
                HorrorAudioManager.Instance?.PlayGeneratorStart(transform.position);
                HorrorAtmosphereController.Instance?.TriggerCameraShake(0.6f, 0.2f);
                // Huge acoustic pulse immediately draws the Stalker AI!
                NoiseSystem.EmitNoise(transform.position, generatorNoiseRadius, 1.5f, NoiseType.Generator);
                GameManager.Instance?.ShowToast("GENERATOR ONLINE! The noise attracted it - get to the Exit!");
                GameManager.Instance?.SaveCheckpoint("Generator Powered");
            }
        }

        public void RestoreState(int insertedFuses, bool powerActivated)
        {
            InsertedFuses = Mathf.Clamp(insertedFuses, 0, requiredFuses);
            if (powerActivated)
            {
                ActivatePower(fromLoad: true);
            }
            else
            {
                IsPowerActivated = false;
                if (linkedExitDoor != null) linkedExitDoor.SetPowered(false);
                RefreshVisuals();
                OnProgressChanged?.Invoke(InsertedFuses, requiredFuses, IsPowerActivated);
            }
        }

        private void RefreshVisuals()
        {
            for (int i = 0; i < fuseIndicatorRenderers.Count; i++)
            {
                Renderer r = fuseIndicatorRenderers[i];
                if (r == null) continue;

                Color c = IsPowerActivated
                    ? new Color(0.15f, 1f, 0.35f)
                    : (i < InsertedFuses ? new Color(1f, 0.78f, 0.15f) : new Color(0.85f, 0.1f, 0.1f));

                if (r.material != null)
                {
                    r.material.color = c;
                    if (r.material.HasProperty("_EmissionColor"))
                    {
                        r.material.EnableKeyword("_EMISSION");
                        r.material.SetColor("_EmissionColor", c * 2.2f);
                    }
                }
            }

            foreach (Light l in poweredEmergencyLights)
            {
                if (l != null) l.enabled = IsPowerActivated;
            }
        }
    }
}
