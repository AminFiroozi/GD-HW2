using Game.Player;
using UnityEngine;

namespace Game.Items
{
    public class Coin : PickupItem
    {
        [SerializeField] private int value = 1;
        [SerializeField] private float spinSpeed = 180f;

        private void Update()
        {
            transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime, Space.Self);
        }

        protected override void ApplyEffect(CarController player)
        {
            ScoreTracker score = player.GetComponent<ScoreTracker>();
            if (score != null)
            {
                score.AddScore(value);
            }

            if (Game.Core.AudioManager.Instance != null)
            {
                Game.Core.AudioManager.Instance.PlaySfx(Game.Core.AudioManager.Instance.CoinPickupClip);
            }
        }
    }
}
