using UnityEngine;

namespace Game.Player
{
    public class ChaseCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 4f, -8f);
        [SerializeField] private float followSpeed = 8f;
        [SerializeField] private float lookAheadHeight = 1f;
        [SerializeField] private float shakeMagnitude = 0.4f;
        [SerializeField] private float shakeDuration = 0.25f;

        private float shakeTimeRemaining;

        public void SetTarget(Transform newTarget) => target = newTarget;

        public void Shake()
        {
            shakeTimeRemaining = shakeDuration;
        }

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 desiredPosition = target.position + offset;
            transform.position = Vector3.Lerp(transform.position, desiredPosition, 1f - Mathf.Exp(-followSpeed * Time.deltaTime));

            if (shakeTimeRemaining > 0f)
            {
                shakeTimeRemaining -= Time.unscaledDeltaTime;
                Vector3 shakeOffset = Random.insideUnitSphere * shakeMagnitude * Mathf.Max(0f, shakeTimeRemaining / shakeDuration);
                transform.position += shakeOffset;
            }

            transform.LookAt(target.position + Vector3.up * lookAheadHeight);
        }
    }
}
