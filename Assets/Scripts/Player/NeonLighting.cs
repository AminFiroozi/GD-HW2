using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(CarController))]
    public class NeonLighting : MonoBehaviour
    {
        [SerializeField] private Light[] headlights;
        [SerializeField] private Light[] underglowLights;
        [SerializeField] private Renderer underglowStripRenderer;
        [SerializeField] private float minSpeed = 12f;
        [SerializeField] private float maxSpeed = 28f;
        [SerializeField] private float headlightIntensity = 4f;
        [SerializeField] private float underglowMinIntensity = 1.5f;
        [SerializeField] private float underglowMaxIntensity = 10f;
        [SerializeField] private Color underglowColor = new Color(0.2f, 0.6f, 1f);
        [SerializeField] private float stripEmissionMin = 0.5f;
        [SerializeField] private float stripEmissionMax = 6f;

        private CarController carController;
        private MaterialPropertyBlock propertyBlock;
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        private void Awake()
        {
            carController = GetComponent<CarController>();
            propertyBlock = new MaterialPropertyBlock();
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

            if (underglowStripRenderer != null)
            {
                float stripEmission = Mathf.Lerp(stripEmissionMin, stripEmissionMax, t);
                underglowStripRenderer.GetPropertyBlock(propertyBlock);
                propertyBlock.SetColor(EmissionColorId, underglowColor * stripEmission);
                underglowStripRenderer.SetPropertyBlock(propertyBlock);
            }
        }
    }
}
