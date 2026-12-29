using System;
using UnityEngine;

public sealed class GameRules
{
    public int CardCount { get; }
    public int GroupSize { get; }
    public float TimeLimitSeconds { get; }
    public int MoveLimit { get; }

    public int PlayableCardCount => CardCount / GroupSize * GroupSize;

    public GameRules(int cardCount, int groupSize, float timeLimitSeconds, int moveLimit)
    {
        if (cardCount < 2)
            throw new ArgumentOutOfRangeException(nameof(cardCount));
        if (groupSize < 2 || groupSize > cardCount)
            throw new ArgumentOutOfRangeException(nameof(groupSize));
        if (timeLimitSeconds <= 0f || float.IsNaN(timeLimitSeconds) || float.IsInfinity(timeLimitSeconds))
            throw new ArgumentOutOfRangeException(nameof(timeLimitSeconds));
        if (moveLimit <= 0)
            throw new ArgumentOutOfRangeException(nameof(moveLimit));

        CardCount = cardCount;
        GroupSize = groupSize;
        TimeLimitSeconds = timeLimitSeconds;
        MoveLimit = moveLimit;
    }

    public static GameRules Default => new GameRules(12, 2, 45f, 10);
}

public static class GameSession
{
    public static GameRules Rules { get; private set; } = GameRules.Default;

    public static void SetRules(GameRules rules)
    {
        Rules = rules ?? throw new ArgumentNullException(nameof(rules));
    }

    public static void ResetRules()
    {
        Rules = GameRules.Default;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        ResetRules();
    }
}
