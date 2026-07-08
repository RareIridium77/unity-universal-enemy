using UnityEngine;
using UnEnemySystem.Interfaces;
using UnEnemySystem.Interfaces.Damage;
using UnEnemySystem.Unity.Extensions;

namespace UnEnemySystem.Demo
{
    [RequireComponent(typeof(CharacterController))]
    public class UnPlayer : MonoBehaviour, IDamageable, IDamageCauser
    {
        /// Stupid ahh player
        /// Controlable
        /// Damageable, Damage causer (can't cause now, no attack function)
        /// No camera controls
        
        public float Speed = 2f;
        public float MouseSensitivity = 120f;
        public float MaxHealth = 100f;

        private CharacterController characterController;
        private float currentHealth;
        private float verticalVelocity;
        private Vector3 startPosition;

        public Vec3? Position => transform.position.ToVec3();

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            currentHealth = MaxHealth;
            startPosition = transform.position;
        }

        private void Update()
        {
            Move();
            Rotate();
        }

        public void TakeDamage(DamageContext context)
        {
            currentHealth = Mathf.Max(0f, currentHealth - context.DamageAmount);
            Debug.Log($"Player health: {currentHealth}");

            if (currentHealth <= 0f)
                Respawn();
        }

        private void Move()
        {
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");

            Vector3 moveDirection = transform.right * horizontal + transform.forward * vertical;

            if (characterController.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -1f;

            verticalVelocity += Physics.gravity.y * Time.deltaTime;

            Vector3 velocity = moveDirection * Speed;
            velocity.y = verticalVelocity;

            characterController.Move(velocity * Time.deltaTime);
        }

        private void Rotate()
        {
            float mouseX = Input.GetAxis("Mouse X") * MouseSensitivity * Time.deltaTime;
            transform.Rotate(Vector3.up * mouseX);
        }

        private void Respawn()
        {
            characterController.enabled = false;
            transform.position = startPosition;
            characterController.enabled = true;

            currentHealth = MaxHealth;
            verticalVelocity = 0f;
        }
    }
}
