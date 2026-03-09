using FpsTemplate.Components;
using UnityEngine;

namespace FpsTemplate.Entities
{
    public interface IMovementComponent : IComponent
    {
        void UpdateBehaviour(ProjectInputActions.CharacterActions characterActions);
    }

    public class MovementComponent : BaseComponent, IMovementComponent
    {
        [SerializeField] private CharacterController characterController;
        [SerializeField] private Transform cameraTransform;

        [Header("Movement Settings")]
        [SerializeField] private float maxSpeed = 6.35f; // Approx 250 units in CS (1 unit = 1 inch, 250 inches = 6.35m)
        [SerializeField] private float acceleration = 35f; // Tuned for snappy movement
        [SerializeField] private float friction = 6f; // Ground friction
        [SerializeField] private float stopSpeed = 2f; // Minimum speed to apply friction
        [SerializeField] private float gravity = 20f;
        [SerializeField] private float jumpHeight = 1.2f; // Approx 45-50 units in CS
        [SerializeField] private float airAcceleration = 150f; // Higher air control
        [SerializeField] private float airMaxSpeed = 0.75f; // Cap on air strafing speed gain

        [Header("Look Settings")]
        [SerializeField] private float sensitivity = 0.1f;
        [SerializeField] private float maxLookAngle = 89f;

        private Vector3 _velocity;
        private bool _isGrounded;
        private float _pitch;

        public void UpdateBehaviour(ProjectInputActions.CharacterActions characterActions)
        {
            if (characterController == null) return;

            _isGrounded = characterController.isGrounded;
            Vector2 input = characterActions.Move.ReadValue<Vector2>();
            Vector2 lookInput = characterActions.Look.ReadValue<Vector2>();
            bool jump = characterActions.Jump.WasPressedThisFrame();

            // Rotation Logic
            HandleRotation(lookInput);

            // Apply Gravity
            if (_isGrounded && _velocity.y < 0)
            {
                _velocity.y = -2f; // Small downward force to keep grounded
            }

            // Movement Logic
            // Important: Movement direction is relative to the character's current rotation (transform.forward/right)
            // This is key for air strafing - turning the mouse changes the wishDir relative to velocity
            Vector3 wishDir = transform.right * input.x + transform.forward * input.y;
            wishDir.y = 0; // Keep movement horizontal
            
            // Normalize wishDir but keep magnitude if less than 1 (for analog sticks)
            float wishSpeed = wishDir.magnitude * maxSpeed;
            if (wishDir.magnitude > 0)
                wishDir.Normalize();

            if (_isGrounded)
            {
                ApplyFriction();
                Accelerate(wishDir, wishSpeed, acceleration);

                if (jump)
                {
                    _velocity.y = Mathf.Sqrt(2 * gravity * jumpHeight);
                }
            }
            else
            {
                // Air movement
                AirAccelerate(wishDir, wishSpeed, airAcceleration);
            }

            // Apply Gravity
            _velocity.y -= gravity * Time.deltaTime;

            // Move Character
            characterController.Move(_velocity * Time.deltaTime);
        }

        private void HandleRotation(Vector2 lookInput)
        {
            // Horizontal rotation (Yaw) - rotates the character body
            transform.Rotate(Vector3.up * (lookInput.x * sensitivity));

            // Vertical rotation (Pitch) - rotates the camera
            if (cameraTransform != null)
            {
                _pitch -= lookInput.y * sensitivity;
                _pitch = Mathf.Clamp(_pitch, -maxLookAngle, maxLookAngle);
                cameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            }
        }

        private void ApplyFriction()
        {
            Vector3 vec = _velocity;
            vec.y = 0;
            float speed = vec.magnitude;
            float drop = 0;

            if (_isGrounded)
            {
                float control = (speed < stopSpeed) ? stopSpeed : speed;
                drop += control * friction * Time.deltaTime;
            }

            float newSpeed = speed - drop;
            if (newSpeed < 0) newSpeed = 0;
            if (speed > 0) newSpeed /= speed;

            _velocity.x *= newSpeed;
            _velocity.z *= newSpeed;
        }

        private void Accelerate(Vector3 wishDir, float wishSpeed, float accel)
        {
            float currentSpeed = Vector3.Dot(_velocity, wishDir);
            float addSpeed = wishSpeed - currentSpeed;

            if (addSpeed <= 0) return;

            float accelSpeed = accel * wishSpeed * Time.deltaTime; // CS-style acceleration depends on max speed
            
            // Cap acceleration
            if (accelSpeed > addSpeed)
                accelSpeed = addSpeed;

            _velocity.x += accelSpeed * wishDir.x;
            _velocity.z += accelSpeed * wishDir.z;
        }

        private void AirAccelerate(Vector3 wishDir, float wishSpeed, float accel)
        {
            float currentSpeed = Vector3.Dot(_velocity, wishDir);
            float addSpeed = wishSpeed - currentSpeed;

            if (addSpeed <= 0) return;

            // Cap air acceleration speed
            float airCap = airMaxSpeed * maxSpeed; // Usually 30 units in CS
            if (wishSpeed > airCap) wishSpeed = airCap;
            
            float accelSpeed = accel * wishSpeed * Time.deltaTime;

            if (accelSpeed > addSpeed)
                accelSpeed = addSpeed;

            _velocity.x += accelSpeed * wishDir.x;
            _velocity.z += accelSpeed * wishDir.z;
        }
    }
}
