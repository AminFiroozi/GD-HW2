using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(CarController))]
    [RequireComponent(typeof(AudioSource))]
    public class EngineAudio : MonoBehaviour
    {
        [SerializeField] private float minSpeed = 12f;
        [SerializeField] private float maxSpeed = 28f;
        [SerializeField] private float minPitch = 0.8f;
        [SerializeField] private float maxPitch = 1.6f;

        private CarController carController;
        private AudioSource audioSource;

        private void Awake()
        {
            carController = GetComponent<CarController>();
            audioSource = GetComponent<AudioSource>();
        }

        private void OnEnable()
        {
            audioSource.Play();
        }

        private void OnDisable()
        {
            audioSource.Stop();
        }

        private void Update()
        {
            float t = Mathf.InverseLerp(minSpeed, maxSpeed, carController.ForwardSpeed);
            audioSource.pitch = Mathf.Lerp(minPitch, maxPitch, t);
        }
    }
}
