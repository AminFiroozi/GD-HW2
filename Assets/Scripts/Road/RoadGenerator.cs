using System.Collections.Generic;
using Game.Core;
using UnityEngine;

namespace Game.Road
{
    public class RoadGenerator : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private RoadSegment segmentPrefab;
        [SerializeField] private int segmentsAhead = 6;

        private ObjectPool<RoadSegment> pool;
        private readonly Queue<RoadSegment> activeSegments = new Queue<RoadSegment>();
        private float nextSpawnZ;

        private void Awake()
        {
            pool = new ObjectPool<RoadSegment>(segmentPrefab, transform, segmentsAhead + 2);
        }

        private void Start()
        {
            nextSpawnZ = 0f;
            for (int i = 0; i < segmentsAhead; i++)
            {
                SpawnSegment();
            }
        }

        private void Update()
        {
            if (player == null || activeSegments.Count == 0) return;

            RoadSegment oldest = activeSegments.Peek();
            float behindThreshold = oldest.transform.position.z + oldest.Length;
            if (player.position.z - behindThreshold > oldest.Length)
            {
                activeSegments.Dequeue();
                pool.Release(oldest);
                SpawnSegment();
            }
        }

        private void SpawnSegment()
        {
            RoadSegment segment = pool.Get();
            segment.transform.position = new Vector3(0f, 0f, nextSpawnZ);
            segment.transform.rotation = Quaternion.identity;
            nextSpawnZ += segment.Length;
            activeSegments.Enqueue(segment);
        }
    }
}
