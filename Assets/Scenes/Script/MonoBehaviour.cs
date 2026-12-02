
using UnityEngine;

public class BackgroundLoop : MonoBehaviour
{
    [Header("스크롤 설정")]
    [SerializeField] private float scrollSpeed = 2f;

    [Header("반복 설정")]
    [SerializeField] private float imageHeight = 10f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // 아래 방향으로 이동
        transform.Translate(
            Vector3.down * scrollSpeed * Time.deltaTime,
            Space.World
        );

        // 시작 위치보다 이미지 높이만큼 내려가면 위로 이동
        if (transform.position.y <= startPosition.y - imageHeight)
        {
            transform.position += Vector3.up * imageHeight;
        }
    }
}
