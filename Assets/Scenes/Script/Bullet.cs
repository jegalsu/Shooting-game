using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [Header("총알 설정")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private int damage = 1;

    private Rigidbody2D rb;
    private Vector2 direction = Vector2.up;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection.normalized;
    }

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    private void FixedUpdate()
    {
        rb.MovePosition(
            rb.position + direction * speed * Time.fixedDeltaTime
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Monster") && !other.CompareTag("Boss"))
            return;

        Debug.Log("대상 명중! 태그: " + other.tag);

        Monster monster = other.GetComponentInParent<Monster>();

        if (monster == null)
        {
            Debug.LogError("Monster(또는 BossMonster) 스크립트를 찾을 수 없습니다!");
            return;
        }

        Debug.Log("데미지 전달: " + damage);

        monster.TakeDamage(damage);

        Destroy(gameObject);
    }
}