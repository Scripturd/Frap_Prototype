using UnityEngine;
using UnityEngine.InputSystem;

namespace Frap
{
    public class PlayerMovement
    {
        private readonly CharacterController _controller;

        private const float WalkSpeed = 12f;
        private const float ArialSpeed = 15f;
        private const float Gravity = -20f;
        private const float JumpHeight = 3f;
        private const float GroundDistance = 0.4f;
        private static readonly Vector3 GroundCheckOffset = new(0, -1, 0);

        private readonly LayerMask _groundMask;

        private Vector3 velocity;
        private bool isGrounded;

        public PlayerMovement(
            IUpdateService updateService, 
            CharacterController controller,
            LayerMask groundMask)
        {
            _controller = controller;
            _groundMask = groundMask;

            updateService.OnUpdate += OnUpdate;
        }

        private void OnUpdate()
        {
            isGrounded = Physics.CheckSphere(_controller.transform.position + GroundCheckOffset, GroundDistance, _groundMask);

            var kb = Keyboard.current;
            float x = (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
            float z = (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
            Vector3 moveDir = _controller.transform.right * x + _controller.transform.forward * z;
            moveDir = moveDir.normalized;

            // MOVE
            float speed = isGrounded ? WalkSpeed : ArialSpeed;
            _controller.Move(speed * Time.deltaTime * moveDir);

            // JUMP VELOCITY
            //if (kb.spaceKey.wasPressedThisFrame && isGrounded)
            if (kb.spaceKey.isPressed && isGrounded)
            {
                velocity.y = Mathf.Sqrt(JumpHeight * -2f * Gravity);
            }

            // GRAVITY VELOCITY
            velocity.y += Gravity * Time.deltaTime;

            // APPLY VELOCITY
            _controller.Move(velocity * Time.deltaTime);

        }
    }
}