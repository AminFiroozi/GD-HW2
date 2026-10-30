using Game.Core;
using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(PlayerHealth))]
    public class CollisionAudio : MonoBehaviour
    {
        private PlayerHealth health;

        private void Awake()
        {
            health = GetComponent<PlayerHealth>();
        }

        private void OnEnable()
        {
            health.LivesChanged += OnLivesChanged;
        }

        private void OnDisable()
        {
            health.LivesChanged -= OnLivesChanged;
        }

        private void OnLivesChanged(int lives)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySfx(AudioManager.Instance.CollisionClip);
            }
        }
    }
}
