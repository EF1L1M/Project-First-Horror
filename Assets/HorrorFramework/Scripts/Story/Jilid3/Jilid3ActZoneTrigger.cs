using UnityEngine;
using HorrorFramework.Core;

namespace HorrorFramework.Story.Jilid3
{
    [RequireComponent(typeof(Collider))]
    public class Jilid3ActZoneTrigger : MonoBehaviour
    {
        [SerializeField] private Jilid3Act targetAct = Jilid3Act.Act2_HospitalWard;
        private bool _consumed;

        public void Configure(Jilid3Act act)
        {
            targetAct = act;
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
            if (Jilid3StateManager.Instance == null) return;

            if (Jilid3StateManager.Instance.CurrentAct < targetAct)
            {
                _consumed = true;
                Jilid3StateManager.Instance.SetAct(targetAct);
                GameManager.Instance.SaveCheckpoint($"Jilid III - {targetAct}");
            }
        }
    }
}
