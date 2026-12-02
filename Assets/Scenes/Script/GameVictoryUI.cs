using UnityEngine;

public class GameVictoryUI : MonoBehaviour
{
    public static GameVictoryUI Instance;

    [Header("승리 UI 설정")]
    [SerializeField] private GameObject victoryPanel;

    [Header("스포너 설정")]
    [SerializeField] private MonsterManager monsterManager; // 비워두어도 자동으로 찾아 비활성화

    [Header("승리 시 정리 설정")]
    [SerializeField] private string monsterTag = "Monster";
    [SerializeField] private bool destroyEnemyBullets = true;
    [SerializeField] private string enemyBulletTag = "EnemyBullet";

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        if (monsterManager == null)
            monsterManager = FindFirstObjectByType<MonsterManager>();
    }

    public void ShowVictory()
    {
        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player != null)
        {
            player.SetVictoryState(true);
        }

        // 1. 승리 UI 표시 (Time.timeScale은 건드리지 않아 게임이 멈추지 않음)
        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        // 2. MonsterManager 비활성화로 추가 몬스터/보스 소환 차단
        StopMonsterSpawning();

        // 3. "Monster" 태그 오브젝트들을 파괴 연출(Die)로 순차/일괄 정리
        DestroyMonstersWithEffect();

        // 4. 적 투사체 정리
        if (destroyEnemyBullets)
        {
            ClearEnemyBullets();
        }
    }

    private void StopMonsterSpawning()
    {
        if (monsterManager == null)
            monsterManager = FindFirstObjectByType<MonsterManager>();

        if (monsterManager != null)
        {
            monsterManager.enabled = false;
        }
    }

    private void DestroyMonstersWithEffect()
    {
        if (string.IsNullOrEmpty(monsterTag) || !HasTag(monsterTag))
            return;

        GameObject[] monsters = GameObject.FindGameObjectsWithTag(monsterTag);
        foreach (GameObject monsterObj in monsters)
        {
            if (monsterObj == null)
                continue;

            // 자식이나 루트에 붙은 Monster 컴포넌트를 찾아 Die() 호출
            Monster monster = monsterObj.GetComponent<Monster>();
            if (monster == null)
                monster = monsterObj.GetComponentInParent<Monster>();

            if (monster != null)
            {
                // Monster.Die()가 protected라면 아래 참고 안내대로 호출 가능하게 열어두세요.
                monster.TriggerVictoryDestroy();
            }
            else
            {
                Destroy(monsterObj);
            }
        }
    }

    private void ClearEnemyBullets()
    {
        EnemyBullet[] bullets = FindObjectsByType<EnemyBullet>(FindObjectsSortMode.None);
        foreach (EnemyBullet bullet in bullets)
        {
            if (bullet != null)
            {
                Destroy(bullet.gameObject);
            }
        }

        if (!string.IsNullOrEmpty(enemyBulletTag) && HasTag(enemyBulletTag))
        {
            GameObject[] taggedBullets = GameObject.FindGameObjectsWithTag(enemyBulletTag);
            foreach (GameObject bulletObj in taggedBullets)
            {
                if (bulletObj != null)
                {
                    Destroy(bulletObj);
                }
            }
        }
    }

    private bool HasTag(string tagName)
    {
        try
        {
            GameObject.FindWithTag(tagName);
            return true;
        }
        catch (UnityException)
        {
            return false;
        }
    }
}