using System.Collections.Generic;
using Game.Core;
using UnityEngine;

namespace Game.Obstacles
{
    public class ObstacleSpawner : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private StaticObstacleCar staticPrefab;
        [SerializeField] private MovingObstacleCar movingPrefab;
        [SerializeField] private float laneWidth = 3f;
        [SerializeField] private int laneCount = 3;
        [SerializeField] private float spawnInterval = 15f;
        [SerializeField] private float spawnAheadDistance = 60f;
        [SerializeField] private float despawnBehindDistance = 20f;

        public void SetSpawnInterval(float interval)
        {
            spawnInterval = interval;
        }

        private ObjectPool<StaticObstacleCar> staticPool;
        private ObjectPool<MovingObstacleCar> movingPool;
        private readonly List<ObstacleCar> activeObstacles = new List<ObstacleCar>();
        private float nextSpawnZ;

        private void Awake()
        {
            staticPool = new ObjectPool<StaticObstacleCar>(staticPrefab, transform, 4);
            movingPool = new ObjectPool<MovingObstacleCar>(movingPrefab, transform, 4);
        }

        private void Start()
        {
            nextSpawnZ = player != null ? player.position.z + spawnAheadDistance : spawnAheadDistance;
        }

        private void Update()
        {
            if (player == null) return;

            while (nextSpawnZ < player.position.z + spawnAheadDistance)
            {
                SpawnObstacle(nextSpawnZ);
                nextSpawnZ += spawnInterval;
            }

            for (int i = activeObstacles.Count - 1; i >= 0; i--)
            {
                ObstacleCar obstacle = activeObstacles[i];
                if (obstacle.transform.position.z < player.position.z - despawnBehindDistance)
                {
                    activeObstacles.RemoveAt(i);
                    Release(obstacle);
                }
            }
        }

        private void SpawnObstacle(float z)
        {
            int lane = Random.Range(0, laneCount);
            float x = (lane - (laneCount - 1) / 2f) * laneWidth;
            Vector3 position = new Vector3(x, 0f, z);

            bool moving = Random.value > 0.5f;
            ObstacleCar obstacle = moving ? (ObstacleCar)movingPool.Get() : staticPool.Get();
            obstacle.transform.position = position;
            obstacle.transform.rotation = Quaternion.identity;
            obstacle.ResetState();
            activeObstacles.Add(obstacle);
        }

        private void Release(ObstacleCar obstacle)
        {
            if (obstacle is MovingObstacleCar movingObstacle)
            {
                movingPool.Release(movingObstacle);
            }
            else if (obstacle is StaticObstacleCar staticObstacle)
            {
                staticPool.Release(staticObstacle);
            }
        }
    }
}
