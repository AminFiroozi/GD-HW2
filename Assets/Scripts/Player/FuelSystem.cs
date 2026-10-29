using System;
using UnityEngine;

namespace Game.Player
{
    public class FuelSystem : MonoBehaviour
    {
        [SerializeField] private float maxFuel = 100f;
        [SerializeField] private float drainPerSecond = 2f;
        [SerializeField] private float refuelAmount = 30f;

        public event Action<float> FuelChanged;
        public event Action GameOver;

        public float CurrentFuel { get; private set; }
        public float MaxFuel => maxFuel;

        private bool isGameOver;

        private void Awake()
        {
            CurrentFuel = maxFuel;
        }

        private void Update()
        {
            if (isGameOver) return;

            CurrentFuel = Mathf.Max(0f, CurrentFuel - drainPerSecond * Time.deltaTime);
            FuelChanged?.Invoke(CurrentFuel);

            if (CurrentFuel <= 0f)
            {
                isGameOver = true;
                GetComponent<CarController>().enabled = false;
                GameOver?.Invoke();
            }
        }

        public void Refuel()
        {
            if (isGameOver) return;

            CurrentFuel = Mathf.Min(maxFuel, CurrentFuel + refuelAmount);
            FuelChanged?.Invoke(CurrentFuel);
        }
    }
}
