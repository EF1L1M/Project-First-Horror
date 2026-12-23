using UnityEngine;
using HorrorFramework.Input;
using HorrorFramework.Inventory;

namespace HorrorFramework.Player
{
    /// <summary>
    /// Central facade linking all player subsystems so interactables, AI, and UI
    /// do not rely on fragile GetComponent chains.
    /// </summary>
    public class PlayerContext : MonoBehaviour
    {
        [SerializeField] private Camera playerCamera;
        [SerializeField] private PlayerInputHandler inputHandler;
        [SerializeField] private FirstPersonController controller;
        [SerializeField] private PlayerVitals vitals;
        [SerializeField] private FlashlightController flashlight;
        [SerializeField] private InventorySystem inventory;
        [SerializeField] private PlayerHidingController hiding;
        [SerializeField] private PlayerInteractor interactor;

        public Camera PlayerCamera => playerCamera;
        public PlayerInputHandler Input => inputHandler;
        public FirstPersonController Controller => controller;
        public PlayerVitals Vitals => vitals;
        public FlashlightController Flashlight => flashlight;
        public InventorySystem Inventory => inventory;
        public PlayerHidingController Hiding => hiding;
        public PlayerInteractor Interactor => interactor;

        public Vector3 EyePosition => playerCamera != null
            ? playerCamera.transform.position
            : transform.position + Vector3.up * 1.55f;

        private void Awake()
        {
            if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>();
            if (inputHandler == null) inputHandler = GetComponent<PlayerInputHandler>();
            if (controller == null) controller = GetComponent<FirstPersonController>();
            if (vitals == null) vitals = GetComponent<PlayerVitals>();
            if (flashlight == null) flashlight = GetComponentInChildren<FlashlightController>();
            if (inventory == null) inventory = GetComponent<InventorySystem>();
            if (hiding == null) hiding = GetComponent<PlayerHidingController>();
            if (interactor == null) interactor = GetComponent<PlayerInteractor>();
        }

        public void ConfigureReferences(
            Camera cam,
            PlayerInputHandler input,
            FirstPersonController ctrl,
            PlayerVitals vit,
            FlashlightController lightCtrl,
            InventorySystem inv,
            PlayerHidingController hideCtrl,
            PlayerInteractor interactCtrl)
        {
            playerCamera = cam;
            inputHandler = input;
            controller = ctrl;
            vitals = vit;
            flashlight = lightCtrl;
            inventory = inv;
            hiding = hideCtrl;
            interactor = interactCtrl;
        }
    }
}
