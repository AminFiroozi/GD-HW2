using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(PlayerHealth))]
    public class CollisionSparkEffect : MonoBehaviour
    {
        [SerializeField] private ParticleSystem sparkParticles;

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
            if (sparkParticles != null)
            {
                sparkParticles.Play();
            }
        }
    }
}
