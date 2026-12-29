using System;
using NUnit.Framework;

public sealed class SetupSelectionTests
{
    [Test]
    public void DefaultsToEasyPairs()
    {
        var selection = new SetupSelection();

        Assert.That(selection.IsCustom, Is.False);
        Assert.That(selection.GroupSize, Is.EqualTo(2));
        Assert.That(selection.SelectedRow(SetupCategory.Cards), Is.Zero);
        Assert.That(selection.SelectedRow(SetupCategory.Time), Is.Zero);
        Assert.That(selection.SelectedRow(SetupCategory.Moves), Is.Zero);

        GameRules rules = selection.CreateRules();
        Assert.That(rules.CardCount, Is.EqualTo(12));
        Assert.That(rules.GroupSize, Is.EqualTo(2));
        Assert.That(rules.TimeLimitSeconds, Is.EqualTo(45f));
        Assert.That(rules.MoveLimit, Is.EqualTo(10));
    }

    [Test]
    public void SelectingAnyStandardOptionAppliesTheWholePreset()
    {
        var selection = new SetupSelection();

        selection.Select(SetupCategory.Moves, 1);

        Assert.That(selection.SelectedRow(SetupCategory.Cards), Is.EqualTo(1));
        Assert.That(selection.SelectedRow(SetupCategory.Time), Is.EqualTo(1));
        Assert.That(selection.SelectedRow(SetupCategory.Moves), Is.EqualTo(1));
        Assert.That(selection.CreateRules().CardCount, Is.EqualTo(16));
        Assert.That(selection.CreateRules().TimeLimitSeconds, Is.EqualTo(60f));
        Assert.That(selection.CreateRules().MoveLimit, Is.EqualTo(15));
    }

    [Test]
    public void CustomModeCombinesRowsAndDisablingItRestoresEasy()
    {
        var selection = new SetupSelection();
        selection.SetCustom(true);

        selection.Select(SetupCategory.Cards, 2);
        selection.Select(SetupCategory.Time, 0);
        selection.Select(SetupCategory.Moves, 1);
        selection.SetGroupSize(3);

        GameRules custom = selection.CreateRules();
        Assert.That(custom.CardCount, Is.EqualTo(20));
        Assert.That(custom.PlayableCardCount, Is.EqualTo(18));
        Assert.That(custom.GroupSize, Is.EqualTo(3));
        Assert.That(custom.TimeLimitSeconds, Is.EqualTo(45f));
        Assert.That(custom.MoveLimit, Is.EqualTo(15));

        selection.SetCustom(false);

        Assert.That(selection.IsCustom, Is.False);
        Assert.That(selection.SelectedRow(SetupCategory.Cards), Is.Zero);
        Assert.That(selection.SelectedRow(SetupCategory.Moves), Is.Zero);
        Assert.That(selection.CreateRules().PlayableCardCount, Is.EqualTo(12));
    }

    [TestCase(0, 2, 12)]
    [TestCase(1, 2, 16)]
    [TestCase(2, 2, 20)]
    [TestCase(0, 3, 12)]
    [TestCase(1, 3, 15)]
    [TestCase(2, 3, 18)]
    public void CardLabelsShowThePlayableCardCount(int cardRow, int groupSize, int expected)
    {
        var selection = new SetupSelection();
        selection.SetGroupSize(groupSize);

        Assert.That(selection.PlayableCardCount(cardRow), Is.EqualTo(expected));
    }

    [Test]
    public void InvalidSelectionsAreRejected()
    {
        var selection = new SetupSelection();

        Assert.Throws<ArgumentOutOfRangeException>(() => selection.SetGroupSize(4));
        Assert.Throws<ArgumentOutOfRangeException>(() => selection.Select((SetupCategory)3, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => selection.Select(SetupCategory.Cards, 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => selection.PlayableCardCount(-1));
    }
}
