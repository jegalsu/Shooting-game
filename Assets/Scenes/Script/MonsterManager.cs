using UnityEngine;

public class MonsterManager : MonoBehaviour
{
    [Header("몬스터 설정")]
    public GameObject[] monsterPrefabs;

    [Header("보스 설정")]
    public GameObject bossPrefab;
    public float bossSpawnTime = 60f;   // 1분(60초) 후 보스 등장
    public float bossSpawnX = 0f;       // 화면 중앙 X 좌표
    public float bossSpawnHeight = 8.5f; // 보스 스폰 Y 높이 (일반 몬스터보다 높게 설정 가능)
    public bool stopNormalSpawnOnBoss = true;

    [Header("몬스터 부모 설정")]
    public Transform monsterParent;

    [Header("소환 설정")]
    public float spawnInterval = 2f;
    public int maxMonsters = 10;

    [Header("소환 위치")]
    public float spawnHeight = 6f;
    public float spawnRangeX = 7f;

    [Header("난이도 설정")]
    public bool increaseDifficulty = true;
    public float difficultyIncreaseRate = 0.05f;
    public float minSpawnInterval = 0.5f;

    private float nextSpawnTime;
    private float elapsedTime;
    private bool bossSpawned = false;

    void Update()
    {
        elapsedTime += Time.deltaTime;

        // 1분이 지나면 보스 소환 (1회)
        if (!bossSpawned && elapsedTime >= bossSpawnTime)
        {
            SpawnBoss();
        }

        // 보스가 등장했고 일반 몬스터 소환을 멈추기로 했다면 중단
        if (bossSpawned && stopNormalSpawnOnBoss)
            return;

        if (Time.time >= nextSpawnTime)
        {
            if (GameObject.FindGameObjectsWithTag("Monster").Length < maxMonsters)
            {
                SpawnMonster();
            }

            nextSpawnTime = Time.time + GetCurrentSpawnInterval();
        }
    }

    void SpawnBoss()
    {
        bossSpawned = true;

        if (bossPrefab == null)
        {
            Debug.LogWarning("Boss Prefab이 설정되지 않았습니다!");
            return;
        }

        Vector3 bossSpawnPos = new Vector3(
            bossSpawnX,
            bossSpawnHeight,
            0f
        );

        Instantiate(
            bossPrefab,
            bossSpawnPos,
            Quaternion.identity,
            monsterParent
        );

        Debug.Log("보스 등장! 위치: " + bossSpawnPos);
    }

    void SpawnMonster()
    {
        if (monsterPrefabs == null || monsterPrefabs.Length == 0)
            return;

        if (monsterParent == null)
        {
            Debug.LogError("Monster Parent를 설정해주세요!");
            return;
        }

        int randomIndex = Random.Range(0, monsterPrefabs.Length);
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);

        Vector3 spawnPosition = new Vector3(
            randomX,
            spawnHeight,
            0f
        );

        Instantiate(
            monsterPrefabs[randomIndex],
            spawnPosition,
            Quaternion.identity,
            monsterParent
        );
    }

    float GetCurrentSpawnInterval()
    {
        if (!increaseDifficulty)
            return spawnInterval;

        float interval = spawnInterval - elapsedTime * difficultyIncreaseRate;

        return Mathf.Max(interval, minSpawnInterval);
    }
}