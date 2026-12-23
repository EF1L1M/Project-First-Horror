using System.Collections.Generic;
using UnityEngine;
using HorrorFramework.Atmosphere;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Interaction;
using HorrorFramework.Player;

namespace HorrorFramework.Story.Jilid2
{
    /// <summary>
    /// Babak 4 Climax at the White Cathedral Altar:
    /// 1. Jendela Mata reveals Aksa's social success & cold severing of Nara's Red Cord of affection.
    /// 2. Tall porcelain Aksa calmly initiates "Prosedur Pembakaran" (Api Putih).
    /// 3. Secret Jilid III Foreshadowing: if Tear Vision is active when Aksa pulls the lever,
    ///    Aksa's hand trembles and a frightened child whimpering is heard behind the locked Throne Door!
    /// 4. Floor collapses -> Ampas shields Nara -> hard cut to Real-World Classroom Fracture Epilogue.
    /// </summary>
    public class AksaCathedralClimax : MonoBehaviour, IInteractable
    {
        [SerializeField] private GameObject redBondCordMesh;
        [SerializeField] private GameObject aksaTallModel;
        [SerializeField] private Transform aksaLeverHand;
        [SerializeField] private Transform sterilizationLever;
        [SerializeField] private Transform lockedThroneDoorPos;
        [SerializeField] private List<GameObject> whiteFirePillars = new List<GameObject>();
        [SerializeField] private GameObject collapseFloorMesh;

        private bool _sequenceStarted;
        private bool _foreshadowDiscovered;
        private bool _leverPhaseActive;
        private Vector3 _aksaHandBasePos;

        public void Configure(
            GameObject redCord,
            GameObject aksaModel,
            Transform leverHand,
            Transform lever,
            Transform throneDoor,
            List<GameObject> firePillars,
            GameObject collapseFloor)
        {
            redBondCordMesh = redCord;
            aksaTallModel = aksaModel;
            aksaLeverHand = leverHand;
            sterilizationLever = lever;
            lockedThroneDoorPos = throneDoor;
            whiteFirePillars = firePillars ?? new List<GameObject>();
            collapseFloorMesh = collapseFloor;
        }

        private void Start()
        {
            if (aksaTallModel != null) aksaTallModel.SetActive(false);
            foreach (var p in whiteFirePillars)
            {
                if (p != null) p.SetActive(false);
            }
            if (aksaLeverHand != null) _aksaHandBasePos = aksaLeverHand.localPosition;
        }

        private void Update()
        {
            if (!_leverPhaseActive) return;

            // Secret Jilid III Foreshadowing check when player watches Aksa with Tear Vision ON!
            bool tearOn = Jilid2StateManager.Instance != null && Jilid2StateManager.Instance.TearVisionActive;
            if (tearOn)
            {
                if (aksaLeverHand != null)
                {
                    aksaLeverHand.localPosition = _aksaHandBasePos + Random.insideUnitSphere * 0.045f;
                }

                if (!_foreshadowDiscovered)
                {
                    _foreshadowDiscovered = true;
                    Vector3 doorPos = lockedThroneDoorPos != null ? lockedThroneDoorPos.position : transform.position + Vector3.forward * 4f;
                    HorrorAudioManager.Instance?.PlayChildSob(doorPos, 1.12f);
                    GameManager.Instance?.ShowToast("[RAHASIA JILID III TERUNGKAP] Tangan Aksa gemetar — ada tangisan anak kecil di balik pintu takhtanya!");
                }
            }
        }

        public bool CanInteract(PlayerContext context)
        {
            return !_sequenceStarted && Jilid2StateManager.Instance != null
                   && Jilid2StateManager.Instance.CurrentAct >= Jilid2Act.Act3_WhiteCathedral;
        }

        public string GetInteractPrompt(PlayerContext context)
        {
            return InputDevicePrompt.FormatInteract("Tatap Jendela Mata (Lihat Dunia Nyata)");
        }

        public void Interact(PlayerContext context)
        {
            if (_sequenceStarted) return;
            _sequenceStarted = true;

            Jilid2StateManager.Instance?.SetAct(Jilid2Act.Act4_AltarSterilization);
            Jilid2StateManager.Instance?.ShowSubtitle("Nara", "(Jendela Mata... tubuh remajaku berprestasi, tenang, dikagumi semua guru dan teman di sekolah...)", 4.6f);

            Invoke(nameof(Beat2MotherAndFriend), 4.8f);
            Invoke(nameof(Beat3CutRedCord), 9.8f);
            Invoke(nameof(Beat4AksaAppears), 14.2f);
            Invoke(nameof(Beat5PullSterilizationLever), 19.6f);
            Invoke(nameof(Beat6CollapseAndAmpasShield), 23.6f);
            Invoke(nameof(Beat7CutToClassroom), 25.8f);
        }

        private void Beat2MotherAndFriend()
        {
            Jilid2StateManager.Instance?.ShowSubtitle("Ibu", "\"Nara, ibu dengar dari temanmu matamu tampak kosong sekali... kamu benar-benar baik-baik saja, Nak?\"", 4.8f);
        }

        private void Beat3CutRedCord()
        {
            HorrorAudioManager.Instance?.PlayScissorSnip(transform.position);
            if (redBondCordMesh != null) redBondCordMesh.SetActive(false);
            HorrorAtmosphereController.Instance?.TriggerCameraShake(0.45f, 0.2f);
            Jilid2StateManager.Instance?.ShowSubtitle("Aksa", "(Aksa tersenyum sopan, memutus kontak mereka, lalu menggunting Tali Merah kasih sayang dan membuangnya ke lubang.)", 4.4f);
        }

        private void Beat4AksaAppears()
        {
            if (aksaTallModel != null) aksaTallModel.SetActive(true);
            _leverPhaseActive = true;
            HorrorAudioManager.Instance?.PlayOverseerAlarm(transform.position);
            Jilid2StateManager.Instance?.ShowSubtitle("Aksa", "Mengunci ruang bawah tanah enam tahun lalu adalah kesalahanku karena terlalu berbelas kasihan. Infeksi ini harus disterilisasi total.", 5.2f);
        }

        private void Beat5PullSterilizationLever()
        {
            _leverPhaseActive = false;
            if (sterilizationLever != null) sterilizationLever.localRotation = Quaternion.Euler(52f, 0f, 0f);
            foreach (var p in whiteFirePillars)
            {
                if (p != null) p.SetActive(true);
            }
            HorrorAudioManager.Instance?.PlayWhiteFireRoar();
            HorrorAtmosphereController.Instance?.TriggerWhiteFlash();
            HorrorAtmosphereController.Instance?.TriggerCameraShake(3.2f, 0.35f);
            Jilid2StateManager.Instance?.ShowSubtitle("Aksa", "[PROSEDUR PEMBAKARAN AKTIF — API PUTIH MENGALIR KE RUANG BAWAH TANAH]", 4.0f);
        }

        private void Beat6CollapseAndAmpasShield()
        {
            if (collapseFloorMesh != null) collapseFloorMesh.SetActive(false);
            HorrorAudioManager.Instance?.PlayPitFallImpact();
            Jilid2StateManager.Instance?.ShowSubtitle("Ampas", "(Di tengah kejatuhan, lengan Ampas yang hangus memelukmu erat sebagai perisai, menembus dinding terluar Rumah Pikiran!)", 3.2f);
        }

        private void Beat7CutToClassroom()
        {
            Jilid2StateManager.Instance?.EnterClassroomEpilogue();
        }
    }
}
