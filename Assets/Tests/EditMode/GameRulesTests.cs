using System;
using NUnit.Framework;

public sealed class GameRulesTests
{
    [Test]
    public void DefaultRulesMatchTheGameDefaults()
    {
        GameRules rules = GameRules.Default;

        Assert.That(rules.CardCount, Is.EqualTo(12));
        Assert.That(rules.GroupSize, Is.EqualTo(2));
        Assert.That(rules.TimeLimitSeconds, Is.EqualTo(45f));
        Assert.That(rules.MoveLimit, Is.EqualTo(10));
        Assert.That(rules.PlayableCardCount, Is.EqualTo(12));
    }

    [TestCase(12, 2, 12)]
    [TestCase(16, 2, 16)]
    [TestCase(20, 2, 20)]
    [TestCase(12, 3, 12)]
    [TestCase(16, 3, 15)]
    [TestCase(20, 3, 18)]
    public void PlayableCardCountKeepsOnlyCompleteGroups(int cardCount, int groupSize, int expected)
    {
        GameRules rules = new GameRules(cardCount, groupSize, 45f, 10);

        Assert.That(rules.PlayableCardCount, Is.EqualTo(expected));
        Assert.That(rules.PlayableCardCount % rules.GroupSize, Is.Zero);
    }

    [Test]
    public void InvalidRulesAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new GameRules(1, 2, 45f, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GameRules(12, 1, 45f, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GameRules(12, 2, 0f, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GameRules(12, 2, 45f, 0));
    }

    [Test]
    public void SessionKeepsSelectedRulesAndCanResetThem()
    {
        GameRules selected = new GameRules(18, 3, 60f, 12);

        GameSession.SetRules(selected);
        Assert.That(GameSession.Rules, Is.SameAs(selected));

        GameSession.ResetRules();
        Assert.That(GameSession.Rules.CardCount, Is.EqualTo(12));
        Assert.That(GameSession.Rules.GroupSize, Is.EqualTo(2));
    }
}
