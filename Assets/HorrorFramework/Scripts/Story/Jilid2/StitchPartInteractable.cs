using UnityEngine;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Interaction;
using HorrorFramework.Player;

namespace HorrorFramework.Story.Jilid2
{
    public enum StitchableKind
    {
        PrologueNeedleDrop,
        TremblingHand,
        WeepingEyesDoll
    }

    /// <summary>
    /// Hold-to-Stitch interactable for Jilid II Anti-Upgrades (Needle pickup, Trembling Hand, Wet Doll Weeping Eyes).
    /// </summary>
    public class StitchPartInteractable : MonoBehaviour, IHoldInteractable
    {
        [SerializeField] private StitchableKind kind = StitchableKind.TremblingHand;
        [SerializeField] private float holdDuration = 2.8f;

        public float HoldDuration => kind == StitchableKind.PrologueNeedleDrop ? 0.6f : holdDuration;
        public string HoldActionLabel => kind switch
        {
            StitchableKind.PrologueNeedleDrop => "MENGAMBIL JARUM JAHIT BESAR...",
            StitchableKind.TremblingHand => "MENJAHIT TANGAN GEMETAR KE PERGELANGAN...",
            StitchableKind.WeepingEyesDoll => "MEMELUK & MENJAHIT MATA YANG MENANGIS...",
            _ => "MENJAHIT..."
        };

        private bool _completed;
        private float _soundTick;

        public void Configure(StitchableKind k, float duration)
        {
            kind = k;
            holdDuration = duration;
        }

        public bool CanInteract(PlayerContext context)
        {
            if (_completed || Jilid2StateManager.Instance == null) return false;
            if (kind != StitchableKind.PrologueNeedleDrop && !Jilid2StateManager.Instance.HasSewingNeedle)
                return false;
            return true;
        }

        public string GetInteractPrompt(PlayerContext context)
        {
            return kind switch
            {
                StitchableKind.PrologueNeedleDrop => $"Tahan {InputDevicePrompt.InteractKey} — Ambil Jarum Jahit Besar & Kartu Ulang Tahun",
                StitchableKind.TremblingHand => $"Tahan {InputDevicePrompt.InteractKey} — Jahit Kembali Tangan Gemetar (Anti-Upgrade)",
                StitchableKind.WeepingEyesDoll => $"Tahan {InputDevicePrompt.InteractKey} — Peluk Boneka Kain & Jahit Mata yang Menangis",
                _ => InputDevicePrompt.FormatInteract("Jahit")
            };
        }

        public void OnHoldTick(PlayerContext context, float normalizedProgress)
        {
            _soundTick -= Time.deltaTime;
            if (_soundTick <= 0f)
            {
                _soundTick = 0.75f;
                if (kind == StitchableKind.WeepingEyesDoll)
                    HorrorAudioManager.Instance?.PlayChildSob(transform.position, Mathf.Lerp(0.95f, 1.08f, normalizedProgress));
                else
                    HorrorAudioManager.Instance?.PlayStitchThread(transform.position);
            }
        }

        public void OnHoldCancelled() { }

        public void Interact(PlayerContext context)
        {
            if (_completed || Jilid2StateManager.Instance == null) return;
            _completed = true;

            switch (kind)
            {
                case StitchableKind.PrologueNeedleDrop:
                    Jilid2StateManager.Instance.AcquireSewingNeedle();
                    break;
                case StitchableKind.TremblingHand:
                    Jilid2StateManager.Instance.StitchTremblingHand();
                    break;
                case StitchableKind.WeepingEyesDoll:
                    Jilid2StateManager.Instance.StitchWeepingEyes();
                    break;
            }

            gameObject.SetActive(false);
        }
    }
}
