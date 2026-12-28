using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CardCollector : MonoBehaviour
{
    private GameVariables _variables;

    private void Awake()
    {
        _variables = FindFirstObjectByType<GameVariables>();
    }

    public bool IsCardsOpened()
    {
        return _variables.openedCards.Count == GameProperties.countOfClosedCards;
    }

    public void CompareCards()
    {
        List<Card> cards = new List<Card>(FindObjectsByType<Card>(FindObjectsSortMode.None));
        cards.ForEach(x => x.DisableCollider());

        bool isMatch = true;
        for (int i = 1; i < _variables.openedCards.Count; i++)
        {
            if (_variables.openedCards[0].Index != _variables.openedCards[i].Index)
            {
                isMatch = false;
                break;
            }
        }

        if (isMatch)
        {
            DeleteCards();
            if(cards.Count - GameProperties.countOfClosedCards == 0)
            {
                _variables.cardsIsDeleted = true;
            }
        }
        else
        {
            CloseCards();
        }

        _variables.countOfSteps--;
        _variables.cardsIsCompared = true;
        cards.ForEach(x => x.EnableCollider());
    }

    public void CloseCards(List<Card> cardsToClose)
    {
        foreach (Card card in cardsToClose)
        {
            card.CardAnimation();
        }
    }

    public void CloseCards()
    {
        foreach (Card card in _variables.openedCards)
        {
            card.CardAnimation();
        }
        _variables.openedCards.Clear();
    }

    public void DeleteCards()
    {
        foreach (Card card in _variables.openedCards)
        {
            Destroy(card.gameObject);
            _variables.cards.Remove(card);
        }
        _variables.openedCards.Clear();
    }

    public void HideCards()
    {
        _variables.startTimer = false;
        foreach (Card card in _variables.cards)
        {
            card.DisableCollider();
            card.transform.position = new Vector3(card.transform.position.x, card.transform.position.y, card.transform.position.z + 1);
        }
    }

    public void ShowCards()
    {
        foreach (Card card in _variables.cards)
        {
            card.EnableCollider();
            card.transform.position = new Vector3(card.transform.position.x, card.transform.position.y, card.transform.position.z - 1);
        }
        _variables.startTimer = true;
    }
}
