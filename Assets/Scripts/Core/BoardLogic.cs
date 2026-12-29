using System;
using UnityEngine;

public static class BoardLogic
{
    public static int[] BuildDeck(int cardCount, int groupSize, System.Random random = null)
    {
        if (cardCount < groupSize || groupSize < 2)
            throw new ArgumentOutOfRangeException(nameof(cardCount));

        random ??= new System.Random();
        int playableCount = cardCount / groupSize * groupSize;
        int[] deck = new int[playableCount];

        for (int i = 0; i < playableCount; i++)
        {
            deck[i] = i / groupSize;
        }

        for (int i = deck.Length - 1; i > 0; i--)
        {
            int swapIndex = random.Next(i + 1);
            (deck[i], deck[swapIndex]) = (deck[swapIndex], deck[i]);
        }

        return deck;
    }

    public static Vector3 GetCardPosition(
        int index,
        int cardCount,
        int columns,
        float leftX,
        float topY,
        float stepX,
        float stepY)
    {
        if (columns < 1)
            throw new ArgumentOutOfRangeException(nameof(columns));
        if (index < 0 || index >= cardCount)
            throw new ArgumentOutOfRangeException(nameof(index));

        int row = index / columns;
        int column = index % columns;
        int remaining = cardCount - row * columns;
        int cardsInRow = Math.Min(columns, remaining);
        float halfCellShift = (columns - cardsInRow) * stepX * 0.5f;

        return new Vector3(
            leftX + halfCellShift + column * stepX,
            topY + row * stepY,
            1f);
    }
}

public enum RoundOutcome
{
    Continue,
    Won,
    Lost
}

public enum RoundPhase
{
    Starting,
    Reveal,
    Playing,
    Resolving,
    Shuffling,
    Paused,
    Won,
    Lost
}

public static class RoundRules
{
    public static bool AcceptsFieldInput(RoundPhase phase)
    {
        return phase == RoundPhase.Playing;
    }

    public static RoundOutcome AfterResolution(bool fieldCleared, int movesRemaining)
    {
        if (fieldCleared && movesRemaining >= 0)
            return RoundOutcome.Won;
        if (movesRemaining <= 0)
            return RoundOutcome.Lost;
        return RoundOutcome.Continue;
    }

    public static bool TimeExpired(float timeRemaining)
    {
        return timeRemaining <= 0f;
    }
}
