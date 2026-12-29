using UnityEngine;
using UnityEngine.UIElements;

public sealed class Pause : ToolkitController
{
    private GameRound _round;
    private VisualElement _scrim;
    private VisualElement _pausePanel;
    private Button _pauseButton;
    private Button _continueButton;
    private Button _restartButton;
    private Button _exitButton;
    private Label _title;

    protected override void Awake()
    {
        base.Awake();
        _round = FindAnyObjectByType<GameRound>();
    }

    protected override void Bind(VisualElement root)
    {
        _scrim = Find<VisualElement>("pause-scrim");
        _pausePanel = Find<VisualElement>("pause-panel");
        _pauseButton = Find<Button>("pause-button");
        _continueButton = Find<Button>("resume-button");
        _restartButton = Find<Button>("pause-restart-button");
        _exitButton = Find<Button>("pause-menu-button");
        _title = Find<Label>("pause-title");

        SceneNavigator navigator = GetComponent<SceneNavigator>();
        _pauseButton.clicked += ShowAndHide;
        _continueButton.clicked += ShowAndHide;
        _restartButton.clicked += navigator.RestartGame;
        _exitButton.clicked += navigator.OpenMainMenu;
        RefreshVisuals();
    }

    public void ShowAndHide()
    {
        if (_round == null)
            return;

        _round.TogglePause();
        RefreshVisuals();
    }

    public void HideMenu()
    {
        if (_round != null && _round.IsPaused)
            _round.TogglePause();

        RefreshVisuals();
    }

    public void HandleGameEnded()
    {
        SetOverlayVisible(false);
        if (_pauseButton != null)
            _pauseButton.SetEnabled(false);
    }

    protected override void RefreshTexts()
    {
        _title.text = Localization.Get(UiText.GamePaused);
        _continueButton.text = Localization.Get(UiText.GameContinue);
        _restartButton.text = Localization.Get(UiText.GameRestart);
        _exitButton.text = Localization.Get(UiText.GameExitToMenu);
    }

    private void RefreshVisuals()
    {
        bool paused = _round != null && _round.IsPaused;
        SetOverlayVisible(paused);
        if (_pauseButton != null)
            _pauseButton.EnableInClassList("is-paused", paused);
    }

    private void SetOverlayVisible(bool visible)
    {
        if (_scrim == null)
            return;

        _scrim.EnableInClassList("is-visible", visible);
        _pausePanel.EnableInClassList("is-visible", visible);
    }
}
