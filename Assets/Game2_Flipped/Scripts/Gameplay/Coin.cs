using UnityEngine;
using Flip.Managers;

namespace Flip.Gameplay
{
    /// <summary>
    /// Collectible coin that increments the player's coin count on contact.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Coin : MonoBehaviour
    {
        [SerializeField] private int value = 1;
        private bool _collected;

        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_collected || !other.CompareTag("Player"))
                return;

            _collected = true;
            if (GameManager.Instance != null)
            {
                int coinVal = DeveloperSettings.Instance != null ? DeveloperSettings.Instance.CoinValue : value;
                GameManager.Instance.AddCoin(coinVal);
            }

            AudioManager.Instance?.PlayCoin();
            Destroy(gameObject);
        }
    }
}
