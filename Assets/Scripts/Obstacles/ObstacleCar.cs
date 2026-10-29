using Game.Core;
using Game.Player;
using UnityEngine;

namespace Game.Obstacles
{
    public abstract class ObstacleCar : Interactable
    {
        protected override void OnPlayerInteract(CarController player)
        {
            PlayerHealth health = player.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage();
            }
        }
    }
}
