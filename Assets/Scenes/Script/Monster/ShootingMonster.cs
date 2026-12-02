
using UnityEngine;

public class ShootingMonster : Monster
{
    [Header("공격 설정")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform[] firePoints;
    [SerializeField] private float fireInterval = 2f;

    private float nextFireTime;
    private Transform player;

    protected override void Start()
    {
        base.Start();

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        nextFireTime = Time.time + fireInterval;
    }

    protected override void Update()
    {
        base.Update();

        // 부모 클래스의 speed 사용
        transform.Translate(
            Vector3.down * speed * Time.deltaTime,
            Space.World
        );

        if (player == null)
            return;

        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireInterval;
        }
    }

    private void Shoot()
    {
        if (bulletPrefab == null || firePoints == null)
            return;

        foreach (Transform firePoint in firePoints)
        {
            if (firePoint == null)
                continue;

            GameObject bullet = Instantiate(
                bulletPrefab,
                firePoint.position,
                Quaternion.identity
            );

            EnemyBullet enemyBullet =
                bullet.GetComponent<EnemyBullet>();

            if (enemyBullet != null)
            {
                enemyBullet.SetDirection(Vector2.down);
            }
        }
    }
}
