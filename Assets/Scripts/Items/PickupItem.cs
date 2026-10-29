using Game.Core;
using Game.Player;
using UnityEngine;

namespace Game.Items
{
    public abstract class PickupItem : Interactable
    {
        protected override void OnTriggerEnter(Collider other)
        {
            base.OnTriggerEnter(other);
        }

        protected override void OnPlayerInteract(CarController player)
        {
            ApplyEffect(player);
            gameObject.SetActive(false);
        }

        protected abstract void ApplyEffect(CarController player);
    }
}
