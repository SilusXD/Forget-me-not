using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public sealed class BoardLogicTests
{
    [TestCase(12, 2)]
    [TestCase(16, 3)]
    [TestCase(20, 3)]
    public void DeckContainsOnlyCompleteGroups(int cardCount, int groupSize)
    {
        int[] deck = BoardLogic.BuildDeck(cardCount, groupSize);
        int expectedGroups = cardCount / groupSize;
        var counts = new Dictionary<int, int>();

        Assert.That(deck.Length, Is.EqualTo(expectedGroups * groupSize));
        foreach (int index in deck)
        {
            Assert.That(index, Is.InRange(0, expectedGroups - 1));
            counts.TryGetValue(index, out int count);
            counts[index] = count + 1;
        }

        Assert.That(counts.Count, Is.EqualTo(expectedGroups));
        foreach (int count in counts.Values)
            Assert.That(count, Is.EqualTo(groupSize));
    }

    [Test]
    public void FullGridUsesOriginalCoordinates()
    {
        Vector3 topLeft = BoardLogic.GetCardPosition(0, 12, 4, -1.5f, 2.5f, 1f, -1.5f);
        Vector3 bottomRight = BoardLogic.GetCardPosition(11, 12, 4, -1.5f, 2.5f, 1f, -1.5f);

        Assert.That(topLeft, Is.EqualTo(new Vector3(-1.5f, 2.5f, 1f)));
        Assert.That(bottomRight, Is.EqualTo(new Vector3(1.5f, -0.5f, 1f)));
    }

    [Test]
    public void PartialRowIsCentered()
    {
        Vector3 firstInLastRow = BoardLogic.GetCardPosition(12, 15, 4, -1.5f, 2.5f, 1f, -1.5f);
        Vector3 lastCard = BoardLogic.GetCardPosition(14, 15, 4, -1.5f, 2.5f, 1f, -1.5f);

        Assert.That(firstInLastRow, Is.EqualTo(new Vector3(-1f, -2f, 1f)));
        Assert.That(lastCard, Is.EqualTo(new Vector3(1f, -2f, 1f)));
    }

    [TestCase(true, 0, RoundOutcome.Won)]
    [TestCase(true, 3, RoundOutcome.Won)]
    [TestCase(false, 0, RoundOutcome.Lost)]
    [TestCase(false, 3, RoundOutcome.Continue)]
    public void OutcomeGivesVictoryOnTheLastMovePriority(bool fieldCleared, int movesRemaining, RoundOutcome expected)
    {
        Assert.That(RoundRules.AfterResolution(fieldCleared, movesRemaining), Is.EqualTo(expected));
    }

    [TestCase(0f, true)]
    [TestCase(-0.1f, true)]
    [TestCase(0.01f, false)]
    public void TimeExpiresOnlyAtZeroOrBelow(float timeRemaining, bool expected)
    {
        Assert.That(RoundRules.TimeExpired(timeRemaining), Is.EqualTo(expected));
    }

    [TestCase(RoundPhase.Playing, true)]
    [TestCase(RoundPhase.Reveal, false)]
    [TestCase(RoundPhase.Resolving, false)]
    [TestCase(RoundPhase.Shuffling, false)]
    [TestCase(RoundPhase.Paused, false)]
    [TestCase(RoundPhase.Won, false)]
    [TestCase(RoundPhase.Lost, false)]
    public void FieldInputIsAcceptedOnlyDuringActivePlay(RoundPhase phase, bool expected)
    {
        Assert.That(RoundRules.AcceptsFieldInput(phase), Is.EqualTo(expected));
    }
}
