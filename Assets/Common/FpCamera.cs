using UnityEngine;
using UnityEngine.InputSystem;

namespace Frap
{
    public class FpCamera
    {
        private const int MouseSensitivity = 75;
        private const float MaxXRot = 90f;
        private const float MinXRot = -90f;

        private readonly Camera _cam;
        private readonly Transform _player;

        private float xRot = 0f;
        private float yRot = 0f;

        public FpCamera(IUpdateService updateService, Camera cam, Transform player)
        {
            _cam = cam;
            _player = player;

            Cursor.lockState = CursorLockMode.Locked;

            updateService.OnUpdate += OnUpdate;
        }

        private void OnUpdate()
        {
            float fov = _cam.fieldOfView;
            Vector2 mouseDelta = Mouse.current.delta.ReadValue() * 0.1f;
            float mouseX = mouseDelta.x * (MouseSensitivity / (75 / fov)) * Time.deltaTime;
            float mouseY = mouseDelta.y * (MouseSensitivity / (75 / fov)) * Time.deltaTime;

            xRot -= mouseY;
            xRot = Mathf.Clamp(xRot, MinXRot, MaxXRot);

            yRot += mouseX;

            _cam.transform.localEulerAngles = new(xRot, 0, 0);
            _player.localEulerAngles = new(0, yRot, 0);
        }
    }
}