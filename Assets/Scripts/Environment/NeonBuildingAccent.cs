using UnityEngine;

namespace Game.Environment
{
    public class NeonBuildingAccent : MonoBehaviour
    {
        [SerializeField] private Renderer[] signRenderers;
        [SerializeField] private Color[] neonColors;
        [SerializeField] private float emissionIntensity = 4f;

        private MaterialPropertyBlock propertyBlock;
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        private void Awake()
        {
            propertyBlock = new MaterialPropertyBlock();
        }

        private void OnEnable()
        {
            if (neonColors.Length == 0 || signRenderers.Length == 0)
            {
                return;
            }

            Color color = neonColors[Random.Range(0, neonColors.Length)] * emissionIntensity;
            foreach (Renderer renderer in signRenderers)
            {
                renderer.GetPropertyBlock(propertyBlock);
                propertyBlock.SetColor(EmissionColorId, color);
                renderer.SetPropertyBlock(propertyBlock);
            }
        }
    }
}
