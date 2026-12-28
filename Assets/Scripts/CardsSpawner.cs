using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CardsSpawner : MonoBehaviour
{
    private CardCollector _cardCollector;
    private GameVariables _variables;
    private MessageController _messageController;

    [SerializeField] private Card cardPrefab = null;
    [SerializeField] private Sprite backSprite;
    [SerializeField] private List<Sprite> allSprites;

    private void Awake()
    {
        _variables = FindFirstObjectByType<GameVariables>();
        _cardCollector = GetComponent<CardCollector>();
        _messageController = FindFirstObjectByType<MessageController>();
    }

    public void Start()
    {
        Spawn();
        ShowCards();
        Invoke(nameof(HideCards), GameProperties.showCardsTime);
    }
    public void Update()
    {
        if (_variables.time <= GameProperties.originalTime - GameProperties.shuffleTime)
        {
            foreach (Card Card in _variables.cards)
            {
                Card.DisableCollider();
            }
            Invoke(nameof(ShuffleCards), 1.5f);

            enabled = false;
        }
    }

    private void ShowCards()
    {
        foreach (Card card in _variables.cards)
        {
            card.DisableCollider();
            card.CardAnimation();
        }
    }

    private void HideCards()
    {
        foreach (Card card in _variables.cards)
        {
            card.CardAnimation();
            card.EnableCollider();
            _variables.startTimer = true;
        }
    }

    public void Spawn()
    {
        var indexes = GetListRandomIndexes();

        int count = 0;
        int countCards = ((GameProperties.countRows * GameProperties.countColumns) / GameProperties.countOfClosedCards) * GameProperties.countOfClosedCards;

        for (int i = 0; i < GameProperties.countRows; i++)
        {
            for (int j = 0; j < GameProperties.countColumns; j++)
            {
                if(count == countCards)
                {
                    return;
                }
                var card = Instantiate(cardPrefab);
                card.name = card.name + (i * GameProperties.countColumns + j).ToString();
                card.SetCardCollector(_cardCollector);
                card.transform.position = new Vector3(GameProperties.positionX + GameProperties.offsetX * j, GameProperties.positionY + GameProperties.offsetY * i, 1f);
                card.Settings(indexes[i * GameProperties.countColumns + j], allSprites[indexes[i * GameProperties.countColumns + j]], backSprite);
                _variables.cards.Add(card);
                count++;
            }
        }
    }

    public List<int> GetListRandomIndexes()
    {
        List<int> indexes = new List<int>();
        int countCards = (GameProperties.countRows * GameProperties.countColumns) / GameProperties.countOfClosedCards;

        for (int i = 0; i < countCards; i++)
        {
            for(int j = 0;j < GameProperties.countOfClosedCards; j++)
            {
                indexes.Add(i);
            }
        }

        for (int i = 0; i < indexes.Count; i++)
        {
            var randomIndex = Random.Range(i, indexes.Count);
            var temp = indexes[i];
            indexes[i] = indexes[randomIndex];
            indexes[randomIndex] = temp;
        }

        return indexes;
    }
    
    
    public void ShuffleCards()
    {
        _messageController.ShowMessageShuffle();
        _cardCollector.CloseCards(_variables.cards.Where(x => x.isBackSide == false).ToList());

        _variables.startTimer = false;
        Invoke(nameof(Shuffle), 1.5f);
    }

    private void Shuffle()
    {
        for (int i = 0; i < _variables.cards.Count; i++)
        {
            var randomIndex = Random.Range(i, _variables.cards.Count);

            var tempPosition = _variables.cards[i].transform.position;
            _variables.cards[i].transform.position = _variables.cards[randomIndex].transform.position;
            _variables.cards[randomIndex].transform.position = tempPosition;
        }

        _variables.cards.ForEach(x => x.EnableCollider());
        _variables.openedCards.Clear();
        _variables.startTimer = true;
    }

}
