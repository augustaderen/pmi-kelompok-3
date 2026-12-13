using UnityEngine;

namespace Flip.Player
{
    /// <summary>
    /// Handles 2D horizontal movement and jumping for the player character.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(GroundChecker))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 6f;
        [SerializeField] private float jumpForce = 16.5f;

        [Header("Bounds")]
        [SerializeField] private float fallMinY = -10f;
        [SerializeField] private float fallMaxY = 10f;

        [Header("Character Visuals")]
        [SerializeField] private Sprite[] characterSprites;

        private Rigidbody2D _rb;
        private SpriteRenderer _spriteRenderer;
        private GroundChecker _groundChecker;

        private float _moveInput;
        private int _gravityDirection = 1; // 1 = normal (down), -1 = flipped (up)
        private bool _isDead;
        private bool _wasGrounded = true;
        private Flip.Gameplay.MovingPlatform _standingPlatform;

        private float MoveSpeed => Flip.Managers.DeveloperSettings.Instance != null ? Flip.Managers.DeveloperSettings.Instance.MoveSpeed : moveSpeed;
        private float JumpForce => Flip.Managers.DeveloperSettings.Instance != null ? Flip.Managers.DeveloperSettings.Instance.JumpForce : jumpForce;
        private float FallMinY => Flip.Managers.DeveloperSettings.Instance != null ? Flip.Managers.DeveloperSettings.Instance.FallMinY : fallMinY;
        private float FallMaxY => Flip.Managers.DeveloperSettings.Instance != null ? Flip.Managers.DeveloperSettings.Instance.FallMaxY : fallMaxY;

        public bool IsDead => _isDead;

        public void SetStandingPlatform(Flip.Gameplay.MovingPlatform platform)
        {
            _standingPlatform = platform;
        }

        public void ClearStandingPlatform(Flip.Gameplay.MovingPlatform platform)
        {
            if (_standingPlatform == platform)
                _standingPlatform = null;
        }

        public int GravityDirection
        {
            get => _gravityDirection;
            set => _gravityDirection = value >= 0 ? 1 : -1;
        }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _groundChecker = GetComponent<GroundChecker>();

            _rb.freezeRotation = true;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            ApplySelectedCharacterSprite();
        }

        private void ApplySelectedCharacterSprite()
        {
            if (_spriteRenderer == null || characterSprites == null || characterSprites.Length == 0)
            {
                Debug.LogWarning("[FLIP-CHAR] PlayerController has no characterSprites assigned!");
                return;
            }

            int savedIndex = PlayerPrefs.GetInt("FLIP_SelectedCharacter", 0);
            int index = Mathf.Clamp(savedIndex, 0, characterSprites.Length - 1);
            if (characterSprites[index] != null)
            {
                _spriteRenderer.sprite = characterSprites[index];
            }
            string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            string[] names = { "VOLT-BOT", "RUSTY", "SPARKY" };
            string charName = index < names.Length ? names[index] : "Unknown";
            Debug.Log($"[FLIP-CHAR] Applied index={index} name={charName} sprite={_spriteRenderer.sprite?.name} scene={sceneName}");
        }

        private void Update()
        {
            if (_isDead || Time.timeScale == 0f)
                return;

            if (transform.position.y < FallMinY || transform.position.y > FallMaxY)
            {
                Die();
                return;
            }

            float rawHorizontal = Input.GetAxisRaw("Horizontal");
            float camRightX = 1f;
            if (Camera.main != null)
            {
                camRightX = Camera.main.transform.right.x >= 0f ? 1f : -1f;
            }
            _moveInput = rawHorizontal * camRightX;

            if (_spriteRenderer != null && Mathf.Abs(_moveInput) > 0.01f)
            {
                _spriteRenderer.flipX = _moveInput < 0f;
            }

            bool isGrounded = _groundChecker.CheckGround(_gravityDirection);
            if (!_wasGrounded && isGrounded && Mathf.Abs(_rb.velocity.y) > 1.5f)
            {
                Flip.Managers.AudioManager.Instance?.PlayLand();
            }
            _wasGrounded = isGrounded;

            if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            {
                Jump();
            }
        }

        private void FixedUpdate()
        {
            if (_isDead)
            {
                _rb.velocity = Vector2.zero;
                return;
            }

            Vector2 platformVel = _standingPlatform != null ? _standingPlatform.PlatformVelocity : Vector2.zero;
            if (_standingPlatform != null && _standingPlatform.DeltaPosition.y * _gravityDirection < 0f)
            {
                _rb.position += new Vector2(0f, _standingPlatform.DeltaPosition.y);
            }
            _rb.velocity = new Vector2(_moveInput * MoveSpeed + platformVel.x, _rb.velocity.y);
        }

        public void Die(int lifeReduction = 1)
        {
            if (_isDead)
                return;

            _isDead = true;
            _moveInput = 0f;
            transform.SetParent(null);
            _rb.velocity = Vector2.zero;
            _rb.simulated = false;
            Flip.Managers.AudioManager.Instance?.PlayDeath();

            if (Flip.Managers.GameManager.Instance != null)
            {
                Flip.Managers.GameManager.Instance.LoseLifeAndHandleRestart(lifeReduction);
            }
            else if (Flip.Managers.LevelManager.Instance != null)
            {
                Flip.Managers.LevelManager.Instance.RestartLevel();
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(
                    UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            }
        }

        private void Jump()
        {
            _standingPlatform = null;
            _rb.velocity = new Vector2(_rb.velocity.x, JumpForce * _gravityDirection);
            Flip.Managers.AudioManager.Instance?.PlayJump();
        }
    }
}
