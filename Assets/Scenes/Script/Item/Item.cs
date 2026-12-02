
using UnityEngine;

public abstract class Item : MonoBehaviour
{
    [Header("아이템 설정")]
    [SerializeField] protected float fallSpeed = 2f;

    [Header("화면 이탈 설정")]
    [SerializeField] protected Camera mainCamera;
    [SerializeField] protected float screenPadding = 0.5f;

    protected bool isCollected;

    protected virtual void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    protected virtual void Update()
    {
        // 아래로 이동
        transform.Translate(
            Vector3.down * fallSpeed * Time.deltaTime,
            Space.World
        );

        // 화면 이탈 확인
        CheckScreenExit();
    }

    // 화면 밖으로 나가면 삭제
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
        if (isCollected)
            return;

        if (other.CompareTag("Player"))
        {
            isCollected = true;

            ApplyEffect(other.gameObject);

            Destroy(gameObject);
        }
    }

    protected abstract void ApplyEffect(GameObject player);
}
