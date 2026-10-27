using System;
using UnityEngine;

namespace Game.Player
{
    public class ScoreTracker : MonoBehaviour
    {
        public event Action<int> ScoreChanged;

        public int Score { get; private set; }

        public void AddScore(int amount)
        {
            Score += amount;
            ScoreChanged?.Invoke(Score);
        }
    }
}
