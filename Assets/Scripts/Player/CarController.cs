using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(InputReader))]
    [RequireComponent(typeof(PlayerHealth))]
    public class CarController : MonoBehaviour
    {
        [SerializeField] private float laneWidth = 3f;
        [SerializeField] private int laneCount = 3;
        [SerializeField] private float laneChangeSpeed = 10f;
        [SerializeField] private float forwardSpeed = 12f;
        [SerializeField] private float manualSpeedOffsetLimit = 6f;
        [SerializeField] private float manualSpeedChangeRate = 10f;
        [SerializeField] private float globalMinSpeed = 6f;
        [SerializeField] private float globalMaxSpeed = 34f;

        public float ForwardSpeed => Mathf.Clamp(forwardSpeed + manualSpeedOffset, globalMinSpeed, globalMaxSpeed);
        public int CurrentLane => currentLane;

        public void SetForwardSpeed(float speed)
        {
            forwardSpeed = speed;
        }

        private InputReader inputReader;
        private PlayerHealth playerHealth;
        private int currentLane;
        private float targetX;
        private float manualSpeedOffset;

        private void Awake()
        {
            inputReader = GetComponent<InputReader>();
            playerHealth = GetComponent<PlayerHealth>();
            currentLane = laneCount / 2;
            targetX = LaneToX(currentLane);
        }

        private void OnEnable()
        {
            inputReader.MoveLeftPressed += OnMoveLeft;
            inputReader.MoveRightPressed += OnMoveRight;
            playerHealth.LivesChanged += OnCollision;
        }

        private void OnDisable()
        {
            inputReader.MoveLeftPressed -= OnMoveLeft;
            inputReader.MoveRightPressed -= OnMoveRight;
            playerHealth.LivesChanged -= OnCollision;
        }

        private void OnCollision(int lives)
        {
            manualSpeedOffset = -manualSpeedOffsetLimit;
        }

        private void OnMoveLeft()
        {
            if (currentLane > 0)
            {
                currentLane--;
                targetX = LaneToX(currentLane);
            }
        }

        private void OnMoveRight()
        {
            if (currentLane < laneCount - 1)
            {
                currentLane++;
                targetX = LaneToX(currentLane);
            }
        }

        private float LaneToX(int lane)
        {
            float offset = lane - (laneCount - 1) / 2f;
            return offset * laneWidth;
        }

        private void Update()
        {
            if (inputReader.SpeedUpHeld)
            {
                manualSpeedOffset += manualSpeedChangeRate * Time.deltaTime;
            }
            else if (inputReader.SpeedDownHeld)
            {
                manualSpeedOffset -= manualSpeedChangeRate * Time.deltaTime;
            }

            manualSpeedOffset = Mathf.Clamp(manualSpeedOffset, -manualSpeedOffsetLimit, manualSpeedOffsetLimit);

            Vector3 position = transform.position;
            position.x = Mathf.Lerp(position.x, targetX, 1f - Mathf.Exp(-laneChangeSpeed * Time.deltaTime));
            position.z += ForwardSpeed * Time.deltaTime;
            transform.position = position;
        }
    }
}
