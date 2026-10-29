using System.Collections.Generic;
using Game.Core;
using UnityEngine;

namespace Game.Items
{
    public class CollectibleSpawner : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private Coin coinPrefab;
        [SerializeField] private FuelCan fuelCanPrefab;
        [SerializeField] private float laneWidth = 3f;
        [SerializeField] private int laneCount = 3;
        [SerializeField] private float spawnInterval = 8f;
        [SerializeField] private float spawnAheadDistance = 60f;
        [SerializeField] private float despawnBehindDistance = 20f;
        [SerializeField] private float fuelCanChance = 0.3f;

        private ObjectPool<Coin> coinPool;
        private ObjectPool<FuelCan> fuelPool;
        private readonly List<PickupItem> activeItems = new List<PickupItem>();
        private float nextSpawnZ;

        private void Awake()
        {
            coinPool = new ObjectPool<Coin>(coinPrefab, transform, 6);
            fuelPool = new ObjectPool<FuelCan>(fuelCanPrefab, transform, 3);
        }

        private void Start()
        {
            float phaseOffset = spawnInterval / 2f;
            nextSpawnZ = (player != null ? player.position.z + spawnAheadDistance : spawnAheadDistance) + phaseOffset;
        }

        private void Update()
        {
            if (player == null) return;

            while (nextSpawnZ < player.position.z + spawnAheadDistance)
            {
                SpawnItem(nextSpawnZ);
                nextSpawnZ += spawnInterval;
            }

            for (int i = activeItems.Count - 1; i >= 0; i--)
            {
                PickupItem item = activeItems[i];
                bool passedPlayer = item.transform.position.z < player.position.z - despawnBehindDistance;
                bool collected = !item.gameObject.activeSelf;

                if (passedPlayer || collected)
                {
                    activeItems.RemoveAt(i);
                    Release(item);
                }
            }
        }

        private void SpawnItem(float z)
        {
            int lane = Random.Range(0, laneCount);
            float x = (lane - (laneCount - 1) / 2f) * laneWidth;
            Vector3 position = new Vector3(x, 0.5f, z);

            bool spawnFuel = Random.value < fuelCanChance;
            PickupItem item = spawnFuel ? (PickupItem)fuelPool.Get() : coinPool.Get();
            item.transform.position = position;
            item.transform.rotation = Quaternion.identity;
            item.ResetState();
            activeItems.Add(item);
        }

        private void Release(PickupItem item)
        {
            if (item is FuelCan fuelCan)
            {
                fuelPool.Release(fuelCan);
            }
            else if (item is Coin coin)
            {
                coinPool.Release(coin);
            }
        }
    }
}
