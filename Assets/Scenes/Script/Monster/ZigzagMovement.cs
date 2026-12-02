
using UnityEngine;

public class ZigzagMovement : Monster
{
    [Header("지그재그 설정")]
    [SerializeField] private float zigzagSpeed = 3f;

    private int direction = 1;

    private float minX;
    private float maxX;

    protected override void Start()
    {
        base.Start();

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera != null)
        {
            float height = mainCamera.orthographicSize;
            float width = height * mainCamera.aspect;

            minX = mainCamera.transform.position.x - width;
            maxX = mainCamera.transform.position.x + width;
        }
    }

    protected override void Update()
    {
        base.Update();

        if (mainCamera == null)
            return;

        // 아래 방향 이동
        float nextY = transform.position.y -
            speed * Time.deltaTime;

        // 좌우 이동
        float nextX = transform.position.x +
            direction * zigzagSpeed * Time.deltaTime;

        // 왼쪽 벽에 닿으면 오른쪽으로 방향 전환
        if (nextX <= minX)
        {
            nextX = minX;
            direction = 1;
        }

        // 오른쪽 벽에 닿으면 왼쪽으로 방향 전환
        else if (nextX >= maxX)
        {
            nextX = maxX;
            direction = -1;
        }

        transform.position = new Vector3(
            nextX,
            nextY,
            transform.position.z
        );
    }
}
