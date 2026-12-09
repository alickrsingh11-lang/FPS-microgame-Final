using UnityEngine;
using UnityEngine.InputSystem;
using Unity.FPS.Game;

namespace Unity.FPS.Gameplay
{
    [RequireComponent(typeof(PlayerCharacterController))]
    public class PlayerDash : MonoBehaviour
    {
        [Header("Dash Settings")]
        [Tooltip("Burst speed added when dashing")]
        public float DashForce = 25f;
        [Tooltip("Cooldown in seconds between dashes")]
        public float DashCooldown = 2f;

        [Header("Audio")]
        public AudioClip DashSfx;

        PlayerCharacterController m_PlayerController;
        AudioSource m_AudioSource;
        float m_LastDashTime = -10f;

        void Start()
        {
            m_PlayerController = GetComponent<PlayerCharacterController>();
            m_AudioSource = GetComponent<AudioSource>();
        }

        void Update()
        {
            if (m_PlayerController.IsDead || Keyboard.current == null)
                return;

            // Check cooldown and E key input via the new Input System
            if (Keyboard.current.eKey.wasPressedThisFrame && Time.time >= m_LastDashTime + DashCooldown)
            {
                PerformDash();
            }
        }

        void PerformDash()
        {
            m_LastDashTime = Time.time;

            // Dash in current movement direction, or forward if standing still
            Vector3 dashDirection = new Vector3(m_PlayerController.CharacterVelocity.x, 0f, m_PlayerController.CharacterVelocity.z);
            if (dashDirection.sqrMagnitude < 0.1f)
            {
                dashDirection = transform.forward;
            }
            dashDirection.Normalize();

            // Apply horizontal burst + slight upward hop to prevent ground friction drag
            Vector3 dashVector = (dashDirection * DashForce) + (Vector3.up * 2f);
            m_PlayerController.AddImpactVelocity(dashVector);

            if (DashSfx && m_AudioSource)
            {
                m_AudioSource.PlayOneShot(DashSfx);
            }
        }
    }
}
