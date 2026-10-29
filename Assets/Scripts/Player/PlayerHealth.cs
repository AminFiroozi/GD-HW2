using System;
using UnityEngine;

namespace Game.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private int maxLives = 3;
        [SerializeField] private Renderer carRenderer;
        [SerializeField] private float flashDuration = 0.3f;
        [SerializeField] private Color hitColor = Color.red;

        public event Action<int> LivesChanged;
        public event Action GameOver;

        public int CurrentLives { get; private set; }

        private Color originalColor;
        private Coroutine flashRoutine;
        private bool isGameOver;

        private void Awake()
        {
            CurrentLives = maxLives;
            if (carRenderer != null)
            {
                originalColor = carRenderer.material.color;
            }
        }

        public void TakeDamage(int amount = 1)
        {
            if (isGameOver) return;

            CurrentLives = Mathf.Max(0, CurrentLives - amount);
            LivesChanged?.Invoke(CurrentLives);

            if (carRenderer != null)
            {
                if (flashRoutine != null) StopCoroutine(flashRoutine);
                flashRoutine = StartCoroutine(FlashRoutine());
            }

            ChaseCamera chaseCamera = Camera.main != null ? Camera.main.GetComponent<ChaseCamera>() : null;
            if (chaseCamera != null)
            {
                chaseCamera.Shake();
            }

            if (CurrentLives <= 0)
            {
                isGameOver = true;
                GetComponent<CarController>().enabled = false;
                GameOver?.Invoke();
            }
        }

        private System.Collections.IEnumerator FlashRoutine()
        {
            carRenderer.material.color = hitColor;
            yield return new WaitForSeconds(flashDuration);
            carRenderer.material.color = originalColor;
        }
    }
}
