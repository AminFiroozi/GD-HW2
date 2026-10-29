using UnityEngine;

namespace Game.Environment
{
    public class SkyFireworks : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private ParticleSystem fireworkPrefab;
        [SerializeField] private float minInterval = 3f;
        [SerializeField] private float maxInterval = 7f;
        [SerializeField] private float heightAboveGround = 40f;
        [SerializeField] private float lateralRange = 25f;
        [SerializeField] private float aheadDistance = 60f;
        [SerializeField] private Color[] fireworkColors;

        private float timer;

        private void OnEnable()
        {
            timer = Random.Range(minInterval, maxInterval);
        }

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                Spawn();
                timer = Random.Range(minInterval, maxInterval);
            }
        }

        private void Spawn()
        {
            if (player == null || fireworkPrefab == null)
            {
                return;
            }

            Vector3 origin = player.position;
            Vector3 spawnPosition = new Vector3(
                origin.x + Random.Range(-lateralRange, lateralRange),
                origin.y + heightAboveGround,
                origin.z + aheadDistance);

            ParticleSystem instance = Object.Instantiate(fireworkPrefab, spawnPosition, Quaternion.identity);

            if (fireworkColors != null && fireworkColors.Length > 0)
            {
                ParticleSystem.MainModule main = instance.main;
                main.startColor = fireworkColors[Random.Range(0, fireworkColors.Length)];
            }

            instance.Play();
        }
    }
}
