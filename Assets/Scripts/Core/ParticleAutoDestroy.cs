using UnityEngine;

namespace Game.Core
{
    [RequireComponent(typeof(ParticleSystem))]
    public class ParticleAutoDestroy : MonoBehaviour
    {
        private void Start()
        {
            ParticleSystem system = GetComponent<ParticleSystem>();
            float lifetime = system.main.duration + system.main.startLifetime.constantMax;
            Destroy(gameObject, lifetime);
        }
    }
}
