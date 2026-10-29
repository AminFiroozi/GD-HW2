using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    public class InputReader : MonoBehaviour
    {
        public event Action MoveLeftPressed;
        public event Action MoveRightPressed;
        public event Action PausePressed;

        public bool SpeedUpHeld { get; private set; }
        public bool SpeedDownHeld { get; private set; }

        private PlayerControls controls;

        private void Awake()
        {
            controls = new PlayerControls();
        }

        private void OnEnable()
        {
            controls.Player.Enable();
            controls.Player.MoveLeft.performed += OnMoveLeft;
            controls.Player.MoveRight.performed += OnMoveRight;
            controls.Player.Pause.performed += OnPause;
            controls.Player.SpeedUp.performed += OnSpeedUpStarted;
            controls.Player.SpeedUp.canceled += OnSpeedUpEnded;
            controls.Player.SpeedDown.performed += OnSpeedDownStarted;
            controls.Player.SpeedDown.canceled += OnSpeedDownEnded;
        }

        private void OnDisable()
        {
            controls.Player.MoveLeft.performed -= OnMoveLeft;
            controls.Player.MoveRight.performed -= OnMoveRight;
            controls.Player.Pause.performed -= OnPause;
            controls.Player.SpeedUp.performed -= OnSpeedUpStarted;
            controls.Player.SpeedUp.canceled -= OnSpeedUpEnded;
            controls.Player.SpeedDown.performed -= OnSpeedDownStarted;
            controls.Player.SpeedDown.canceled -= OnSpeedDownEnded;
            controls.Player.Disable();
            SpeedUpHeld = false;
            SpeedDownHeld = false;
        }

        private void OnMoveLeft(InputAction.CallbackContext context) => MoveLeftPressed?.Invoke();
        private void OnMoveRight(InputAction.CallbackContext context) => MoveRightPressed?.Invoke();
        private void OnPause(InputAction.CallbackContext context) => PausePressed?.Invoke();
        private void OnSpeedUpStarted(InputAction.CallbackContext context) => SpeedUpHeld = true;
        private void OnSpeedUpEnded(InputAction.CallbackContext context) => SpeedUpHeld = false;
        private void OnSpeedDownStarted(InputAction.CallbackContext context) => SpeedDownHeld = true;
        private void OnSpeedDownEnded(InputAction.CallbackContext context) => SpeedDownHeld = false;
    }
}
