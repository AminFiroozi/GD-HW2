using UnityEngine;

namespace Game.Obstacles
{
    public class MovingObstacleCar : ObstacleCar
    {
        [SerializeField] private float driftAmplitude = 0.6f;
        [SerializeField] private float driftSpeed = 1.5f;

        private float startX;
        private float timeOffset;

        private void OnEnable()
        {
            startX = transform.localPosition.x;
            timeOffset = Random.Range(0f, Mathf.PI * 2f);
        }

        private void Update()
        {
            float x = startX + Mathf.Sin(Time.time * driftSpeed + timeOffset) * driftAmplitude;
            Vector3 position = transform.localPosition;
            position.x = x;
            transform.localPosition = position;
        }
    }
}
