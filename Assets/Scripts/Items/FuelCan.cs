using Game.Player;
using UnityEngine;

namespace Game.Items
{
    public class FuelCan : PickupItem
    {
        protected override void ApplyEffect(CarController player)
        {
            FuelSystem fuel = player.GetComponent<FuelSystem>();
            if (fuel != null)
            {
                fuel.Refuel();
            }

            if (Game.Core.AudioManager.Instance != null)
            {
                Game.Core.AudioManager.Instance.PlaySfx(Game.Core.AudioManager.Instance.FuelPickupClip);
            }
        }
    }
}
