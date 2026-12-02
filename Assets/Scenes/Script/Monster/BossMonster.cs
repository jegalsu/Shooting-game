using System.Collections;
using UnityEngine;

public class BossMonster : Monster
{
    public enum AttackPatternType
    {
        SteadyFourWay,      // 제자리 4곳 직선 발사
        HorizontalSweepShot,  // 좌우 여러 번 왕복 후 중앙 복귀하며 4곳 직선 발사
        RapidBurstShot        // 빠른 간격으로 4곳 직선 연사
    }

    [Header("보스 진입 이동 설정")]
    [SerializeField] private float stopY = 2.5f;
    private bool hasReachedPosition = false;

    [Header("좌우 이동 패턴 설정")]
    [SerializeField] private float patrolSpeed = 2.6f;        // 좌우 왕복 속도
    [SerializeField] private float moveRangeX = 2.2f;         // 좌우 이동 한계
    [SerializeField] private float returnToCenterTime = 1.0f; // 종료 직전 중앙(0) 복귀 시간
    private int moveDirection = 1; // 1: 오른쪽, -1: 왼쪽

    [Header("보스 공격 설정 (4곳 직선 전용)")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform[] firePoints; // 발사 지점 4개
    [SerializeField] private bool useFirePointUpDirection = false; // false: 무조건 아래(Vector2.down), true: firePoint의 up 방향 직선

    [Header("패턴별 지속 시간(초)")]
    [SerializeField] private float steadyDuration = 3.5f;
    [SerializeField] private float sweepDuration = 9.0f;
    [SerializeField] private float burstDuration = 3.5f;
    [SerializeField] private bool randomPatternOrder = false;

    [Header("패턴별 발사 간격")]
    [SerializeField] private float steadyFireInterval = 1.2f;
    [SerializeField] private float sweepFireInterval = 0.65f;
    [SerializeField] private float burstFireInterval = 0.35f;

    [Header("보스 피격/사망 연출 설정")]
    [SerializeField] private bool dealContactDamageToPlayer = true; // 플레이어와 부딪힐 때 데미지만 줄지 여부(파괴는 안 함)
    [SerializeField] private float hitAnimPauseDuration = 0.12f;   // 피격 시 애니메이션 멈춤 시간(초)
    [SerializeField] private GameObject smallExplosionPrefab;      // 몸에 터질 작은 파괴 이펙트 프리팹
    [SerializeField] private GameObject bigExplosionPrefab;        // 마지막에 터질 큰 폭발 이펙트 프리팹
    [SerializeField] private int smallExplosionCount = 8;          // 작은 폭발 횟수
    [SerializeField] private float smallExplosionInterval = 0.14f; // 작은 폭발 간격(초)
    [SerializeField] private Vector2 explosionAreaOffset = new Vector2(1.2f, 1.0f); // 보스 몸 기준 폭발 범위
    [SerializeField] private float smallEffectLifeTime = 0.8f;
    [SerializeField] private float bigEffectLifeTime = 1.5f;
    [SerializeField] private float delayAfterBigExplosion = 0.15f;

    private AttackPatternType currentPattern = AttackPatternType.SteadyFourWay;
    private int currentPatternIndex = 0;
    private float patternTimer = 0f;
    private float nextFireTime = 0f;
    private bool isDeathSequenceRunning = false;

    private Animator bossAnimator;
    private Coroutine hitAnimPauseCoroutine;

    protected override void Start()
    {
        base.Start();

        // 스프라이트 렌더러 및 애니메이터가 자식 오브젝트에 있는 경우도 대비
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (bossAnimator == null)
            bossAnimator = GetComponentInChildren<Animator>();

        if (spriteRenderer != null && originalSprite == null)
            originalSprite = spriteRenderer.sprite;

        currentPatternIndex = 0;
        ApplyPattern(currentPatternIndex);
    }

    protected override void Update()
    {
        if (isDeathSequenceRunning)
            return;

        // 부모의 CheckScreenExit()은 호출하지 않아 화면 밖 판정으로 삭제되지 않음
        if (!hasReachedPosition)
        {
            MoveToBattlePosition();
            return;
        }

        UpdatePatternTimer();
        ExecuteCurrentPatternMovement();
        ExecuteCurrentPatternAttack();
    }

    // 플레이어와 부딪혀도 보스는 파괴되지 않음
    protected override void CheckPlayerCollision(GameObject other)
    {
        if (isDeathSequenceRunning)
            return;

        if (dealContactDamageToPlayer && other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponentInParent<PlayerMovement>();
            if (player != null)
            {
                player.TakeDamage(contactDamage);
            }
        }
    }

    // 1. 전투 위치(stopY)까지 내려온 뒤 멈춤
    private void MoveToBattlePosition()
    {
        if (transform.position.y > stopY)
        {
            float nextY = Mathf.MoveTowards(
                transform.position.y,
                stopY,
                speed * Time.deltaTime
            );

            transform.position = new Vector3(
                transform.position.x,
                nextY,
                transform.position.z
            );
        }
        else
        {
            transform.position = new Vector3(
                transform.position.x,
                stopY,
                transform.position.z
            );
            hasReachedPosition = true;
            patternTimer = 0f;
            nextFireTime = Time.time + 0.4f;
            Debug.Log("보스 전투 위치 도착! 패턴 시작: " + currentPattern);
        }
    }

    private float GetCurrentPatternDuration()
    {
        switch (currentPattern)
        {
            case AttackPatternType.HorizontalSweepShot:
                return sweepDuration;
            case AttackPatternType.RapidBurstShot:
                return burstDuration;
            case AttackPatternType.SteadyFourWay:
            default:
                return steadyDuration;
        }
    }

    // 2. 패턴 지속 시간 관리 및 다음 패턴 전환
    private void UpdatePatternTimer()
    {
        patternTimer += Time.deltaTime;
        float currentDuration = GetCurrentPatternDuration();

        if (patternTimer >= currentDuration)
        {
            patternTimer = 0f;

            int patternCount = System.Enum.GetValues(typeof(AttackPatternType)).Length;

            if (randomPatternOrder && patternCount > 1)
            {
                int nextIndex;
                do
                {
                    nextIndex = Random.Range(0, patternCount);
                } while (nextIndex == currentPatternIndex);

                currentPatternIndex = nextIndex;
            }
            else
            {
                currentPatternIndex = (currentPatternIndex + 1) % patternCount;
            }

            ApplyPattern(currentPatternIndex);
        }
    }

    private void ApplyPattern(int index)
    {
        currentPattern = (AttackPatternType)index;

        if (currentPattern == AttackPatternType.HorizontalSweepShot)
        {
            if (transform.position.x >= moveRangeX)
                moveDirection = -1;
            else if (transform.position.x <= -moveRangeX)
                moveDirection = 1;
        }

        nextFireTime = Time.time + 0.25f;
        Debug.Log("보스 패턴 변경 -> " + currentPattern);
    }

    // 3. 패턴별 이동 처리
    private void ExecuteCurrentPatternMovement()
    {
        if (currentPattern == AttackPatternType.HorizontalSweepShot)
        {
            float remainingTime = GetCurrentPatternDuration() - patternTimer;

            // 패턴 종료 직전에는 중앙(x = 0)으로 복귀
            if (remainingTime <= returnToCenterTime)
            {
                float nextX = Mathf.MoveTowards(
                    transform.position.x,
                    0f,
                    patrolSpeed * Time.deltaTime
                );
                transform.position = new Vector3(nextX, stopY, transform.position.z);
                return;
            }

            float sweptX = transform.position.x + moveDirection * patrolSpeed * Time.deltaTime;

            if (sweptX >= moveRangeX)
            {
                sweptX = moveRangeX;
                moveDirection = -1;
            }
            else if (sweptX <= -moveRangeX)
            {
                sweptX = -moveRangeX;
                moveDirection = 1;
            }

            transform.position = new Vector3(sweptX, stopY, transform.position.z);
        }
        else
        {
            transform.position = new Vector3(transform.position.x, stopY, transform.position.z);
        }
    }

    // 4. 패턴별 공격 처리 (총알은 무조건 직선 발사)
    private void ExecuteCurrentPatternAttack()
    {
        float interval = GetCurrentFireInterval();

        if (Time.time < nextFireTime)
            return;

        ShootStraightFromFourPoints();
        nextFireTime = Time.time + interval;
    }

    private float GetCurrentFireInterval()
    {
        switch (currentPattern)
        {
            case AttackPatternType.HorizontalSweepShot:
                return sweepFireInterval;
            case AttackPatternType.RapidBurstShot:
                return burstFireInterval;
            case AttackPatternType.SteadyFourWay:
            default:
                return steadyFireInterval;
        }
    }

    private void ShootStraightFromFourPoints()
    {
        if (bulletPrefab == null || firePoints == null || firePoints.Length == 0)
            return;

        foreach (Transform firePoint in firePoints)
        {
            if (firePoint == null)
                continue;

            GameObject bulletObj = Instantiate(
                bulletPrefab,
                firePoint.position,
                Quaternion.identity
            );

            EnemyBullet enemyBullet = bulletObj.GetComponent<EnemyBullet>();
            if (enemyBullet != null)
            {
                Vector2 straightDir = useFirePointUpDirection
                    ? (Vector2)firePoint.up.normalized
                    : Vector2.down;

                enemyBullet.SetDirection(straightDir);
            }
        }
    }

    public override void TakeDamage(int damage)
    {
        if (isDeathSequenceRunning)
            return;

        base.TakeDamage(damage);

        // 사망으로 이어지지 않은 살아있는 피격 상태일 때만 애니메이션 일시 정지
        if (!isDeathSequenceRunning && gameObject.activeInHierarchy)
        {
            PauseAnimatorTemporarily(hitAnimPauseDuration);
        }
    }

    private void PauseAnimatorTemporarily(float duration)
    {
        if (bossAnimator == null)
            bossAnimator = GetComponentInChildren<Animator>();

        if (bossAnimator == null || duration <= 0f)
            return;

        if (hitAnimPauseCoroutine != null)
        {
            StopCoroutine(hitAnimPauseCoroutine);
        }

        hitAnimPauseCoroutine = StartCoroutine(HitAnimPauseRoutine(duration));
    }

    private IEnumerator HitAnimPauseRoutine(float duration)
    {
        bossAnimator.enabled = false;
        yield return new WaitForSeconds(duration);

        if (!isDeathSequenceRunning && bossAnimator != null)
        {
            bossAnimator.enabled = true;
        }

        hitAnimPauseCoroutine = null;
    }

    protected override void Die()
    {
        if (isDeathSequenceRunning)
            return;

        isDeathSequenceRunning = true;

        if (hitAnimPauseCoroutine != null)
        {
            StopCoroutine(hitAnimPauseCoroutine);
            hitAnimPauseCoroutine = null;
        }

        if (bossAnimator != null)
        {
            bossAnimator.enabled = false;
        }

        if (hitCoroutine != null)
        {
            StopCoroutine(hitCoroutine);
            hitCoroutine = null;
        }

        if (spriteRenderer != null && originalSprite != null)
        {
            spriteRenderer.sprite = originalSprite;
        }

        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
        foreach (Collider2D col in colliders)
        {
            col.enabled = false;
        }

        StartCoroutine(BossDeathSequence());
    }

    private IEnumerator BossDeathSequence()
    {
        Debug.Log("보스 파괴 연출 시작!");

        // 1. 몸 주변에 작은 파괴 이펙트 연속 생성
        for (int i = 0; i < smallExplosionCount; i++)
        {
            if (smallExplosionPrefab != null)
            {
                Vector3 randomOffset = new Vector3(
                    Random.Range(-explosionAreaOffset.x, explosionAreaOffset.x),
                    Random.Range(-explosionAreaOffset.y, explosionAreaOffset.y),
                    0f
                );

                GameObject smallEffect = Instantiate(
                    smallExplosionPrefab,
                    transform.position + randomOffset,
                    Quaternion.identity
                );

                if (smallEffectLifeTime > 0f)
                {
                    Destroy(smallEffect, smallEffectLifeTime);
                }
            }

            if (smallExplosionInterval > 0f)
            {
                yield return new WaitForSeconds(smallExplosionInterval);
            }
        }

        // 2. 큰 폭발 이펙트 생성
        if (bigExplosionPrefab != null)
        {
            GameObject bigEffect = Instantiate(
                bigExplosionPrefab,
                transform.position,
                Quaternion.identity
            );

            if (bigEffectLifeTime > 0f)
            {
                Destroy(bigEffect, bigEffectLifeTime);
            }
        }

        // 3. 아이템 드롭 및 승리 처리
        DropItem();

        if (delayAfterBigExplosion > 0f)
        {
            yield return new WaitForSeconds(delayAfterBigExplosion);
        }

        Debug.Log("보스 처치 완료! 게임 승리!");

        if (GameVictoryUI.Instance != null)
        {
            GameVictoryUI.Instance.ShowVictory();
        }
        else if (GameOverUI.Instance != null)
        {
            Debug.LogWarning("승리 UI 연결(GameVictoryUI)을 확인해주세요.");
        }

        Destroy(gameObject);
    }
}