using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject asteroidPrefab;
    public float spawnInterval = 1f;
    public float spawnRangeX = 8f;
    public float spawnY = 12f;
    public float spawnZ = -15f;
    
    private float timer = 0f;
    private float currentSpeed = 3f;
    private float currentSpawnInterval = 1f;

    void Start()
    {
        currentSpawnInterval = spawnInterval;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= currentSpawnInterval)
        {
            SpawnAsteroid();
            timer = 0f;
        }
    }

    void SpawnAsteroid()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        Vector3 position = new Vector3(randomX, spawnY, spawnZ);
        GameObject newAsteroid = Instantiate(asteroidPrefab, position, Quaternion.identity);
        
        Asteroid asteroidScript = newAsteroid.GetComponent<Asteroid>();
        if (asteroidScript != null)
        {
            asteroidScript.speed = currentSpeed;
        }
    }
    
    public void IncreaseDifficulty()
    {
        // Увеличиваем скорость астероидов
        currentSpeed += 0.5f;
        
        // Уменьшаем интервал спавна (чаще появляются)
        currentSpawnInterval = Mathf.Max(0.4f, currentSpawnInterval - 0.1f);
        
        Debug.Log($"Сложность повышена! Скорость: {currentSpeed}, Интервал: {currentSpawnInterval}");
    }
}