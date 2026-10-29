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
        }

        private void OnDisable()
        {
            controls.Player.MoveLeft.performed -= OnMoveLeft;
            controls.Player.MoveRight.performed -= OnMoveRight;
            controls.Player.Pause.performed -= OnPause;
            controls.Player.Disable();
        }

        private void OnMoveLeft(InputAction.CallbackContext context) => MoveLeftPressed?.Invoke();
        private void OnMoveRight(InputAction.CallbackContext context) => MoveRightPressed?.Invoke();
        private void OnPause(InputAction.CallbackContext context) => PausePressed?.Invoke();
    }
}
