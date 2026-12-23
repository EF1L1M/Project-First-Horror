using UnityEngine;
using HorrorFramework.Atmosphere;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Interaction;
using HorrorFramework.Player;

namespace HorrorFramework.Story.Jilid3
{
    /// <summary>
    /// Babak 4 Phase 1: Perfect Porcelain Aksa holding the Surgical Scissors.
    /// Attempting to attack/cut Aksa backfires — Aksa regenerates stronger and triggers
    /// a White Erasure wave stripping HUD UI, teaching the player not to repeat Jilid I's sin.
    /// </summary>
    public class FinalAksaBossTarget : MonoBehaviour, IInteractable
    {
        [SerializeField] private Transform porcelainShell;
        [SerializeField] private GameObject childInsideVisual;

        private bool _mirrorShattered;
        private float _pulseTimer = 5f;
        private int _attackAttempts;

        public void Configure(Transform shell, GameObject childInside)
        {
            porcelainShell = shell;
            childInsideVisual = childInside;
            if (childInsideVisual != null) childInsideVisual.SetActive(false);
        }

        private void Update()
        {
            if (_mirrorShattered) return;
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
                return;
            if (Jilid3StateManager.Instance == null || Jilid3StateManager.Instance.CurrentAct != Jilid3Act.Act4_FinalMirrorBoss)
                return;

            // Periodic White Erasure pulse stripping colors & UI during Phase 1
            _pulseTimer -= Time.deltaTime;
            if (_pulseTimer <= 0f)
            {
                _pulseTimer = 6.5f;
                Jilid3StateManager.Instance.PushWhiteErasure(0.82f);
                HorrorAudioManager.Instance?.PlayWhiteFireRoar();
            }
        }

        public void CrackPorcelainShell()
        {
            _mirrorShattered = true;
            if (porcelainShell != null) porcelainShell.localScale *= 0.65f;
            if (childInsideVisual != null) childInsideVisual.SetActive(true);
        }

        public bool CanInteract(PlayerContext context)
        {
            return !_mirrorShattered && Jilid3StateManager.Instance != null
                   && Jilid3StateManager.Instance.CurrentAct == Jilid3Act.Act4_FinalMirrorBoss;
        }

        public string GetInteractPrompt(PlayerContext context)
        {
            return InputDevicePrompt.FormatInteract("Serang / Potong Aksa (Peringatan: Akan Mengulangi Dosa Jilid I!)");
        }

        public void Interact(PlayerContext context)
        {
            if (_mirrorShattered) return;
            _attackAttempts++;

            // Regenerates larger & triggers stronger White Erasure!
            if (porcelainShell != null)
            {
                porcelainShell.localScale *= 1.08f;
            }
            HorrorAudioManager.Instance?.PlayGlassShard(transform.position);
            HorrorAtmosphereController.Instance?.TriggerWhiteFlash();
            Jilid3StateManager.Instance?.PushWhiteErasure(0.95f);

            Jilid3StateManager.Instance?.ShowSubtitle("Aksa",
                _attackAttempts == 1
                    ? "Memotongku hanya membuat cangkang porselen ini semakin keras! Berhentilah memutilasi dirimu — lihat ke CERMIN TERAKHIR!"
                    : "Kau tidak bisa menyembuhkan luka dengan membuangku! Hancurkan CERMIN RAKSASA di belakangku!",
                5.2f);
        }
    }
}
