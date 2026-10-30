using UnityEngine;

namespace Game.Core
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip menuMusic;
        [SerializeField] private AudioClip gameplayMusic;
        [SerializeField] private AudioClip collisionClip;
        [SerializeField] private AudioClip coinPickupClip;
        [SerializeField] private AudioClip fuelPickupClip;

        public AudioClip CollisionClip => collisionClip;
        public AudioClip CoinPickupClip => coinPickupClip;
        public AudioClip FuelPickupClip => fuelPickupClip;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnEnable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StateChanged += OnStateChanged;
            }
        }

        private void OnDisable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StateChanged -= OnStateChanged;
            }
        }

        private void Start()
        {
            if (GameManager.Instance != null)
            {
                OnStateChanged(GameManager.Instance.CurrentState);
            }
        }

        private void OnStateChanged(GameState state)
        {
            AudioClip targetClip = state == GameState.Playing || state == GameState.Paused
                ? gameplayMusic
                : menuMusic;

            if (musicSource.clip == targetClip && musicSource.isPlaying)
            {
                return;
            }

            musicSource.clip = targetClip;
            musicSource.loop = true;
            musicSource.Play();
        }

        public void PlaySfx(AudioClip clip)
        {
            if (clip == null)
            {
                return;
            }

            sfxSource.PlayOneShot(clip);
        }
    }
}
