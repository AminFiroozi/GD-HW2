using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(CarController))]
    public class NeonLighting : MonoBehaviour
    {
        [SerializeField] private Light[] headlights;
        [SerializeField] private Light[] underglowLights;
        [SerializeField] private float minSpeed = 12f;
        [SerializeField] private float maxSpeed = 28f;
        [SerializeField] private float headlightIntensity = 4f;
        [SerializeField] private float underglowMinIntensity = 1.5f;
        [SerializeField] private float underglowMaxIntensity = 10f;

        private CarController carController;

        private void Awake()
        {
            carController = GetComponent<CarController>();
        }

        private void Update()
        {
            foreach (Light headlight in headlights)
            {
                headlight.intensity = headlightIntensity;
            }

            float t = Mathf.InverseLerp(minSpeed, maxSpeed, carController.ForwardSpeed);
            float intensity = Mathf.Lerp(underglowMinIntensity, underglowMaxIntensity, t);

            foreach (Light glow in underglowLights)
            {
                glow.intensity = intensity;
            }
        }
    }
}
