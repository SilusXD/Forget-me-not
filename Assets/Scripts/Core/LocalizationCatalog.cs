using System;
using System.Collections.Generic;

public enum UiLanguage
{
    Russian,
    English
}

public static class UiText
{
    public const string AppTitle = "app.title";
    public const string AppTagline = "app.tagline";

    public const string MenuStart = "menu.start";
    public const string MenuTraining = "menu.training";
    public const string MenuExit = "menu.exit";
    public const string MenuLanguage = "menu.language";

    public const string SetupTitle = "setup.title";
    public const string SetupEasy = "setup.easy";
    public const string SetupMedium = "setup.medium";
    public const string SetupHard = "setup.hard";
    public const string SetupMode = "setup.mode";
    public const string SetupCustom = "setup.custom";
    public const string SetupBack = "setup.back";
    public const string SetupStart = "setup.start";

    public const string TrainingExit = "training.exit";
    public const string TrainingBack = "training.back";
    public const string TrainingNext = "training.next";
    public const string TrainingProgress = "training.progress";

    public const string GameGroup = "game.group";
    public const string GameMoves = "game.moves";
    public const string GameTime = "game.time";
    public const string GamePause = "game.pause";
    public const string GamePaused = "game.paused";
    public const string GameContinue = "game.continue";
    public const string GameRestart = "game.restart";
    public const string GameExitToMenu = "game.exitToMenu";
    public const string GameShuffle = "game.shuffle";
    public const string GameVictory = "game.victory";
    public const string GameDefeat = "game.defeat";

    public const string TrainingStepPrefix = "training.step.";
}

public static class LocalizationCatalog
{
    private static readonly IReadOnlyDictionary<string, string> Russian = Create(
        (UiText.AppTitle, "Незабудь-ка!"),
        (UiText.AppTagline, "Игра на память"),
        (UiText.MenuStart, "Начать игру"),
        (UiText.MenuTraining, "Обучение"),
        (UiText.MenuExit, "Выход"),
        (UiText.MenuLanguage, "English"),
        (UiText.SetupTitle, "Настройка партии"),
        (UiText.SetupEasy, "Легко"),
        (UiText.SetupMedium, "Средне"),
        (UiText.SetupHard, "Сложно"),
        (UiText.SetupMode, "Режим"),
        (UiText.SetupCustom, "Конструктор"),
        (UiText.SetupBack, "Назад"),
        (UiText.SetupStart, "Начать"),
        (UiText.TrainingExit, "Выход"),
        (UiText.TrainingBack, "Назад"),
        (UiText.TrainingNext, "Далее"),
        (UiText.TrainingProgress, "Обучение · {0} / {1}"),
        (UiText.GameGroup, "Группа"),
        (UiText.GameMoves, "Ходы"),
        (UiText.GameTime, "Время"),
        (UiText.GamePause, "Пауза"),
        (UiText.GamePaused, "Пауза"),
        (UiText.GameContinue, "Продолжить"),
        (UiText.GameRestart, "Перезапустить"),
        (UiText.GameExitToMenu, "Выйти в меню"),
        (UiText.GameShuffle, "Перемешивание карт!"),
        (UiText.GameVictory, "Победа"),
        (UiText.GameDefeat, "Поражение"),
        (UiText.TrainingStepPrefix + "01", "1. Чтобы начать игру, нажмите соответствующую кнопку в главном меню."),
        (UiText.TrainingStepPrefix + "02", "2. После нажатия на кнопку «Начать игру» появится меню выбора режима и сложности."),
        (UiText.TrainingStepPrefix + "03", "3. Всего в игре три уровня сложности: лёгкий, средний и сложный."),
        (UiText.TrainingStepPrefix + "04", "4. Сложности отличаются количеством карточек на поле, временем и количеством ходов."),
        (UiText.TrainingStepPrefix + "05", "5. Чтобы выбрать один из трёх пресетов, нажмите на любую кнопку в одном из первых трёх столбцов."),
        (UiText.TrainingStepPrefix + "06", "6. Свои параметры можно собрать из разных уровней сложности, включив переключатель «Конструктор»."),
        (UiText.TrainingStepPrefix + "07", "7. Далее выберите режим игры: открывать две карточки или три карточки за ход."),
        (UiText.TrainingStepPrefix + "08", "8. После выбора режима запускается игра. Её цель — найти все одинаковые карточки, уложившись в лимит ходов и времени."),
        (UiText.TrainingStepPrefix + "09", "9. В начале игры на три секунды показываются все карточки, а затем они переворачиваются рубашкой вверх."),
        (UiText.TrainingStepPrefix + "10", "10. Примерно через 30 секунд игры карточки перемешиваются. В это время таймер останавливается и карточки нельзя открывать."),
        (UiText.TrainingStepPrefix + "11", "11. Во время игры можно открыть меню паузы и перезапустить партию, продолжить её или выйти в главное меню."),
        (UiText.TrainingStepPrefix + "12", "12. После окончания партии появится результат: победа или поражение. Из этого окна можно начать заново или выйти в главное меню.")
    );

