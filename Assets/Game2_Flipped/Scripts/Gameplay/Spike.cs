using UnityEngine;
using Flip.Managers;

namespace Flip.Gameplay
{
    /// <summary>
    /// Hazard spike that restarts the current level when touched by the player.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Spike : MonoBehaviour
    {
        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
                return;

            var player = other.GetComponent<Flip.Player.PlayerController>();
            if (player != null)
            {
                player.Die();
                return;
            }

            AudioManager.Instance?.PlayDeath();

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.RestartLevel();
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(
                    UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            }
        }
    }
}
