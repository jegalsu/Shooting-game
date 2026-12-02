using UnityEngine;
using System.Collections;

public class Monster : MonoBehaviour
{
    [Header("몬스터 설정")]
    [SerializeField] protected float speed = 2f;
    [SerializeField] protected int maxHp = 3;
    [SerializeField] protected int contactDamage = 1;

    [Header("히트 설정")]
    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] protected Sprite hitSprite;
    [SerializeField] protected float hitDuration = 0.15f;

    [Header("화면 이탈 설정")]
    [SerializeField] protected Camera mainCamera;
    [SerializeField] protected float screenPadding = 0.5f;

    [Header("아이템 드롭 설정")]
    [SerializeField] protected GameObject[] dropItemPrefabs;
    [SerializeField, Range(0f, 1f)]
    protected float dropChance = 0.5f;

    [Header("파괴 이펙트 설정")]
    [SerializeField] protected GameObject destroyEffectPrefab;
    [SerializeField] protected float effectLifeTime = 1.0f;

    protected int currentHp;
    protected Sprite originalSprite;
    protected Coroutine hitCoroutine;
    protected Animator monsterAnimator;

    protected bool isRemoved;

    protected virtual void Start()
    {
        currentHp = maxHp;

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (monsterAnimator == null)
            monsterAnimator = GetComponentInChildren<Animator>();

        if (spriteRenderer != null)
            originalSprite = spriteRenderer.sprite;

        if (mainCamera == null)
            mainCamera = Camera.main;

        Debug.Log(name + " 생성! 체력: " + currentHp);
    }

    protected virtual void Update()
    {
        CheckScreenExit();
    }

    protected void CheckScreenExit()
    {
        if (mainCamera == null)
            return;

        Vector3 viewportPos =
            mainCamera.WorldToViewportPoint(transform.position);

        if (viewportPos.x < -screenPadding ||
            viewportPos.x > 1 + screenPadding ||
            viewportPos.y < -screenPadding ||
            viewportPos.y > 1 + screenPadding)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckPlayerCollision(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckPlayerCollision(collision.gameObject);
    }

    protected virtual void CheckPlayerCollision(GameObject other)
    {
        if (isRemoved)
            return;

        if (other.CompareTag("Player"))
        {
            PlayerMovement player =
                other.GetComponentInParent<PlayerMovement>();

            if (player != null)
            {
                player.TakeDamage(contactDamage);
            }

            isRemoved = true;
            Destroy(gameObject);
        }
    }

    public virtual void TakeDamage(int damage)
    {
        if (isRemoved)
            return;

        currentHp -= damage;

        Debug.Log(
            name + " 피격! 현재 체력: " + currentHp
        );

        if (hitCoroutine != null)
            StopCoroutine(hitCoroutine);

        hitCoroutine = StartCoroutine(HitEffect());

        if (currentHp <= 0)
            Die();
    }

    protected IEnumerator HitEffect()
    {
        if (spriteRenderer == null || hitSprite == null)
            yield break;

        bool wasAnimatorEnabled = false;
        if (monsterAnimator != null)
        {
            wasAnimatorEnabled = monsterAnimator.enabled;
            monsterAnimator.enabled = false;
        }

        spriteRenderer.sprite = hitSprite;

        yield return new WaitForSeconds(hitDuration);

        if (spriteRenderer != null)
            spriteRenderer.sprite = originalSprite;

        if (monsterAnimator != null && !isRemoved)
            monsterAnimator.enabled = wasAnimatorEnabled;

        hitCoroutine = null;
    }

    // 승리 연출 등 외부에서 파괴 연출(Die)을 트리거할 때 사용
    public virtual void TriggerVictoryDestroy()
    {
        Die();
    }

    // 아이템 드롭
    protected virtual void DropItem()
    {
        if (dropItemPrefabs == null ||
            dropItemPrefabs.Length == 0)
            return;

        // 드롭 확률 계산
        if (Random.value > dropChance)
            return;

        // 랜덤 아이템 선택
        int randomIndex =
            Random.Range(0, dropItemPrefabs.Length);

        GameObject selectedItem =
            dropItemPrefabs[randomIndex];

        if (selectedItem != null)
        {
            Instantiate(
                selectedItem,
                transform.position,
                Quaternion.identity
            );

            Debug.Log(name + " 아이템 드롭!");
        }
    }

    protected void SpawnDestroyEffect()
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

    protected virtual void Die()
    {
        if (isRemoved)
            return;

        isRemoved = true;

        if (hitCoroutine != null)
        {
            StopCoroutine(hitCoroutine);
            hitCoroutine = null;
        }

        if (monsterAnimator != null)
            monsterAnimator.enabled = false;

        if (spriteRenderer != null && originalSprite != null)
            spriteRenderer.sprite = originalSprite;

        Debug.Log(name + " 사망!");

        SpawnDestroyEffect();
        DropItem();

        Destroy(gameObject);
    }
}