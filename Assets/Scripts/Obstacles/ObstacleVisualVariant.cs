using UnityEngine;

namespace Game.Obstacles
{
    public class ObstacleVisualVariant : MonoBehaviour
    {
        [SerializeField] private GameObject[] modelVariants;
        [SerializeField] private Color[] colorVariants;

        private MaterialPropertyBlock propertyBlock;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private void Awake()
        {
            propertyBlock = new MaterialPropertyBlock();
        }

        private void OnEnable()
        {
            int modelIndex = Random.Range(0, modelVariants.Length);
            for (int i = 0; i < modelVariants.Length; i++)
            {
                modelVariants[i].SetActive(i == modelIndex);
            }

            if (colorVariants.Length == 0)
            {
                return;
            }

            Color color = colorVariants[Random.Range(0, colorVariants.Length)];
            Transform body = modelVariants[modelIndex].transform.Find("body");
            Renderer bodyRenderer = body != null ? body.GetComponent<Renderer>() : null;
            if (bodyRenderer != null)
            {
                bodyRenderer.GetPropertyBlock(propertyBlock);
                propertyBlock.SetColor(BaseColorId, color);
                bodyRenderer.SetPropertyBlock(propertyBlock);
            }
        }
    }
}
