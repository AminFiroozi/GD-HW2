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
        }
    }
}
