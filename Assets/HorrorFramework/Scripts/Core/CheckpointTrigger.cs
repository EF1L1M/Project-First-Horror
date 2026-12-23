using UnityEngine;

namespace HorrorFramework.Core
{
    [RequireComponent(typeof(Collider))]
    public class CheckpointTrigger : MonoBehaviour
    {
        [SerializeField] private string checkpointId = "cp_default";
        [SerializeField] private string checkpointLabel = "Sector Checkpoint";
        [SerializeField] private bool oneShot = true;

        private bool _consumed;

        public string CheckpointId => checkpointId;

        public void Configure(string id, string label)
        {
            checkpointId = id;
            checkpointLabel = label;
        }

        public void MarkConsumed()
        {
            _consumed = true;
        }

        private void Reset()
        {
            var col = GetComponent<Collider>();
            if (col != null) col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_consumed && oneShot) return;
            if (!other.CompareTag("Player")) return;
            if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing) return;

            _consumed = true;
            GameManager.Instance.MarkCheckpointTriggered(checkpointId);
            GameManager.Instance.SaveCheckpoint(checkpointLabel);
        }
    }
}
