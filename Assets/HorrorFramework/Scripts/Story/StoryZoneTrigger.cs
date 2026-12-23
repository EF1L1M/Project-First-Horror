using UnityEngine;
using HorrorFramework.Core;

namespace HorrorFramework.Story
{
    public enum StoryTriggerKind
    {
        ReachedFloor2Escape,
        Floor1ScratchForeshadow,
        Act4RealWorldShake
    }

    [RequireComponent(typeof(Collider))]
    public class StoryZoneTrigger : MonoBehaviour
    {
        [SerializeField] private StoryTriggerKind triggerKind = StoryTriggerKind.ReachedFloor2Escape;
        private bool _consumed;

        public void Configure(StoryTriggerKind kind)
        {
            triggerKind = kind;
        }

        private void Reset()
        {
            var c = GetComponent<Collider>();
            if (c != null) c.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_consumed || !other.CompareTag("Player")) return;
            if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing) return;
            if (PorcelainStateManager.Instance == null) return;

            switch (triggerKind)
            {
                case StoryTriggerKind.ReachedFloor2Escape:
                    if (PorcelainStateManager.Instance.CurrentAct == StoryAct.Act2_DiningRoom
                        && PorcelainStateManager.Instance.DiscardedShameCount >= 2)
                    {
                        _consumed = true;
                        PorcelainStateManager.Instance.OnPlayerReachedFloor2Escape();
                    }
                    break;

                case StoryTriggerKind.Floor1ScratchForeshadow:
                    if (PorcelainStateManager.Instance.CurrentAct == StoryAct.Act2_DiningRoom)
                    {
                        _consumed = true;
                        PorcelainStateManager.Instance.ShowSubtitle("Aksa", "Ketukan dari bawah lantai? Abaikan saja. Cuma sisa kotoran yang belum terurai.", 4.8f);
                    }
                    break;

                case StoryTriggerKind.Act4RealWorldShake:
                    if (PorcelainStateManager.Instance.CurrentAct == StoryAct.Act4_PorcelainWorkshop)
                    {
                        _consumed = true;
                        PorcelainStateManager.Instance.ShowSubtitle("Nara", "(Tanganku pucat, kaku... dan ada retakan halus seperti porselen. Kenapa aku tidak bisa menangis lagi?)", 5.5f);
                    }
                    break;
            }
        }
    }
}