    private static readonly IReadOnlyDictionary<string, string> English = Create(
        (UiText.AppTitle, "Forget-me-not"),
        (UiText.AppTagline, "A memory game"),
        (UiText.MenuStart, "Start game"),
        (UiText.MenuTraining, "Tutorial"),
        (UiText.MenuExit, "Exit"),
        (UiText.MenuLanguage, "Русский"),
        (UiText.SetupTitle, "Game setup"),
        (UiText.SetupEasy, "Easy"),
        (UiText.SetupMedium, "Medium"),
        (UiText.SetupHard, "Hard"),
        (UiText.SetupMode, "Mode"),
        (UiText.SetupCustom, "Custom"),
        (UiText.SetupBack, "Back"),
        (UiText.SetupStart, "Start"),
        (UiText.TrainingExit, "Exit"),
        (UiText.TrainingBack, "Back"),
        (UiText.TrainingNext, "Next"),
        (UiText.TrainingProgress, "Tutorial · {0} / {1}"),
        (UiText.GameGroup, "Group"),
        (UiText.GameMoves, "Moves"),
        (UiText.GameTime, "Time"),
        (UiText.GamePause, "Pause"),
        (UiText.GamePaused, "Paused"),
        (UiText.GameContinue, "Continue"),
        (UiText.GameRestart, "Restart"),
        (UiText.GameExitToMenu, "Exit to menu"),
        (UiText.GameShuffle, "Shuffle cards!"),
        (UiText.GameVictory, "Victory"),
        (UiText.GameDefeat, "Defeat"),
        (UiText.TrainingStepPrefix + "01", "1. To start the game, press the corresponding button in the main menu."),
        (UiText.TrainingStepPrefix + "02", "2. Pressing «Start game» opens the menu where you choose a preset and card mode."),
        (UiText.TrainingStepPrefix + "03", "3. The game has three difficulty levels: Easy, Medium and Hard."),
        (UiText.TrainingStepPrefix + "04", "4. The levels differ in the number of cards on the board, the time limit and the number of moves."),
        (UiText.TrainingStepPrefix + "05", "5. To choose one of the three presets, press any button in one of the first three columns."),
        (UiText.TrainingStepPrefix + "06", "6. You can also mix settings from different levels by switching on «Custom»."),
        (UiText.TrainingStepPrefix + "07", "7. Next, choose the game mode: open two cards or three cards per turn."),
        (UiText.TrainingStepPrefix + "08", "8. Once the mode is selected, the game starts. Find all matching cards within the move and time limits."),
        (UiText.TrainingStepPrefix + "09", "9. At the start, all cards are shown for three seconds, then they flip face down."),
        (UiText.TrainingStepPrefix + "10", "10. After about 30 seconds of play, the cards are shuffled. The timer stops and cards cannot be opened while they move."),
        (UiText.TrainingStepPrefix + "11", "11. During a round you can open the pause menu to continue, restart or return to the main menu."),
        (UiText.TrainingStepPrefix + "12", "12. When the round ends, you see the result: victory or defeat. From there you can restart or return to the main menu.")
    );

    public static string Get(UiLanguage language, string key)
    {
        IReadOnlyDictionary<string, string> source = language == UiLanguage.English ? English : Russian;
        if (!source.TryGetValue(key, out string value))
            throw new KeyNotFoundException($"No UI translation for '{key}'.");

        return value;
    }

    public static IReadOnlyCollection<string> Keys(UiLanguage language)
    {
        return new List<string>((language == UiLanguage.English ? English : Russian).Keys);
    }

    private static IReadOnlyDictionary<string, string> Create(params (string Key, string Value)[] entries)
    {
        var result = new Dictionary<string, string>(entries.Length, StringComparer.Ordinal);
        foreach ((string key, string value) in entries)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"Translation for '{key}' is empty.", nameof(entries));
            if (!result.TryAdd(key, value))
                throw new ArgumentException($"Duplicate translation key '{key}'.", nameof(entries));
        }

        return result;
    }
}
