using Game.Player;
using UnityEngine;

namespace Game.Items
{
    public class Coin : PickupItem
    {
        [SerializeField] private int value = 1;

        protected override void ApplyEffect(CarController player)
        {
            ScoreTracker score = player.GetComponent<ScoreTracker>();
            if (score != null)
            {
                score.AddScore(value);
            }
        }
    }
}
