using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;
using InputMouseButton = UnityEngine.InputSystem.LowLevel.MouseButton;

public sealed class GamePlayModeTests
{
    private static Mouse _testMouse;
    private bool _originalRunInBackground;
    private InputSettings.BackgroundBehavior _originalBackgroundBehavior;
    private InputSettings.EditorInputBehaviorInPlayMode _originalEditorInputBehavior;

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        Time.timeScale = 1f;
        _originalRunInBackground = Application.runInBackground;
        _originalBackgroundBehavior = InputSystem.settings.backgroundBehavior;
        _originalEditorInputBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
        Application.runInBackground = true;
        InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        InputSystem.settings.editorInputBehaviorInPlayMode =
            InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        Localization.SetLanguage(UiLanguage.English);
        GameSession.ResetRules();
        yield return null;
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        Time.timeScale = 1f;
        if (_testMouse != null && _testMouse.added)
        {
            InputSystem.QueueStateEvent(_testMouse, new MouseState { position = Vector2.zero });
            yield return null;
        }
        InputSystem.settings.backgroundBehavior = _originalBackgroundBehavior;
        InputSystem.settings.editorInputBehaviorInPlayMode = _originalEditorInputBehavior;
        Application.runInBackground = _originalRunInBackground;
    }

    [UnityTest]
    public IEnumerator MainMenuButtonsAndLanguageToggleRespond()
    {
        yield return LoadScene("MainMenu", () =>
        {
            MainMenuController controller = Object.FindAnyObjectByType<MainMenuController>();
            return controller != null && controller.RootElement != null;
        });

        MainMenuController menu = Object.FindAnyObjectByType<MainMenuController>();
        VisualElement root = menu.RootElement;

        Button language = RequireButton(root, "language-button");
        UiLanguage before = Localization.CurrentLanguage;
        Press(language);
        yield return null;
        Assert.That(Localization.CurrentLanguage, Is.Not.EqualTo(before), "Language button did not toggle the language.");
        Press(language);
        yield return null;
        Assert.That(Localization.CurrentLanguage, Is.EqualTo(before));

        SceneNavigator navigator = menu.GetComponent<SceneNavigator>();
        Button exit = RequireButton(root, "exit-button");
        Assert.That(exit.enabledSelf, Is.True);
        Assert.DoesNotThrow(() => Press(exit));
        yield return null;
        Assert.That(navigator.QuitRequestCount, Is.EqualTo(1), "Exit button did not invoke SceneNavigator.Quit.");
        Assert.That(Application.isPlaying, Is.True);
    }

    [UnityTest]
    public IEnumerator SetupTrainingAndNavigationButtonsRespond()
    {
        yield return LoadScene("MainMenu", () =>
            Object.FindAnyObjectByType<MainMenuController>()?.RootElement != null);
        Press(RequireButton(Object.FindAnyObjectByType<MainMenuController>().RootElement, "start-button"));
        yield return WaitFor(() => SceneManager.GetActiveScene().name == "ParamsSelection" &&
                                    Object.FindAnyObjectByType<SetupController>()?.RootElement != null,
            3f, "Start game did not open ParamsSelection.");

        SetupController setup = Object.FindAnyObjectByType<SetupController>();
        VisualElement setupRoot = setup.RootElement;

        Button custom = RequireButton(setupRoot, "custom-switch");
        Press(custom);
        yield return null;
        Assert.That(custom.ClassListContains("is-on"), Is.True, "Custom switch did not turn on.");

        foreach (string category in new[] { "cards", "time", "moves" })
        {
            foreach (int row in new[] { 1, 0, 2 })
            {
                string name = $"{category}-option-{row}";
                Button option = RequireButton(setupRoot, name);
                Press(option);
                yield return null;
                Assert.That(option.ClassListContains("is-selected"), Is.True, $"{name} did not become selected.");
            }
        }

        Button group2 = RequireButton(setupRoot, "group-option-2");
        Button group3 = RequireButton(setupRoot, "group-option-3");
        Press(group3);
        yield return null;
        Assert.That(group3.ClassListContains("is-selected"), Is.True, "Triples mode button did not select.");
        Assert.That(RequireButton(setupRoot, "cards-option-1").text, Is.EqualTo("15"));
        Assert.That(RequireButton(setupRoot, "cards-option-2").text, Is.EqualTo("18"));

        Press(group2);
        yield return null;
        Assert.That(group2.ClassListContains("is-selected"), Is.True, "Pairs mode button did not select.");
        Assert.That(RequireButton(setupRoot, "cards-option-1").text, Is.EqualTo("16"));
        Assert.That(RequireButton(setupRoot, "cards-option-2").text, Is.EqualTo("20"));

        Press(custom);
        yield return null;
        Assert.That(custom.ClassListContains("is-on"), Is.False, "Custom switch did not turn off.");
        foreach (string category in new[] { "cards", "time", "moves" })
            Assert.That(RequireButton(setupRoot, $"{category}-option-0").ClassListContains("is-selected"), Is.True);

        Press(RequireButton(setupRoot, "back-button"));
        yield return WaitFor(() => SceneManager.GetActiveScene().name == "MainMenu" &&
                                    Object.FindAnyObjectByType<MainMenuController>()?.RootElement != null,
            3f, "Setup Back did not return to MainMenu.");

        Press(RequireButton(Object.FindAnyObjectByType<MainMenuController>().RootElement, "training-button"));
        yield return WaitFor(() => SceneManager.GetActiveScene().name == "Training" &&
                                    Object.FindAnyObjectByType<TrainingController>()?.RootElement != null,
            3f, "Training button did not open Training.");

        TrainingController training = Object.FindAnyObjectByType<TrainingController>();
        VisualElement trainingRoot = training.RootElement;
        Label progress = Require<Label>(trainingRoot, "training-progress");
        Assert.That(progress.text, Does.Contain("1 / 12"));

        Press(RequireButton(trainingRoot, "next-button"));
        yield return null;
        Assert.That(progress.text, Does.Contain("2 / 12"));
        Press(RequireButton(trainingRoot, "back-button"));
        yield return null;
        Assert.That(progress.text, Does.Contain("1 / 12"));
        Press(RequireButton(trainingRoot, "back-button"));
        yield return null;
        Assert.That(progress.text, Does.Contain("12 / 12"));
        Press(RequireButton(trainingRoot, "next-button"));
        yield return null;
        Assert.That(progress.text, Does.Contain("1 / 12"));

        Press(RequireButton(trainingRoot, "exit-button"));
        yield return WaitFor(() => SceneManager.GetActiveScene().name == "MainMenu" &&
                                    Object.FindAnyObjectByType<MainMenuController>()?.RootElement != null,
            3f, "Training Exit did not return to MainMenu.");

        Press(RequireButton(Object.FindAnyObjectByType<MainMenuController>().RootElement, "start-button"));
        yield return WaitFor(() => SceneManager.GetActiveScene().name == "ParamsSelection" &&
                                    Object.FindAnyObjectByType<SetupController>()?.RootElement != null,
            3f, "Second Start game click failed.");
        Press(RequireButton(Object.FindAnyObjectByType<SetupController>().RootElement, "start-button"));
        yield return WaitFor(() => SceneManager.GetActiveScene().name == "Game" &&
                                    Object.FindAnyObjectByType<GameJudge>()?.RootElement != null,
            3f, "Setup Start did not launch Game.");
        Assert.That(Time.timeScale, Is.EqualTo(1f));
    }

    [UnityTest]
    public IEnumerator PauseButtonsPauseResumeRestartAndExit()
    {
        yield return LoadScene("Game", () =>
        {
            GameJudge judge = Object.FindAnyObjectByType<GameJudge>();
            return judge != null && judge.RootElement?.Q<Button>("pause-button") != null;
        });

        GameJudge judge = Object.FindAnyObjectByType<GameJudge>();
        GameRound round = Object.FindAnyObjectByType<GameRound>();
        VisualElement root = judge.RootElement;

        Press(RequireButton(root, "pause-button"));
        yield return null;
        Assert.That(round.IsPaused, Is.True, "Pause button did not pause the round.");
        Assert.That(Time.timeScale, Is.Zero);
        Assert.That(Require<VisualElement>(root, "pause-panel").ClassListContains("is-visible"), Is.True);

        Press(RequireButton(root, "resume-button"));
        yield return null;
        Assert.That(round.IsPaused, Is.False, "Continue button did not resume the round.");
        Assert.That(Time.timeScale, Is.EqualTo(1f));
        Assert.That(Require<VisualElement>(root, "pause-panel").ClassListContains("is-visible"), Is.False);

        Press(RequireButton(root, "pause-button"));
        yield return null;
        Assert.That(round.IsPaused, Is.True);
        Press(RequireButton(root, "pause-restart-button"));
        yield return null;
        yield return WaitFor(() =>
        {
            GameJudge reloaded = Object.FindAnyObjectByType<GameJudge>();
            return reloaded != null && reloaded != judge && reloaded.RootElement?.Q<Button>("pause-button") != null;
        }, 3f, "Pause Restart did not reload Game.");
        Assert.That(Time.timeScale, Is.EqualTo(1f));
        Assert.That(Object.FindAnyObjectByType<GameRound>().IsPaused, Is.False);

        judge = Object.FindAnyObjectByType<GameJudge>();
        root = judge.RootElement;
        Press(RequireButton(root, "pause-button"));
        yield return null;
        Press(RequireButton(root, "pause-menu-button"));
        yield return WaitFor(() => SceneManager.GetActiveScene().name == "MainMenu" &&
                                    Object.FindAnyObjectByType<MainMenuController>()?.RootElement != null,
            3f, "Pause Exit to menu did not open MainMenu.");
        Assert.That(Time.timeScale, Is.EqualTo(1f));
    }

    [UnityTest]
    public IEnumerator GameplayVictoryClicksEveryCardAndRestartsFromResult()
    {
        yield return LoadGameUntilPlaying();

        Card[] cards = Object.FindObjectsByType<Card>();
        Assert.That(cards.Length, Is.EqualTo(12));
        List<IGrouping<int, Card>> pairs = cards.GroupBy(card => card.Index).ToList();
        Assert.That(pairs.Count, Is.EqualTo(6));

        foreach (IGrouping<int, Card> pair in pairs)
        {
            Card first = pair.ElementAt(0);
            Card second = pair.ElementAt(1);
            Assert.That(pair.Count(), Is.EqualTo(2));

            yield return ClickWorld(first.transform.position);
            Assert.That(first.IsBackSide, Is.False, "Card did not open after a real mouse click.");
            yield return ClickWorld(second.transform.position);
            Assert.That(second.IsBackSide, Is.False, "Second card did not open after a real mouse click.");
            yield return WaitFor(() => first == null && second == null, 3f,
                $"Matching cards {first?.Index} did not disappear.");
        }

        yield return WaitFor(() => Time.timeScale == 0f, 3f, "Victory did not stop the round.");
        GameJudge judge = Object.FindAnyObjectByType<GameJudge>();
        Assert.That(Object.FindObjectsByType<Card>(), Is.Empty);
        Assert.That(Require<Label>(judge.RootElement, "result-title").text, Is.EqualTo("Victory"));
        Assert.That(Require<Label>(judge.RootElement, "hud-moves-value").text, Is.EqualTo("4"));
        Assert.That(Require<VisualElement>(judge.RootElement, "end-menu").ClassListContains("is-visible"), Is.True);

        Press(RequireButton(judge.RootElement, "end-restart-button"));
        yield return null;
        yield return WaitFor(() =>
        {
            GameJudge reloaded = Object.FindAnyObjectByType<GameJudge>();
            return reloaded != null && reloaded != judge && reloaded.RootElement != null &&
                   reloaded.RootElement.Q<VisualElement>("end-menu")?.ClassListContains("is-visible") == false;
        }, 3f, "End Restart did not start a fresh round.");
        Assert.That(Time.timeScale, Is.EqualTo(1f));
        Assert.That(Object.FindObjectsByType<Card>().Length, Is.EqualTo(12));
    }

    [UnityTest]
    public IEnumerator GameplayDefeatByMismatchesOpensDefeatAndExitsToMenu()
    {
        yield return LoadGameUntilPlaying();

        GameJudge judge = Object.FindAnyObjectByType<GameJudge>();
        Label moves = Require<Label>(judge.RootElement, "hud-moves-value");

        for (int attempt = 0; attempt < 10; attempt++)
        {
            Card[] cards = Object.FindObjectsByType<Card>();
            Card first = cards[0];
            Card second = cards.First(card => card.Index != first.Index);
            int movesBefore = int.Parse(moves.text);

            yield return ClickWorld(first.transform.position);
            Assert.That(first.IsBackSide, Is.False);
            yield return ClickWorld(second.transform.position);
            Assert.That(second.IsBackSide, Is.False);

            yield return WaitFor(() => int.Parse(moves.text) < movesBefore || Time.timeScale == 0f, 3f,
                $"Mismatch attempt {attempt + 1} was not resolved.");

            if (Time.timeScale == 0f)
                break;

            yield return WaitFor(() => first.IsBackSide && second.IsBackSide, 2f,
                "Mismatched cards did not turn face down.");

            Animation flip = first.GetComponent<Animation>();
            AnimationClip closeClip = flip != null ? flip.GetClip("ToBack") : null;
            yield return new WaitForSecondsRealtime((closeClip != null ? closeClip.length : 0.5f) + 0.15f);
        }

        yield return WaitFor(() => Time.timeScale == 0f, 3f, "Ten mismatches did not end the round.");
        Assert.That(moves.text, Is.EqualTo("0"));
        Assert.That(Require<Label>(judge.RootElement, "result-title").text, Is.EqualTo("Defeat"));
        Assert.That(Require<VisualElement>(judge.RootElement, "end-menu").ClassListContains("is-visible"), Is.True);
        Assert.That(Require<Button>(judge.RootElement, "pause-button").enabledSelf, Is.False);

        Press(RequireButton(judge.RootElement, "end-menu-button"));
        yield return WaitFor(() => SceneManager.GetActiveScene().name == "MainMenu" &&
                                    Object.FindAnyObjectByType<MainMenuController>()?.RootElement != null,
            3f, "Exit to menu from Defeat did not open MainMenu.");
        Assert.That(Time.timeScale, Is.EqualTo(1f));
    }

    private static IEnumerator LoadScene(string sceneName, Func<bool> ready)
    {
        SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        yield return null;
        yield return WaitFor(ready, 5f, $"Scene {sceneName} did not become ready.");
    }

    private static IEnumerator LoadGameUntilPlaying()
    {
        SceneManager.LoadScene("Game", LoadSceneMode.Single);
        yield return null;
        yield return WaitFor(() =>
        {
            Card[] cards = Object.FindObjectsByType<Card>();
            return cards.Length == 12 && cards.All(card => card.IsBackSide) &&
                   Object.FindAnyObjectByType<GameJudge>()?.RootElement != null;
        }, 8f, "Game field did not finish its initial reveal.");

        AnimationClip closeClip = Object.FindObjectsByType<Card>()[0]
            .GetComponent<Animation>().GetClip("ToBack");
        yield return new WaitForSecondsRealtime((closeClip != null ? closeClip.length : 0.5f) + 0.25f);
        Assert.That(Time.timeScale, Is.EqualTo(1f));
        Assert.That(Object.FindAnyObjectByType<GameRound>().Phase, Is.EqualTo(RoundPhase.Playing),
            "Round did not enter Playing after the initial reveal.");
    }

    private static IEnumerator ClickWorld(Vector3 worldPosition)
    {
        Camera camera = Camera.main;
        Assert.That(camera, Is.Not.Null, "Main camera is required for card clicks.");
        Vector3 screen = camera.WorldToScreenPoint(worldPosition);
        Vector2 position = new Vector2(screen.x, screen.y);

        Mouse mouse = EnsureTestMouse();
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position });
        yield return null;
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position }.WithButton(InputMouseButton.Left, true));
        yield return null;
        Assert.That(mouse.position.ReadValue(), Is.EqualTo(position));
        Assert.That(mouse.leftButton.isPressed, Is.True, "Queued mouse press was not delivered to Input System.");
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position });
        yield return null;
        Assert.That(mouse.leftButton.isPressed, Is.False, "Queued mouse release was not delivered to Input System.");
    }

    private static Mouse EnsureTestMouse()
    {
        // GameRound читает Mouse.current, поэтому события нужно отправлять
        // именно текущему устройству, а не отдельному неактивному экземпляру.
        if (Mouse.current != null)
            return Mouse.current;

        if (_testMouse == null || !_testMouse.added)
            _testMouse = InputSystem.AddDevice<Mouse>("PlayModeTestMouse");
        return _testMouse;
    }

    private static void Press(Button button)
    {
        Assert.That(button, Is.Not.Null);
        Assert.That(button.enabledSelf, Is.True, $"Button '{button.name}' is disabled.");
        Assert.That(button.resolvedStyle.display, Is.Not.EqualTo(DisplayStyle.None), $"Button '{button.name}' is hidden.");
        button.Focus();
        using NavigationSubmitEvent click = NavigationSubmitEvent.GetPooled();
        click.target = button;
        button.SendEvent(click);
    }

    private static Button RequireButton(VisualElement root, string name)
    {
        return Require<Button>(root, name);
    }

    private static T Require<T>(VisualElement root, string name) where T : VisualElement
    {
        Assert.That(root, Is.Not.Null, "UI Toolkit root is not ready.");
        T element = root.Q<T>(name);
        Assert.That(element, Is.Not.Null, $"UI element '{name}' was not found.");
        return element;
    }

    private static IEnumerator WaitFor(Func<bool> condition, float timeoutSeconds, string failureMessage)
    {
        float deadline = Time.realtimeSinceStartup + timeoutSeconds;
        while (!condition())
        {
            if (Time.realtimeSinceStartup > deadline)
                Assert.Fail(failureMessage);
            yield return null;
        }
    }
}
