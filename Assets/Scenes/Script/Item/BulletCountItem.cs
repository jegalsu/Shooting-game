using UnityEngine;

public class BulletCountItem : Item
{
    [Header("총알 증가 설정")]
    [SerializeField] private int addCount = 1;

    protected override void ApplyEffect(GameObject player)
    {
        PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
        if (playerMovement != null)
        {
            playerMovement.AddBulletCount(addCount);
        }

        Debug.Log("총알 개수 증가! +" + addCount);
    }
}