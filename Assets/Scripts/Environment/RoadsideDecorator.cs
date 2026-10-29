using System.Collections.Generic;
using Game.Core;
using UnityEngine;

namespace Game.Environment
{
    public class RoadsideDecorator : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private GameObject[] decorationPrefabs;
        [SerializeField] private float minSpacing = 6f;
        [SerializeField] private float maxSpacing = 14f;
        [SerializeField] private float minLateralOffset = 7f;
        [SerializeField] private float maxLateralOffset = 22f;
        [SerializeField] private float aheadDistance = 80f;
        [SerializeField] private float behindDistance = 20f;

        private struct Decoration
        {
            public GameObject instance;
            public int prefabIndex;
            public float z;
        }

        private ObjectPool<Transform>[] pools;
        private readonly Queue<Decoration> active = new Queue<Decoration>();
        private float nextSpawnZ;

        private void Awake()
        {
            pools = new ObjectPool<Transform>[decorationPrefabs.Length];
            for (int i = 0; i < decorationPrefabs.Length; i++)
            {
                pools[i] = new ObjectPool<Transform>(decorationPrefabs[i].transform, transform, 6);
            }
        }

        private void Start()
        {
            nextSpawnZ = player != null ? player.position.z : 0f;
            while (nextSpawnZ < (player != null ? player.position.z : 0f) + aheadDistance)
            {
                SpawnPair();
            }
        }

        private void Update()
        {
            if (player == null) return;

            while (nextSpawnZ < player.position.z + aheadDistance)
            {
                SpawnPair();
            }

            while (active.Count > 0 && active.Peek().z < player.position.z - behindDistance)
            {
                Decoration decoration = active.Dequeue();
                pools[decoration.prefabIndex].Release(decoration.instance.transform);
            }
        }

        private void SpawnPair()
        {
            float z = nextSpawnZ + Random.Range(0f, maxSpacing - minSpacing);
            SpawnOne(z, -1f);
            SpawnOne(z + Random.Range(-2f, 2f), 1f);
            nextSpawnZ += Random.Range(minSpacing, maxSpacing);
        }

        private void SpawnOne(float z, float side)
        {
            int prefabIndex = Random.Range(0, decorationPrefabs.Length);
            Transform instance = pools[prefabIndex].Get();
            float lateralOffset = Random.Range(minLateralOffset, maxLateralOffset);
            float scale = Random.Range(0.8f, 1.3f);
            instance.position = new Vector3(side * lateralOffset, 0f, z);
            instance.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            instance.localScale = Vector3.one * scale;

            active.Enqueue(new Decoration
            {
                instance = instance.gameObject,
                prefabIndex = prefabIndex,
                z = z
            });
        }
    }
}
