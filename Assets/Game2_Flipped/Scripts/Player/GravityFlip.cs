using UnityEngine;

namespace Flip.Player
{
    /// <summary>
    /// Automatically reverses player gravity on a fixed time interval configured by DeveloperSettings.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(PlayerController))]
    public class GravityFlip : MonoBehaviour
    {
        [Header("Gravity Flip Settings")]
        [SerializeField] private float defaultGravityScale = 3f;
        [SerializeField] private float flipInterval = 5f;

        private Rigidbody2D _rb;
        private SpriteRenderer _spriteRenderer;
        private PlayerController _playerController;

        private bool _isFlipped;
        private float _timer;

        private float ActiveGravityScale => Flip.Managers.DeveloperSettings.Instance != null ? Flip.Managers.DeveloperSettings.Instance.GravityScale : defaultGravityScale;
        private float ActiveFlipInterval => Flip.Managers.DeveloperSettings.Instance != null ? Flip.Managers.DeveloperSettings.Instance.FlipInterval : flipInterval;
        private bool AutoFlipEnabled => Flip.Managers.DeveloperSettings.Instance == null || Flip.Managers.DeveloperSettings.Instance.AutomaticFlipEnabled;

        public float RemainingTime => AutoFlipEnabled ? Mathf.Max(0f, ActiveFlipInterval - _timer) : -1f;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _playerController = GetComponent<PlayerController>();

            _rb.gravityScale = ActiveGravityScale;
            _playerController.GravityDirection = 1;
        }

        private void Update()
        {
            if ((_playerController != null && _playerController.IsDead) || Time.timeScale == 0f)
                return;

            if (!AutoFlipEnabled)
                return;

            _timer += Time.deltaTime;
            if (_timer >= ActiveFlipInterval)
            {
                _timer = 0f;
                FlipGravity();
            }
        }

        public void FlipGravity()
        {
            _isFlipped = !_isFlipped;

            int direction = _isFlipped ? -1 : 1;
            _rb.gravityScale = ActiveGravityScale * direction;
            _playerController.GravityDirection = direction;

            if (_spriteRenderer != null)
            {
                _spriteRenderer.flipY = _isFlipped;
            }

            if (Camera.main != null && Camera.main.TryGetComponent<Flip.Managers.CameraFollow>(out var camFollow))
            {
                camFollow.Rotate180();
            }

            float volScale = Flip.Managers.DeveloperSettings.Instance != null ? Flip.Managers.DeveloperSettings.Instance.FlipSoundVolumeScale : 1f;
            Flip.Managers.AudioManager.Instance?.PlayFlip(volScale);
        }
    }
}
