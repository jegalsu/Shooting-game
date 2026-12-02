using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    [Header("플레이어 설정")]
    public float speed = 5f;
    public int maxHp = 3; // 하트 3개 기준

    private int currentHp;

    [Header("무적 및 피격 연출")]
    public float invincibilityDuration = 1.2f;
    public float blinkInterval = 0.1f;
    [Range(0.1f, 0.9f)]
    public float blinkAlpha = 0.35f;

    private bool isInvincible = false;
    private SpriteRenderer spriteRenderer;
    private Coroutine invincibilityCoroutine;

    [Header("하트 UI 설정")]
    public Image[] heartImages; // 인스펙터에서 하트 UI Image 3개를 순서대로 연결

    [Header("총알 설정")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.3f;
    public float minFireRate = 0.08f;        // 최소 발사 간격(연사 속도 상한선)
    public float fireRateDecreasePerItem = 0.03f; // 아이템 1개당 줄어드는 발사 간격
    public float bulletSpeed = 10f;          // 시작 총알 이동 속도
    public float maxBulletSpeed = 22f;       // 최대 총알 이동 속도
    public float spreadAngle = 20f;
    public int bulletCount = 1;
    public int maxBulletCount = 5;

    [Header("화면 이동 제한")]
    public Camera mainCamera;
    public float boundaryPadding = 0.3f;

    [Header("파괴 이펙트 설정")]
    public GameObject destroyEffectPrefab;
    public float effectLifeTime = 1.0f;

    private Rigidbody2D rb;
    private float nextFireTime;

    private float minX;
    private float maxX;
    private float minY;
    private float maxY;

    private bool isDead = false;
    private bool isVictory = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (mainCamera == null)
            mainCamera = Camera.main;

        currentHp = maxHp;
        UpdateHeartUI();

        float height = mainCamera.orthographicSize;
        float width = height * mainCamera.aspect;
        Vector3 cameraPos = mainCamera.transform.position;

        minX = cameraPos.x - width + boundaryPadding;
        maxX = cameraPos.x + width - boundaryPadding;
        minY = cameraPos.y - height + boundaryPadding;
        maxY = cameraPos.y + height - boundaryPadding;

        Debug.Log("플레이어 생성! 체력: " + currentHp);
    }

    void Update()
    {
        if (isDead || isVictory)
            return;

        if (Input.GetKey(KeyCode.Space) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void FixedUpdate()
    {
        if (isDead || isVictory)
            return;

        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        Vector2 move = new Vector2(x, y).normalized;
        Vector2 nextPosition = rb.position + move * speed * Time.fixedDeltaTime;

        nextPosition.x = Mathf.Clamp(nextPosition.x, minX, maxX);
        nextPosition.y = Mathf.Clamp(nextPosition.y, minY, maxY);

        rb.MovePosition(nextPosition);
    }

    // 승리 시 플레이어 이동 및 공격 정지
    public void SetVictoryState(bool victory)
    {
        isVictory = victory;

        if (isVictory)
        {
            if (invincibilityCoroutine != null)
            {
                StopCoroutine(invincibilityCoroutine);
                invincibilityCoroutine = null;
            }

            SetSpriteAlpha(1f);
            isInvincible = false;

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }
        }
    }

    public void AddBulletCount(int amount)
    {
        if (isDead || amount <= 0)
            return;

        bulletCount = Mathf.Clamp(bulletCount + amount, 1, maxBulletCount);
        Debug.Log("현재 총알 개수: " + bulletCount);
    }

    // 총알 이동 속도와 발사 속도를 함께 증가
    public void AddBulletSpeed(float speedAmount)
    {
        if (isDead || speedAmount <= 0f)
            return;

        bulletSpeed = Mathf.Clamp(bulletSpeed + speedAmount, 1f, maxBulletSpeed);
        fireRate = Mathf.Max(minFireRate, fireRate - fireRateDecreasePerItem);

        Debug.Log($"총알 속도: {bulletSpeed}, 발사 간격(fireRate): {fireRate}");
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null || bulletCount <= 0)
            return;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = 0f;

            if (bulletCount > 1)
            {
                float t = (float)i / (bulletCount - 1);
                angle = Mathf.Lerp(-spreadAngle, spreadAngle, t);
            }

            GameObject bulletObj = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
            Bullet bullet = bulletObj.GetComponent<Bullet>();

            if (bullet != null)
            {
                float rad = angle * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Sin(rad), Mathf.Cos(rad)).normalized;
                bullet.SetSpeed(bulletSpeed);
                bullet.SetDirection(dir);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || isVictory || isInvincible)
            return;

        currentHp = Mathf.Max(0, currentHp - damage);
        UpdateHeartUI();

        Debug.Log("플레이어 피격! 현재 체력: " + currentHp);

        if (currentHp <= 0)
        {
            Die();
            return;
        }

        if (invincibilityCoroutine != null)
            StopCoroutine(invincibilityCoroutine);

        invincibilityCoroutine = StartCoroutine(InvincibilityRoutine());
    }

    private IEnumerator InvincibilityRoutine()
    {
        isInvincible = true;
        float endTime = Time.time + invincibilityDuration;
        bool isTransparent = false;

        while (Time.time < endTime)
        {
            isTransparent = !isTransparent;
            SetSpriteAlpha(isTransparent ? blinkAlpha : 1f);
            yield return new WaitForSeconds(blinkInterval);
        }

        SetSpriteAlpha(1f);
        isInvincible = false;
        invincibilityCoroutine = null;
    }

    private void SetSpriteAlpha(float alpha)
    {
        if (spriteRenderer == null)
            return;

        Color color = spriteRenderer.color;
        color.a = alpha;
        spriteRenderer.color = color;
    }

    // 하트 3개 중 현재 체력만큼만 활성화
    private void UpdateHeartUI()
    {
        if (heartImages == null)
            return;

        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] != null)
            {
                heartImages[i].gameObject.SetActive(i < currentHp);
            }
        }
    }

    // 체력 회복 시에도 활용할 수 있는 헬퍼 메서드
    public void Heal(int amount)
    {
        if (isDead)
            return;

        currentHp = Mathf.Min(maxHp, currentHp + amount);
        UpdateHeartUI();
    }

    private void SpawnDestroyEffect()
    {
        if (destroyEffectPrefab == null)
            return;

        GameObject effectObj = Instantiate(
            destroyEffectPrefab,
            transform.position,
            Quaternion.identity
        );

        if (effectLifeTime > 0f)
        {
            Destroy(effectObj, effectLifeTime);
        }
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (invincibilityCoroutine != null)
        {
            StopCoroutine(invincibilityCoroutine);
            invincibilityCoroutine = null;
        }
        SetSpriteAlpha(1f);
        isInvincible = false;

        Debug.Log("플레이어 사망!");

        SpawnDestroyEffect();

        if (GameOverUI.Instance != null)
        {
            GameOverUI.Instance.ShowGameOver();
        }

        Destroy(gameObject);
    }
}