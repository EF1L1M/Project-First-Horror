using UnityEngine;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Interaction;
using HorrorFramework.Player;

namespace HorrorFramework.Story
{
    /// <summary>
    /// Basement Disposal Chute (Lubang Pembuangan) behind the kitchen door.
    /// Accepting severed shame items advances the reverse-horror illusion (Act 1) or unleashes Ampas (Act 2).
    /// </summary>
    public class DisposalChuteInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private Transform hatchLid;
        [SerializeField] private GameObject stitchedArmsVisual;

        private float _hatchOpenTimer;
        private Quaternion _closedRot;
        private Quaternion _openRot;

        public void Configure(Transform lid, GameObject arms)
        {
            hatchLid = lid;
            stitchedArmsVisual = arms;
            if (stitchedArmsVisual != null) stitchedArmsVisual.SetActive(false);
        }

        private void Awake()
        {
            if (hatchLid != null)
            {
                _closedRot = hatchLid.localRotation;
                _openRot = _closedRot * Quaternion.Euler(-75f, 0f, 0f);
            }
        }

        private void Update()
        {
            if (hatchLid == null) return;
            if (_hatchOpenTimer > 0f)
            {
                _hatchOpenTimer -= Time.deltaTime;
                hatchLid.localRotation = Quaternion.Slerp(hatchLid.localRotation, _openRot, Time.deltaTime * 8f);
            }
            else
            {
                hatchLid.localRotation = Quaternion.Slerp(hatchLid.localRotation, _closedRot, Time.deltaTime * 6f);
            }
        }

        public bool CanInteract(PlayerContext context) => true;

        public string GetInteractPrompt(PlayerContext context)
        {
            string carriedShame = FindCarriedShameId(context);
            if (!string.IsNullOrEmpty(carriedShame))
            {
                return InputDevicePrompt.FormatInteract("Buang Potongan ke Lubang Pembuangan");
            }
            return "Lubang Pembuangan Ruang Bawah Tanah (Bawa potongan rasa malu ke sini)";
        }

        public void Interact(PlayerContext context)
        {
            string carriedShame = FindCarriedShameId(context);
            if (string.IsNullOrEmpty(carriedShame))
            {
                HorrorAudioManager.Instance?.PlayDoorLocked(transform.position);
                PorcelainStateManager.Instance?.ShowSubtitle("Nara", "(Dari balik lubang gelap ini terdengar bau besi dan ketukan pelan...)", 3.5f);
                return;
            }

            context.Inventory.ConsumeItemId(carriedShame);
            _hatchOpenTimer = 1.4f;
            HorrorAudioManager.Instance?.PlayDoorCreak(transform.position);

            if (carriedShame == "shame_doll" && stitchedArmsVisual != null)
            {
                stitchedArmsVisual.SetActive(true);
                _hatchOpenTimer = 4.5f;
            }

            PorcelainStateManager.Instance?.RegisterShameDisposed(carriedShame);
        }

        private static string FindCarriedShameId(PlayerContext ctx)
        {
            if (ctx == null || ctx.Inventory == null) return null;
            if (ctx.Inventory.HasItemId("shame_tongue")) return "shame_tongue";
            if (ctx.Inventory.HasItemId("shame_doll")) return "shame_doll";
            if (ctx.Inventory.HasItemId("shame_shadow")) return "shame_shadow";
            return null;
        }
    }
}
