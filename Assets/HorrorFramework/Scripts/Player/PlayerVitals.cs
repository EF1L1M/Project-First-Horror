using System;
using UnityEngine;
using HorrorFramework.Atmosphere;
using HorrorFramework.Audio;
using HorrorFramework.Core;

namespace HorrorFramework.Player
{
    /// <summary>
    /// Manages 3-Hit Health (with slow out-of-combat recovery + Medkit healing) and Sprint Stamina.
    /// </summary>
    public class PlayerVitals : MonoBehaviour
    {
        [Header("Health (3-Hit System)")]
        [SerializeField] private int maxHealth = 3;
        [SerializeField] private float hitInvulnerabilityDuration = 1.95f;
        [SerializeField] private float passiveRegenDelay = 16f;
        [SerializeField] private bool allowSlowRegenToTwo = true;

        [Header("Stamina (Beta.2 Balanced for Blind Playtesting)")]
        [SerializeField] private float maxStamina = 100f;
        [SerializeField] private float staminaDrainPerSecond = 21.5f;
        [SerializeField] private float staminaRegenPerSecond = 19.5f;
        [SerializeField] private float regenDelayAfterSprint = 0.9f;
        [SerializeField] private float exhaustedRecoveryThreshold = 20f;

        public int MaxHealth => maxHealth;
        public int CurrentHealth { get; private set; }
        public float MaxStamina => maxStamina;
        public float CurrentStamina { get; private set; }
        public float StaminaNormalized => maxStamina > 0f ? CurrentStamina / maxStamina : 0f;
        public float HealthNormalized => maxHealth > 0 ? (float)CurrentHealth / maxHealth : 0f;
        public bool IsExhausted { get; private set; }
        public bool IsDead => CurrentHealth <= 0;
        public bool IsInjured => CurrentHealth < maxHealth;
        public bool IsCriticallyInjured => CurrentHealth == 1;

        public event Action<int, int> OnHealthChanged;
        public event Action<float> OnStaminaChanged;
        public event Action<int> OnDamaged;
        public event Action<Vector3> OnPlayerDied;

        private float _invulnerableTimer;
        private float _timeSinceLastHit;
        private float _staminaRegenCooldown;
        private PlayerContext _context;

        private void Awake()
        {
            _context = GetComponent<PlayerContext>();
            CurrentHealth = maxHealth;
            CurrentStamina = maxStamina;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
                return;

            if (_invulnerableTimer > 0f)
                _invulnerableTimer -= Time.deltaTime;

            // Slow passive recovery from critical wound after long period of safety
            if (allowSlowRegenToTwo && CurrentHealth > 0 && CurrentHealth < maxHealth - 1)
            {
                _timeSinceLastHit += Time.deltaTime;
                if (_timeSinceLastHit >= passiveRegenDelay)
                {
                    _timeSinceLastHit = 0f;
                    Heal(1, silent: true);
                }
            }

            if (_staminaRegenCooldown > 0f)
            {
                _staminaRegenCooldown -= Time.deltaTime;
            }
            else if (CurrentStamina < maxStamina)
            {
                CurrentStamina = Mathf.Min(maxStamina, CurrentStamina + staminaRegenPerSecond * Time.deltaTime);
                if (IsExhausted && CurrentStamina >= exhaustedRecoveryThreshold)
                {
                    IsExhausted = false;
                }
                OnStaminaChanged?.Invoke(StaminaNormalized);
            }
        }

        public bool CanSprint()
        {
            return !IsExhausted && CurrentStamina > 1f;
        }

        public void ConsumeSprintStamina(float deltaTime)
        {
            CurrentStamina = Mathf.Max(0f, CurrentStamina - staminaDrainPerSecond * deltaTime);
            _staminaRegenCooldown = regenDelayAfterSprint;
            if (CurrentStamina <= 0.1f)
            {
                IsExhausted = true;
            }
            OnStaminaChanged?.Invoke(StaminaNormalized);
        }

        public bool TakeDamage(int amount, Vector3 attackerPosition, Vector3 killerLookPoint)
        {
            if (IsDead || _invulnerableTimer > 0f) return false;

            CurrentHealth = Mathf.Max(0, CurrentHealth - Mathf.Max(1, amount));
            _invulnerableTimer = hitInvulnerabilityDuration;
            _timeSinceLastHit = 0f;

            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
            OnDamaged?.Invoke(CurrentHealth);

            HorrorAtmosphereController.Instance?.TriggerDamageFlash();
            HorrorAtmosphereController.Instance?.TriggerCameraShake(0.45f, 0.32f);

            if (CurrentHealth <= 0)
            {
                OnPlayerDied?.Invoke(killerLookPoint);
                return true;
            }

            HorrorAudioManager.Instance?.PlayPlayerHurt();

            // Dramatic knockback impulse away from attacker so player can scramble to escape
            if (_context != null && _context.Controller != null)
            {
                Vector3 pushDir = transform.position - attackerPosition;
                pushDir.y = 0f;
                if (pushDir.sqrMagnitude < 0.001f) pushDir = -transform.forward;
                _context.Controller.ApplyKnockback(pushDir.normalized * 7.5f);
            }

            // Adrenaline burst of stamina on surviving a hit so blind playtesters can reach a locker or break LOS
            CurrentStamina = Mathf.Min(maxStamina, CurrentStamina + 38f);
            IsExhausted = false;
            OnStaminaChanged?.Invoke(StaminaNormalized);

            return true;
        }

        public bool Heal(int amount, bool silent = false)
        {
            if (IsDead || CurrentHealth >= maxHealth) return false;

            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + Mathf.Max(1, amount));
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

            if (!silent)
            {
                HorrorAudioManager.Instance?.PlayPickup();
                GameManager.Instance?.ShowToast("Medkit used - Health restored.");
            }
            return true;
        }

        public void RestoreState(int health, float stamina)
        {
            CurrentHealth = Mathf.Clamp(health, 1, maxHealth);
            CurrentStamina = Mathf.Clamp(stamina, 0f, maxStamina);
            IsExhausted = false;
            _invulnerableTimer = 0f;
            _timeSinceLastHit = 0f;
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
            OnStaminaChanged?.Invoke(StaminaNormalized);
        }
    }
}
