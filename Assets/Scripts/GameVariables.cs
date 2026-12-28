using System.Collections.Generic;
using UnityEngine;

public class GameVariables : MonoBehaviour
{
    public List<Card> cards;
    public List<Card> openedCards;

    public float time;
    public int countOfSteps;

    public bool cardsIsDeleted;
    public bool cardsIsCompared;

    public bool startTimer;

    private void Awake()
    {
        cards = new List<Card>();
        openedCards = new List<Card>();
        
        time = GameProperties.originalTime;
        countOfSteps = GameProperties.originalCountOfSteps;

        cardsIsDeleted = false;
        cardsIsCompared = false;
        startTimer = false;
    }
}
