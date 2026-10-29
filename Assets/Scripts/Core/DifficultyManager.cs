using Game.Obstacles;
using Game.Player;
using UnityEngine;

namespace Game.Core
{
    public class DifficultyManager : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private CarController carController;
        [SerializeField] private ObstacleSpawner obstacleSpawner;

        [SerializeField] private float baseSpeed = 12f;
        [SerializeField] private float maxSpeed = 28f;
        [SerializeField] private float speedPerMeter = 0.03f;

        [SerializeField] private float baseSpawnInterval = 15f;
        [SerializeField] private float minSpawnInterval = 6f;
        [SerializeField] private float intervalReductionPerMeter = 0.02f;

        private float startZ;

        public float DistanceTraveled { get; private set; }

        private void Start()
        {
            startZ = player != null ? player.position.z : 0f;
        }

        private void Update()
        {
            if (player == null) return;

            DistanceTraveled = Mathf.Max(0f, player.position.z - startZ);

            float speed = Mathf.Min(maxSpeed, baseSpeed + DistanceTraveled * speedPerMeter);
            carController.SetForwardSpeed(speed);

            float interval = Mathf.Max(minSpawnInterval, baseSpawnInterval - DistanceTraveled * intervalReductionPerMeter);
            obstacleSpawner.SetSpawnInterval(interval);
        }
    }
}
