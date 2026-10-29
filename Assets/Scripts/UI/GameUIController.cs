using Game.Core;
using Game.Player;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.UI
{
    [RequireComponent(typeof(UIDocument))]
    public class GameUIController : MonoBehaviour
    {
        private const string HighScoreKey = "HighScore";

        [SerializeField] private CarController carController;
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private FuelSystem fuelSystem;
        [SerializeField] private ScoreTracker scoreTracker;

        private VisualElement hud;
        private VisualElement mainMenu;
        private VisualElement pauseMenu;
        private VisualElement gameOverScreen;

        private Label speedLabel;
        private Label scoreLabel;
        private Label highScoreLabel;
        private Label livesLabel;
        private VisualElement fuelBarFill;
        private Label finalScoreLabel;
        private Label finalHighScoreLabel;

        private int highScore;

        private void Awake()
        {
            highScore = PlayerPrefs.GetInt(HighScoreKey, 0);

            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            hud = root.Q<VisualElement>("hud");
            mainMenu = root.Q<VisualElement>("main-menu");
            pauseMenu = root.Q<VisualElement>("pause-menu");
            gameOverScreen = root.Q<VisualElement>("game-over-screen");

            speedLabel = root.Q<Label>("speed-label");
            scoreLabel = root.Q<Label>("score-label");
            highScoreLabel = root.Q<Label>("high-score-label");
            livesLabel = root.Q<Label>("lives-label");
            fuelBarFill = root.Q<VisualElement>("fuel-bar-fill");
            finalScoreLabel = root.Q<Label>("final-score-label");
            finalHighScoreLabel = root.Q<Label>("final-high-score-label");

            root.Q<Button>("start-button").clicked += () => GameManager.Instance.StartGame();
            root.Q<Button>("quit-button").clicked += Application.Quit;
            root.Q<Button>("resume-button").clicked += () => GameManager.Instance.ResumeGame();
            root.Q<Button>("restart-button-pause").clicked += () => GameManager.Instance.RestartGame();
            root.Q<Button>("main-menu-button").clicked += () => GameManager.Instance.ReturnToMenu();
            root.Q<Button>("restart-button-gameover").clicked += () => GameManager.Instance.RestartGame();

            highScoreLabel.text = "Best: " + highScore;
        }

        private void OnEnable()
        {
            GameManager.Instance.StateChanged += OnStateChanged;
            playerHealth.LivesChanged += OnLivesChanged;
            fuelSystem.FuelChanged += OnFuelChanged;
            scoreTracker.ScoreChanged += OnScoreChanged;

            OnStateChanged(GameManager.Instance.CurrentState);
            OnLivesChanged(playerHealth.CurrentLives);
            OnFuelChanged(fuelSystem.CurrentFuel);
            OnScoreChanged(scoreTracker.Score);
        }

        private void OnDisable()
        {
            GameManager.Instance.StateChanged -= OnStateChanged;
            playerHealth.LivesChanged -= OnLivesChanged;
            fuelSystem.FuelChanged -= OnFuelChanged;
            scoreTracker.ScoreChanged -= OnScoreChanged;
        }

        private void Update()
        {
            speedLabel.text = "Speed: " + Mathf.RoundToInt(carController.ForwardSpeed * 3.6f) + " km/h";
        }

        private void OnStateChanged(GameState state)
        {
            hud.style.display = state == GameState.Playing ? DisplayStyle.Flex : DisplayStyle.None;
            mainMenu.style.display = state == GameState.Menu ? DisplayStyle.Flex : DisplayStyle.None;
            pauseMenu.style.display = state == GameState.Paused ? DisplayStyle.Flex : DisplayStyle.None;
            gameOverScreen.style.display = state == GameState.GameOver ? DisplayStyle.Flex : DisplayStyle.None;

            if (state == GameState.GameOver)
            {
                UpdateHighScore();
                finalScoreLabel.text = "Score: " + scoreTracker.Score;
                finalHighScoreLabel.text = "Best: " + highScore;
            }
        }

        private void OnLivesChanged(int lives)
        {
            livesLabel.text = "Lives: " + lives;
        }

        private void OnFuelChanged(float fuel)
        {
            fuelBarFill.style.width = Length.Percent(Mathf.Clamp01(fuel / fuelSystem.MaxFuel) * 100f);
        }

        private void OnScoreChanged(int score)
        {
            scoreLabel.text = "Score: " + score;
        }

        private void UpdateHighScore()
        {
            if (scoreTracker.Score > highScore)
            {
                highScore = scoreTracker.Score;
                PlayerPrefs.SetInt(HighScoreKey, highScore);
                PlayerPrefs.Save();
                highScoreLabel.text = "Best: " + highScore;
            }
        }
    }
}
