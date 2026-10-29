using Game.Core;
using Game.Player;
using UnityEngine;

namespace Game.Items
{
    public abstract class PickupItem : Interactable
    {
        [SerializeField] private ParticleSystem pickupEffectPrefab;

        protected override void OnTriggerEnter(Collider other)
        {
            base.OnTriggerEnter(other);
        }

        protected override void OnPlayerInteract(CarController player)
        {
            ApplyEffect(player);

            if (pickupEffectPrefab != null)
            {
                Object.Instantiate(pickupEffectPrefab, transform.position, Quaternion.identity);
            }

            gameObject.SetActive(false);
        }

        protected abstract void ApplyEffect(CarController player);
    }
}
