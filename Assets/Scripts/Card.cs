using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(Animation))]
public sealed class Card : MonoBehaviour
{
    private const string ToFrontClip = "ToFront";
    private const string ToBackClip = "ToBack";
    private const float FallbackFlipDuration = 0.5f;

    private SpriteRenderer _spriteRenderer;
    private Animation _animation;
    private BoxCollider2D _boxCollider;
    private Sprite _backSprite;
    private Sprite _frontSprite;

    [SerializeField] private bool _isBackSide = true;

    public int Index { get; private set; }
    public bool IsBackSide => _isBackSide;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animation = GetComponent<Animation>();
        _boxCollider = GetComponent<BoxCollider2D>();
    }

    public void Initialize(int index, Sprite frontSprite, Sprite backSprite)
    {
        Index = index;
        _frontSprite = frontSprite;
        _backSprite = backSprite;
        _isBackSide = true;
        ApplySprite();
    }

    public float Flip(bool showFront)
    {
        if ((!_isBackSide) == showFront)
            return 0f;

        _isBackSide = !showFront;
        string clipName = showFront ? ToFrontClip : ToBackClip;
        AnimationClip clip = _animation.GetClip(clipName);
        _animation.Play(clipName);
        return clip != null ? clip.length : FallbackFlipDuration;
    }

    public void CompleteFlip(bool showFront)
    {
        _isBackSide = !showFront;
        ApplySprite();
    }

    public bool Contains(Vector2 worldPosition)
    {
        return _boxCollider.OverlapPoint(worldPosition);
    }

    // Вызывается Animation Event из клипов ToFront и ToBack.
    private void ChangeSpriteCard()
    {
        ApplySprite();
    }

    private void ApplySprite()
    {
        _spriteRenderer.sprite = _isBackSide ? _backSprite : _frontSprite;
    }
}
