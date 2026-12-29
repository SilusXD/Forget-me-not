using System;

public enum SetupCategory
{
    Cards = 0,
    Time = 1,
    Moves = 2
}

public readonly struct SetupPreset
{
    public int CardCount { get; }
    public int TimeSeconds { get; }
    public int MoveCount { get; }

    public SetupPreset(int cardCount, int timeSeconds, int moveCount)
    {
        if (cardCount <= 0 || timeSeconds <= 0 || moveCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(cardCount));

        CardCount = cardCount;
        TimeSeconds = timeSeconds;
        MoveCount = moveCount;
    }
}

public sealed class SetupSelection
{
    private const int PresetCount = 3;
    private readonly int[] _rows = new int[3];

    public static SetupPreset Easy => new SetupPreset(12, 45, 10);
    public static SetupPreset Medium => new SetupPreset(16, 60, 15);
    public static SetupPreset Hard => new SetupPreset(20, 90, 20);

    public int GroupSize { get; private set; } = 2;
    public bool IsCustom { get; private set; }

    public static SetupPreset Preset(int row)
    {
        return row switch
        {
            0 => Easy,
            1 => Medium,
            2 => Hard,
            _ => throw new ArgumentOutOfRangeException(nameof(row))
        };
    }

    public static int OptionValue(SetupCategory category, int row)
    {
        SetupPreset preset = Preset(row);
        return category switch
        {
            SetupCategory.Cards => preset.CardCount,
            SetupCategory.Time => preset.TimeSeconds,
            SetupCategory.Moves => preset.MoveCount,
            _ => throw new ArgumentOutOfRangeException(nameof(category))
        };
    }

    public int SelectedRow(SetupCategory category)
    {
        ValidateCategory(category);
        return _rows[(int)category];
    }

    public int PlayableCardCount(int cardRow)
    {
        ValidateRow(cardRow);
        return OptionValue(SetupCategory.Cards, cardRow) / GroupSize * GroupSize;
    }

    public void SetGroupSize(int groupSize)
    {
        if (groupSize != 2 && groupSize != 3)
            throw new ArgumentOutOfRangeException(nameof(groupSize));

        GroupSize = groupSize;
    }

    public void Select(SetupCategory category, int row)
    {
        ValidateCategory(category);
        ValidateRow(row);

        if (IsCustom)
        {
            _rows[(int)category] = row;
            return;
        }

        for (int i = 0; i < PresetCount; i++)
            _rows[i] = row;
    }

    public void SetCustom(bool enabled)
    {
        IsCustom = enabled;
        if (enabled)
            return;

        for (int i = 0; i < PresetCount; i++)
            _rows[i] = 0;
    }

    public GameRules CreateRules()
    {
        return new GameRules(
            OptionValue(SetupCategory.Cards, _rows[(int)SetupCategory.Cards]),
            GroupSize,
            OptionValue(SetupCategory.Time, _rows[(int)SetupCategory.Time]),
            OptionValue(SetupCategory.Moves, _rows[(int)SetupCategory.Moves]));
    }

    private static void ValidateCategory(SetupCategory category)
    {
        if ((int)category < 0 || (int)category >= PresetCount)
            throw new ArgumentOutOfRangeException(nameof(category));
    }

    private static void ValidateRow(int row)
    {
        if (row < 0 || row >= PresetCount)
            throw new ArgumentOutOfRangeException(nameof(row));
    }
}
