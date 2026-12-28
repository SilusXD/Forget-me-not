using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent (typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class Card : MonoBehaviour
{
    private GameVariables _variables;
    private SpriteRenderer _spriteRenderer;
    private Animation _animation;
    private BoxCollider2D _boxCollider2D;
    private Sprite _backSprite;
    private Sprite _frontSprite;
    private CardCollector _cardCollector;
    public int Index { get; private set; }
    public bool isBackSide = true;

    private void Awake()
    {
        _variables = FindAnyObjectByType<GameVariables>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animation = GetComponent<Animation>();
        _boxCollider2D = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        if (!_boxCollider2D.enabled)
        {
            return;
        }

        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame)
        {
            return;
        }

        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(pointer.position.ReadValue());
        if (!_boxCollider2D.OverlapPoint(worldPosition))
        {
            return;
        }

        if (_variables.openedCards.Count < GameProperties.countOfClosedCards)
        {
            _variables.cardsIsCompared = false;
            DisableCollider();
            CardAnimation();
            _variables.openedCards.Add(this);

            //Если нужное кол-во карточек открыто
            if (_cardCollector.IsCardsOpened())
            {
                _cardCollector.Invoke(nameof(_cardCollector.CompareCards), 1.0f);
            }
        }
    }

    public void Settings(int index, Sprite front, Sprite back)
    {
        Index = index;
        _frontSprite = front;
        _spriteRenderer.sprite = _backSprite = back;
    }

    public void CardAnimation()
    {
        isBackSide = !isBackSide;
        if (isBackSide)
        {
            _animation.Play("ToBack");
        }
        else
        {
            _animation.Play("ToFront");
        }
    }

    //Используется во время анимации
    private void ChangeSpriteCard()
    {
        if (isBackSide == true)
        {
            _spriteRenderer.sprite = _backSprite;
        }
        else
        {
            _spriteRenderer.sprite = _frontSprite;
        }
    }


    //Используется во время анимации (не только)
    //Отключить физику карточки
    public void EnableCollider()
    {
        _boxCollider2D.enabled = true;
    }

    public void DisableCollider()
    {
        _boxCollider2D.enabled = false;
    }


    public void SetCardCollector(CardCollector cardCollector)
    {
        _cardCollector = cardCollector;
    }
}
