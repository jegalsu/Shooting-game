using UnityEngine;

public class MoneyItem : Item
{
    [Header("µ· ¼³Á¤")]
    [SerializeField] private int moneyAmount = 100;

    protected override void ApplyEffect(GameObject player)
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(moneyAmount);
        }

        Debug.Log("µ· È¹µæ! +" + moneyAmount);
    }
}