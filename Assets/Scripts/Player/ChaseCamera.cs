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
        [SerializeField] private float minFov = 60f;
        [SerializeField] private float maxFov = 78f;
        [SerializeField] private float minFovSpeed = 6f;
        [SerializeField] private float maxFovSpeed = 34f;
        [SerializeField] private float fovLerpSpeed = 4f;

        private float shakeTimeRemaining;
        private Camera cachedCamera;
        private CarController targetCarController;

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            targetCarController = target != null ? target.GetComponent<CarController>() : null;
        }

        public void Shake()
        {
            shakeTimeRemaining = shakeDuration;
        }

        private void Awake()
        {
            cachedCamera = GetComponent<Camera>();
        }

        private void LateUpdate()
        {
            if (target == null) return;

            if (targetCarController == null)
            {
                targetCarController = target.GetComponent<CarController>();
            }

            Vector3 desiredPosition = target.position + offset;
            transform.position = Vector3.Lerp(transform.position, desiredPosition, 1f - Mathf.Exp(-followSpeed * Time.deltaTime));

            if (shakeTimeRemaining > 0f)
            {
                shakeTimeRemaining -= Time.unscaledDeltaTime;
                Vector3 shakeOffset = Random.insideUnitSphere * shakeMagnitude * Mathf.Max(0f, shakeTimeRemaining / shakeDuration);
                transform.position += shakeOffset;
            }

            transform.LookAt(target.position + Vector3.up * lookAheadHeight);

            if (cachedCamera != null && targetCarController != null)
            {
                float t = Mathf.InverseLerp(minFovSpeed, maxFovSpeed, targetCarController.ForwardSpeed);
                float targetFov = Mathf.Lerp(minFov, maxFov, t);
                cachedCamera.fieldOfView = Mathf.Lerp(cachedCamera.fieldOfView, targetFov, 1f - Mathf.Exp(-fovLerpSpeed * Time.unscaledDeltaTime));
            }
        }
    }
}
