using UnityEngine;
using Flip.Player;

namespace Flip.Gameplay
{
    /// <summary>
    /// Mechanical Bat swarm that flies continuously from right to left until exiting the left map boundary.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class MechanicalBat : MonoBehaviour
    {
        [SerializeField] private float speed = 4f;
        [SerializeField] private float exitLeftX = -6f;

        private bool _exited;

        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void Update()
        {
            if (Flip.Managers.DeveloperSettings.Instance != null && !Flip.Managers.DeveloperSettings.Instance.EnableMechanicalBat)
                return;

            if (_exited)
                return;

            float activeSpeed = Flip.Managers.DeveloperSettings.Instance != null ? Flip.Managers.DeveloperSettings.Instance.MechanicalBatSpeed : speed;
            transform.position += Vector3.left * (activeSpeed * Time.deltaTime);
            if (transform.position.x <= exitLeftX)
            {
                _exited = true;
                gameObject.SetActive(false);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (Flip.Managers.DeveloperSettings.Instance != null && !Flip.Managers.DeveloperSettings.Instance.EnableMechanicalBat)
                return;

            if (!other.CompareTag("Player"))
                return;

            var player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                Flip.Managers.AudioManager.Instance?.PlayBatHit();
                int dmg = Flip.Managers.DeveloperSettings.Instance != null ? Flip.Managers.DeveloperSettings.Instance.EnemyLifeReduction : 1;
                player.Die(dmg);
            }
        }
    }
}
