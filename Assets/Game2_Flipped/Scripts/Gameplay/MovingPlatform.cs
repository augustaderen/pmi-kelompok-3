using UnityEngine;
using Flip.Player;

namespace Flip.Gameplay
{
    /// <summary>
    /// Moves a solid platform back and forth between its start position and start + moveOffset,
    /// exposing its per-step displacement and velocity for the PlayerController.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class MovingPlatform : MonoBehaviour
    {
        [SerializeField] private Vector2 moveOffset = new Vector2(4f, 0f);
        [SerializeField] private float speed = 3f;
        [SerializeField] private float pauseDuration = 0f;

        private Rigidbody2D _rb;
        private Vector2 _pointA;
        private Vector2 _pointB;
        private Vector2 _target;
        private float _pauseTimer;

        public Vector2 DeltaPosition { get; private set; }
        public Vector2 PlatformVelocity { get; private set; }

        public void Configure(Vector2 offset, float moveSpeed, float pauseSeconds)
        {
            moveOffset = offset;
            speed = moveSpeed;
            pauseDuration = pauseSeconds;
        }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.bodyType = RigidbodyType2D.Kinematic;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            _pointA = transform.position;
            _pointB = _pointA + moveOffset;
            _target = _pointB;
        }

        private void FixedUpdate()
        {
            if (Flip.Managers.DeveloperSettings.Instance != null && !Flip.Managers.DeveloperSettings.Instance.EnableMovingPlatform)
            {
                DeltaPosition = Vector2.zero;
                PlatformVelocity = Vector2.zero;
                return;
            }

            if (_pauseTimer > 0f)
            {
                _pauseTimer -= Time.fixedDeltaTime;
                DeltaPosition = Vector2.zero;
                PlatformVelocity = Vector2.zero;
                return;
            }

            float speedMult = Flip.Managers.DeveloperSettings.Instance != null ? Flip.Managers.DeveloperSettings.Instance.PlatformSpeedMultiplier : 1f;
            Vector2 current = _rb.position;
            Vector2 next = Vector2.MoveTowards(current, _target, (speed * speedMult) * Time.fixedDeltaTime);
            DeltaPosition = next - current;
            PlatformVelocity = DeltaPosition / Time.fixedDeltaTime;
            _rb.MovePosition(next);

            if (Vector2.Distance(next, _target) <= 0.01f)
            {
                _rb.MovePosition(_target);
                _target = (_target == _pointB) ? _pointA : _pointB;
                if (pauseDuration > 0f)
                    _pauseTimer = pauseDuration;
            }
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (!collision.collider.CompareTag("Player"))
                return;

            var player = collision.collider.GetComponent<PlayerController>();
            if (player == null || player.IsDead)
                return;

            bool isStandingSurface = false;
            foreach (var contact in collision.contacts)
            {
                if (Mathf.Abs(contact.normal.y) > 0.5f)
                {
                    bool abovePlatform = collision.collider.transform.position.y > transform.position.y;
                    if ((player.GravityDirection == 1 && abovePlatform) ||
                        (player.GravityDirection == -1 && !abovePlatform))
                    {
                        isStandingSurface = true;
                        break;
                    }
                }
            }

            if (isStandingSurface)
            {
                player.SetStandingPlatform(this);
            }
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (!collision.collider.CompareTag("Player"))
                return;

            var player = collision.collider.GetComponent<PlayerController>();
            if (player != null)
            {
                player.ClearStandingPlatform(this);
            }
        }
    }
}
