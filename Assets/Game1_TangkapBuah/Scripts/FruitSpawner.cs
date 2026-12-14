using UnityEngine;

namespace TangkapBuah
{
public class FruitSpawner : MonoBehaviour
{
    [Header("Fruit Prefabs")]
    [SerializeField] private GameObject[] freshFruitPrefabs;
    [SerializeField] private GameObject rottenFruitPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float baseSpawnInterval = 1.2f;
    [SerializeField] private float minSpawnInterval = 0.45f;
    [SerializeField] private float baseFallSpeed = 2.0f;
    [SerializeField] private float maxFallSpeed = 7.5f;
    [SerializeField] private float spawnPaddingX = 0.7f;
    [SerializeField] private float spawnOffsetY = 1.0f;

    private float spawnTimer;
    private float currentSpawnInterval;
    private float currentFallSpeed;

    private void Start()
    {
        ResetDifficulty();
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            return;
        }

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= currentSpawnInterval)
        {
            spawnTimer = 0f;
            SpawnFruit();
        }
    }

    public void ResetDifficulty()
    {
        currentSpawnInterval = baseSpawnInterval;
        currentFallSpeed = baseFallSpeed;
        spawnTimer = 0f;
    }

    public void UpdateDifficulty(int difficultyLevel)
    {
        currentSpawnInterval = Mathf.Max(minSpawnInterval, baseSpawnInterval - difficultyLevel * 0.1f);
        currentFallSpeed = Mathf.Min(maxFallSpeed, baseFallSpeed + difficultyLevel * 0.6f);
    }

    public void ClearAllFruits()
    {
        foreach (GameObject fruit in GameObject.FindGameObjectsWithTag("BuahSegar"))
        {
            Destroy(fruit);
        }
        foreach (GameObject fruit in GameObject.FindGameObjectsWithTag("BuahBusuk"))
        {
            Destroy(fruit);
        }
    }

    private void SpawnFruit()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        float minX = cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0f)).x + spawnPaddingX;
        float maxX = cam.ViewportToWorldPoint(new Vector3(1f, 0f, 0f)).x - spawnPaddingX;
        float topY = cam.ViewportToWorldPoint(new Vector3(0f, 1f, 0f)).y + spawnOffsetY;

        Vector3 spawnPos = new Vector3(Random.Range(minX, maxX), topY, 0f);

        bool spawnFresh = Random.value < 0.75f;
        GameObject prefabToSpawn = null;

        if (spawnFresh && freshFruitPrefabs != null && freshFruitPrefabs.Length > 0)
        {
            prefabToSpawn = freshFruitPrefabs[Random.Range(0, freshFruitPrefabs.Length)];
        }
        else if (rottenFruitPrefab != null)
        {
            prefabToSpawn = rottenFruitPrefab;
        }

        if (prefabToSpawn == null) return;

        GameObject spawned = Instantiate(prefabToSpawn, spawnPos, Quaternion.Euler(0f, 0f, Random.Range(-20f, 20f)));
        Rigidbody2D rb = spawned.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = new Vector2(0f, -currentFallSpeed);
            rb.angularVelocity = Random.Range(-90f, 90f);
        }
    }
}


}

