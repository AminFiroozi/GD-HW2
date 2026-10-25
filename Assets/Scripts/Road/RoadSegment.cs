using UnityEngine;

namespace Game.Road
{
    public class RoadSegment : MonoBehaviour
    {
        [SerializeField] private float length = 20f;

        public float Length => length;
    }
}
