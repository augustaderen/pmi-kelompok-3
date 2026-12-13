using UnityEngine;

public class GroundDestroyer : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("BuahSegar") || other.CompareTag("BuahBusuk"))
        {
            Destroy(other.gameObject);
        }
    }
}

