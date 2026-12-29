using System.Collections.Generic;
using UnityEngine;

public sealed class CardsSpawner : MonoBehaviour
{
    private readonly System.Random _random = new System.Random();

    [SerializeField] private Card cardPrefab;
    [SerializeField] private Sprite backSprite;
    [SerializeField] private List<Sprite> allSprites;

    [Header("Сетка")]
    [SerializeField] private int columns = 4;
    [SerializeField] private float leftX = -1.5f;
    [SerializeField] private float topY = 2.5f;
    [SerializeField] private float stepX = 1f;
    [SerializeField] private float stepY = -1.5f;

    public void CreateBoard(GameRules rules, List<Card> cards, Transform parent)
    {
        int cardCount = rules.PlayableCardCount;
        int groupCount = cardCount / rules.GroupSize;
        if (groupCount > allSprites.Count)
            throw new System.InvalidOperationException("Not enough card sprites for the selected rules.");

        int[] deck = BoardLogic.BuildDeck(cardCount, rules.GroupSize, _random);

        for (int i = 0; i < cardCount; i++)
        {
            Card card = Instantiate(cardPrefab, parent);
            card.name = $"Card {i}";
            card.transform.position = BoardLogic.GetCardPosition(
                i, cardCount, columns, leftX, topY, stepX, stepY);
            card.Initialize(deck[i], allSprites[deck[i]], backSprite);
            cards.Add(card);
        }
    }

    public void ShufflePositions(IList<Card> cards)
    {
        for (int i = cards.Count - 1; i > 0; i--)
        {
            int swapIndex = _random.Next(i + 1);
            Vector3 position = cards[i].transform.position;
            cards[i].transform.position = cards[swapIndex].transform.position;
            cards[swapIndex].transform.position = position;
        }
    }
}
