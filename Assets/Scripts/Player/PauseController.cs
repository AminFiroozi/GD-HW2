using Game.Core;
using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(InputReader))]
    public class PauseController : MonoBehaviour
    {
        private InputReader inputReader;

        private void Awake()
        {
            inputReader = GetComponent<InputReader>();
        }

        private void OnEnable()
        {
            inputReader.PausePressed += OnPausePressed;
        }

        private void OnDisable()
        {
            inputReader.PausePressed -= OnPausePressed;
        }

        private void OnPausePressed()
        {
            if (GameManager.Instance == null) return;

            if (GameManager.Instance.CurrentState == GameState.Playing)
            {
                GameManager.Instance.PauseGame();
            }
            else if (GameManager.Instance.CurrentState == GameState.Paused)
            {
                GameManager.Instance.ResumeGame();
            }
        }
    }
}
