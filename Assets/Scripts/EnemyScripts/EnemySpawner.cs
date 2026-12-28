using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;
    public Camera playerCamera;
    public LayerMask obstacleMask;
    public float minSpawnDistance = 8f;
    public float maxSpawnDistance = 15f;
    public bool autoSpawnRandomly = true;
    public float minSpawnInterval = 10f;
    public float maxSpawnInterval = 25f;
    public KeyCode testSpawnKey = KeyCode.H;
    public bool spawnInFrontOnTestKey = false;
    private float nextSpawnTimer;
    private GameObject activeEnemy;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (playerCamera == null) playerCamera = Camera.main;
        if (player == null && Camera.main != null) player = Camera.main.transform;
        ResetSpawnTimer();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(testSpawnKey))
        {
            Debug.Log("Pressed H");
            SpawnEnemy(spawnInFrontOnTestKey);
        }

        if (autoSpawnRandomly && activeEnemy == null)
        {
            nextSpawnTimer -= Time.deltaTime;
            if (nextSpawnTimer <= 0f)
            {
                SpawnEnemy(false);
                ResetSpawnTimer();
            }
        }
    }

    public void SpawnEnemy(bool inFrontOfPlayer)
    {
        if (activeEnemy != null) Destroy(activeEnemy);

        if (TryGetValidSpawnPosition(inFrontOfPlayer, out Vector3 spawnPos))
        {
        Vector3 lookTarget = new Vector3(player.position.x, spawnPos.y, player.position.z);
        Quaternion spawnRot = Quaternion.LookRotation (lookTarget - spawnPos);

        activeEnemy = Instantiate(enemyPrefab, spawnPos, spawnRot);   
        Debug.Log("Enemy spawned at " + spawnPos);
        }
        else
        {
            Debug.LogWarning("Spawn failed");
        }
    }

    private bool TryGetValidSpawnPosition(bool inFrontOfPlayer, out Vector3 validPosition)
    {
        for (int i = 0; i < 30; i++)
        {
            Vector3 direction;
            if (inFrontOfPlayer)
            {
                Vector3 forward = new Vector3(player.forward.x, 0f, player.forward.z).normalized;
                direction = Quaternion.Euler(0f, Random.Range(-35f, 35f), 0f) * forward;
            }
            else
            {
                Vector2 randomCircle = Random.insideUnitCircle.normalized;
                direction = new Vector3(randomCircle.x, 0f, randomCircle.y);
            }

            float distance = Random.Range(minSpawnDistance, maxSpawnDistance);
            Vector3 candidatePos = player.position + direction * distance;

            if (NavMesh.SamplePosition(candidatePos, out NavMeshHit hit, 4f, NavMesh.AllAreas))
            {
                if (inFrontOfPlayer || IsHiddenFromPlayer(hit.position))
                {
                    validPosition = hit.position;
                    return true;
                }
            }
        }

        validPosition = Vector3.zero;
        return false;
    }

    private bool IsHiddenFromPlayer(Vector3 spawnPos)
    {
        if (playerCamera == null) return true;

        Vector3 checkPoint = spawnPos + Vector3.up * 1.2f;
        Vector3 camPos = playerCamera.transform.position;
        Vector3 dirToSpawn = (checkPoint - camPos).normalized;

        if (Vector3.Dot(playerCamera.transform.forward, dirToSpawn) <= 0.1f) return true;

        float dist = Vector3.Distance(camPos, checkPoint);
        if (Physics.Raycast(camPos, dirToSpawn, dist, obstacleMask)) return true;

        return false;
    }

    private void ResetSpawnTimer()
    {
        nextSpawnTimer = Random.Range(minSpawnInterval, maxSpawnInterval);
    }
}
