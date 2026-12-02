using UnityEngine;

public class DestroyEffectEffect : MonoBehaviour
{
    [SerializeField] private float duration = 0.5f; // 애니메이션 클립 길이에 맞게 설정

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        Invoke(nameof(HideAndDestroy), duration);
    }

    private void HideAndDestroy()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }

        Destroy(gameObject);
    }
}