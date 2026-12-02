using UnityEngine;

public class BulletSpeedItem : Item
{
    [Header("총알 속도 증가 설정")]
    [SerializeField] private float addSpeed = 2f;

    protected override void ApplyEffect(GameObject player)
    {
        PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
        if (playerMovement != null)
        {
            playerMovement.AddBulletSpeed(addSpeed);
        }

        Debug.Log("총알 속도 증가! +" + addSpeed);
    }
}