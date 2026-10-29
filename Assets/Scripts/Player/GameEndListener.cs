using Game.Core;
using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(PlayerHealth), typeof(FuelSystem))]
    public class GameEndListener : MonoBehaviour
    {
        private PlayerHealth health;
        private FuelSystem fuel;

        private void Awake()
        {
            health = GetComponent<PlayerHealth>();
            fuel = GetComponent<FuelSystem>();
        }

        private void OnEnable()
        {
            health.GameOver += OnGameOver;
            fuel.GameOver += OnGameOver;
        }

        private void OnDisable()
        {
            health.GameOver -= OnGameOver;
            fuel.GameOver -= OnGameOver;
        }

        private void OnGameOver()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.EndGame();
            }
        }
    }
}
