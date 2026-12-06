using UnityEngine;

public class Shadow: MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;

    public void SetSpriteAlpha(float alpha)
    {
        Color color = sprite.color;
        color.a = alpha;
        sprite.color = color;
    }
}
