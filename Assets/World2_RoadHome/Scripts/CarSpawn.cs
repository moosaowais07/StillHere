using UnityEngine;

public class CarSpawner : MonoBehaviour
{
    public GameObject[] carPrefabs;
    public GameObject truckPrefab;
    public Transform player;
    public float spawnDistanceAhead = 15f;
    public float spawnDistanceAtEnd = 22f;
    public float spawnY = -0.85f;
    public float truckSpawnY = -0.6f;
    public float carSpeed = 9f;
    public float carSpeedAtEnd = 13f;
    public float minDelay = 2f;
    public float maxDelay = 4f;
    public float despawnX = -9999f;
    public float maxSpawnX = 9999f;

    public float rampStartX = 0f;
    public float rampEndX = 175f;
    public float delayScaleAtEnd = 0.5f;
    public float truckChanceAtEnd = 0.3f;

    public ObjectPooling pool;

    [HideInInspector] public bool levelOver;
    float timer;

    float Progress()
    {
        return Mathf.Clamp01(Mathf.InverseLerp(rampStartX, rampEndX, player.position.x));
    }

    float NextDelay()
    {
        float scale = Mathf.Lerp(1f, delayScaleAtEnd, Progress());
        return Random.Range(minDelay, maxDelay) * scale;
    }

    void Start()
    {
        timer = NextDelay();
    }

    void Update()
    {
        if (levelOver) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        float p = Progress();
        float speed = Mathf.Lerp(carSpeed, carSpeedAtEnd, p);
        float ahead = Mathf.Lerp(spawnDistanceAhead, spawnDistanceAtEnd, p);
        float spawnX = player.position.x + ahead;

        if (spawnX <= maxSpawnX)
        {
            bool useTruck = truckPrefab != null && Random.value < truckChanceAtEnd * p;

            GameObject prefab = null;
            float y = spawnY;
            if (useTruck)
            {
                prefab = truckPrefab;
                y = truckSpawnY;
            }
            else if (carPrefabs.Length > 0)
            {
                prefab = carPrefabs[Random.Range(0, carPrefabs.Length)];
            }

            if (prefab != null)
            {
                GameObject car = pool.Get(prefab, new Vector3(spawnX, y, 0f), Quaternion.identity);
                CarEnemy enemy = car.GetComponent<CarEnemy>();
                if (enemy != null)
                {
                    enemy.speed = speed;
                    enemy.despawnX = despawnX;
                    enemy.pool = pool;
                }
            }
        }

        timer = NextDelay();
    }
}