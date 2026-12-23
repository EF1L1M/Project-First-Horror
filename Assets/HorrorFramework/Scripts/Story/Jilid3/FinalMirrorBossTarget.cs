using UnityEngine;
using HorrorFramework.Atmosphere;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Interaction;
using HorrorFramework.Player;
using HorrorFramework.UI;

namespace HorrorFramework.Story.Jilid3
{
    /// <summary>
    /// Babak 4 Phase 2 -> Phase 3: The Final Mirror at Zero Point.
    /// Holding Interact pushes through blinding white pressure using Nara's trembling hands & weeping eyes
    /// to shatter the mirror, crack Aksa's porcelain shell, and open the Final Trilogy Ending Choice.
    /// </summary>
    public class FinalMirrorBossTarget : MonoBehaviour, IHoldInteractable
    {
        [SerializeField] private FinalAksaBossTarget aksaBoss;
        [SerializeField] private GameObject burnedAmpasCrawling;
        [SerializeField] private float holdDuration = 3.0f;

        public float HoldDuration => holdDuration;
        public string HoldActionLabel => "MENGHANCURKAN CERMIN TERAKHIR...";

        private bool _shattered;
        private FinalEndingChoiceUI _endingUI;

        public void Configure(FinalAksaBossTarget boss, GameObject ampas)
        {
            aksaBoss = boss;
            burnedAmpasCrawling = ampas;
            if (burnedAmpasCrawling != null) burnedAmpasCrawling.SetActive(false);
        }

        private void Start()
        {
            _endingUI = FindFirstObjectByType<FinalEndingChoiceUI>();
        }

        public bool CanInteract(PlayerContext context)
        {
            return !_shattered && Jilid3StateManager.Instance != null
                   && Jilid3StateManager.Instance.CurrentAct == Jilid3Act.Act4_FinalMirrorBoss;
        }

        public string GetInteractPrompt(PlayerContext context)
        {
            return $"Tahan {InputDevicePrompt.InteractKey} — Hantam & Hancurkan Cermin Terakhir";
        }

        public void OnHoldTick(PlayerContext context, float normalizedProgress)
        {
            HorrorAtmosphereController.Instance?.TriggerCameraShake(0.18f, 0.15f + normalizedProgress * 0.25f);
        }

        public void OnHoldCancelled() { }

        public void Interact(PlayerContext context)
        {
            if (_shattered) return;
            _shattered = true;

            HorrorAudioManager.Instance?.PlayMirrorShatter();
            HorrorAtmosphereController.Instance?.TriggerWhiteFlash();
            HorrorAtmosphereController.Instance?.TriggerCameraShake(1.1f, 0.45f);
            Jilid3StateManager.Instance?.ReduceWhiteErasure(0.75f);

            if (aksaBoss != null) aksaBoss.CrackPorcelainShell();
            if (burnedAmpasCrawling != null) burnedAmpasCrawling.SetActive(true);

            // Hide all child meshes of the shattered mirror model
            foreach (var rend in GetComponentsInChildren<Renderer>(true))
            {
                rend.enabled = false;
            }

            Jilid3StateManager.Instance?.ShowSubtitle("Nara", "(Cermin hancur berkeping-keping! Cangkang Aksa retak menampakkan anak kecil gemetar, dan Ampas merangkak di sisi lain...)", 4.6f);
            Invoke(nameof(OpenFinalChoice), 3.6f);
        }

        private void OpenFinalChoice()
        {
            if (_endingUI == null) _endingUI = FindFirstObjectByType<FinalEndingChoiceUI>();
            _endingUI?.ShowFinalTrilogyChoices();
        }
    }
}
