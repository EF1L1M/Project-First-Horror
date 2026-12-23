using UnityEngine;
using UnityEngine.AI;
using HorrorFramework.Core;

namespace HorrorFramework.Audio
{
    /// <summary>
    /// Plays 3D spatialized footsteps for Ampas, Stalker, and Overseer Mannequins
    /// synchronized with NavMeshAgent speed, dynamically detecting the surface beneath their feet
    /// (Concrete/Wood/Metal/Water/Mud/Marble) and routing through the SFX AudioMixerGroup!
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class StalkerFootstepAudio : MonoBehaviour
    {
        [SerializeField] private FootstepSurface defaultSurface = FootstepSurface.Mud;
        [SerializeField] private bool detectFloorSurfaceDynamically = true;
        [SerializeField] private float stepStrideMeters = 1.65f;
        [SerializeField] private float baseVolume = 0.85f;
        [SerializeField] private float pitchMin = 0.72f;
        [SerializeField] private float pitchMax = 0.88f;
        [SerializeField] private float maxHearDistance = 26f;

        private NavMeshAgent _agent;
        private AudioSource _source;
        private float _distanceAccum;

        public void Configure(FootstepSurface style, float stride = 1.65f, float minPitch = 0.72f, float maxPitch = 0.88f)
        {
            defaultSurface = style;
            stepStrideMeters = stride;
            pitchMin = minPitch;
            pitchMax = maxPitch;
        }

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _source = gameObject.AddComponent<AudioSource>();
            _source.spatialBlend = 1f;
            _source.rolloffMode = AudioRolloffMode.Logarithmic;
            _source.minDistance = 2.2f;
            _source.maxDistance = maxHearDistance;
            _source.dopplerLevel = 0f;
            _source.playOnAwake = false;
        }

        private void Start()
        {
            if (HorrorAudioManager.Instance != null && HorrorAudioManager.Instance.SfxMixerGroup != null)
            {
                _source.outputAudioMixerGroup = HorrorAudioManager.Instance.SfxMixerGroup;
            }
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
                return;
            if (_agent == null || !_agent.isOnNavMesh || _agent.isStopped) return;

            float speed = _agent.velocity.magnitude;
            if (speed < 0.25f) return;

            _distanceAccum += speed * Time.deltaTime;
            if (_distanceAccum >= stepStrideMeters)
            {
                _distanceAccum = 0f;
                PlayStep(speed > 4.0f);
            }
        }

        private FootstepSurface DetectSurfaceUnderEnemy()
        {
            if (!detectFloorSurfaceDynamically) return defaultSurface;

            if (Physics.Raycast(transform.position + Vector3.up * 0.35f, Vector3.down, out RaycastHit hit, 1.5f, ~0, QueryTriggerInteraction.Collide))
            {
                var tag = hit.collider.GetComponentInParent<SurfaceMaterialTag>();
                if (tag != null) return tag.SurfaceType;

                string n = hit.collider.name.ToLowerInvariant();
                if (n.Contains("water") || n.Contains("pool")) return FootstepSurface.Water;
                if (n.Contains("mud") || n.Contains("pit")) return FootstepSurface.Mud;
                if (n.Contains("wood") || n.Contains("f1_floor") || n.Contains("ramp")) return FootstepSurface.Wood;
                if (n.Contains("marble") || n.Contains("cat_") || n.Contains("f3_")) return FootstepSurface.Marble;
                if (n.Contains("metal")) return FootstepSurface.Metal;
            }
            return defaultSurface;
        }

        private void PlayStep(bool heavyRun)
        {
            if (HorrorAudioManager.Instance == null) return;
            FootstepSurface surf = DetectSurfaceUnderEnemy();
            AudioClip clip = HorrorAudioManager.Instance.Library.GetSurfaceFootstep(surf, heavyRun);
            if (clip == null) return;

            _source.pitch = Random.Range(pitchMin, pitchMax) + (heavyRun ? 0.06f : 0f);
            _source.PlayOneShot(clip, (heavyRun ? baseVolume : baseVolume * 0.72f) * SettingsManager.SfxVolume);
        }
    }
}
