using UnityEngine;

namespace Flip.Player
{
    /// <summary>
    /// Detects whether the player is standing on solid ground (floor or ceiling).
    /// </summary>
    public class GroundChecker : MonoBehaviour
    {
        [Header("Ground Check Settings")]
        [SerializeField] private Vector2 boxSize = new Vector2(0.75f, 0.12f);
        [SerializeField] private float checkDistance = 0.5f;
        [SerializeField] private LayerMask groundLayer;

        public bool IsGrounded { get; private set; }

        /// <summary>
        /// Checks for ground in the current gravity direction (1 = normal down, -1 = flipped up).
        /// </summary>
        public bool CheckGround(int gravityDirection)
        {
            Vector2 origin = (Vector2)transform.position + Vector2.down * (checkDistance * gravityDirection);
            IsGrounded = Physics2D.OverlapBox(origin, boxSize, 0f, groundLayer) != null;
            return IsGrounded;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = IsGrounded ? Color.green : Color.red;
            Vector3 origin = transform.position + Vector3.down * checkDistance;
            Gizmos.DrawWireCube(origin, boxSize);
        }
    }
}
