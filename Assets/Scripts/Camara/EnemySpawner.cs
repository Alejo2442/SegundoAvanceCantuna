using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Prefab del enemigo")]
    public GameObject enemyPrefab;

    [Header("Dificultad por tiempo")]
    [SerializeField] private float baseSpawnInterval = 1f;
    [SerializeField] private float minSpawnInterval = 0.1f;
    [SerializeField] private float spawnIntervalReduction = 0.05f;
    [SerializeField] private int   baseEnemiesPerBatch = 8;
    [SerializeField] private float enemyGrowthRate = 0.1f;

    [Header("Spawn en bordes de cámara")]
    [SerializeField] private float spawnMargin = 1f;

    [Header("Límite de enemigos")]
    [SerializeField] private int maxEnemies = 1000;

    private float gameTime   = 0f;
    private float spawnTimer = 0f;
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        gameTime   += Time.deltaTime;
        spawnTimer += Time.deltaTime;

        float interval = Mathf.Max(minSpawnInterval, baseSpawnInterval - gameTime * spawnIntervalReduction);

        if (spawnTimer >= interval)
        {
            spawnTimer = 0f;
            int batch = baseEnemiesPerBatch + Mathf.FloorToInt(gameTime * enemyGrowthRate);
            for (int i = 0; i < batch; i++)
                SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        if (GameObject.FindGameObjectsWithTag("Enemy").Length >= maxEnemies) return;
        if (mainCamera == null) { mainCamera = Camera.main; return; }

        Instantiate(enemyPrefab, GetCameraEdgePosition(), Quaternion.identity);
    }

    Vector3 GetCameraEdgePosition()
    {
        float camH   = mainCamera.orthographicSize + spawnMargin;
        float camW   = mainCamera.orthographicSize * mainCamera.aspect + spawnMargin;
        Vector3 camPos = mainCamera.transform.position;

        switch (Random.Range(0, 4))
        {
            case 0: return new Vector3(Random.Range(camPos.x - camW, camPos.x + camW), camPos.y + camH, 0);
            case 1: return new Vector3(Random.Range(camPos.x - camW, camPos.x + camW), camPos.y - camH, 0);
            case 2: return new Vector3(camPos.x - camW, Random.Range(camPos.y - camH, camPos.y + camH), 0);
            default: return new Vector3(camPos.x + camW, Random.Range(camPos.y - camH, camPos.y + camH), 0);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (Camera.main == null) return;
        float camH = Camera.main.orthographicSize + spawnMargin;
        float camW = Camera.main.orthographicSize * Camera.main.aspect + spawnMargin;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(Camera.main.transform.position, new Vector3(camW * 2, camH * 2, 0));
    }
}
