using UnityEngine;
using UnityEngine.UIElements;

public sealed class GameJudge : ToolkitController
{
    private Label _groupCaption;
    private Label _movesCaption;
    private Label _timeCaption;
    private Label _groupValue;
    private Label _movesValue;
    private Label _timeValue;
    private Label _resultTitle;
    private VisualElement _hud;
    private VisualElement _endMenu;
    private Button _restart;
    private Button _exitToMenu;

    private int _groupSize;
    private int _moves;
    private float _timeRemaining;
    private int _displayedSeconds = -1;
    private bool _hasRound;
    private bool _resultShown;
    private bool _won;
    private GameRound _round;
    private int _lastScreenWidth = -1;
    private int _lastScreenHeight = -1;

    protected override void Bind(VisualElement root)
    {
        _groupCaption = Find<Label>("hud-group-caption");
        _movesCaption = Find<Label>("hud-moves-caption");
        _timeCaption = Find<Label>("hud-time-caption");
        _groupValue = Find<Label>("hud-group-value");
        _movesValue = Find<Label>("hud-moves-value");
        _timeValue = Find<Label>("hud-time-value");
        _resultTitle = Find<Label>("result-title");
        _hud = Find<VisualElement>("hud");
        _endMenu = Find<VisualElement>("end-menu");
        _restart = Find<Button>("end-restart-button");
        _exitToMenu = Find<Button>("end-menu-button");
        _round = GetComponent<GameRound>();
        VisualElement gameRoot = Find<VisualElement>("game-ui");
        gameRoot.RegisterCallback<PointerDownEvent>(OnGamePointerDown, TrickleDown.TrickleDown);

        SceneNavigator navigator = GetComponent<SceneNavigator>();
        _restart.clicked += navigator.RestartGame;
        _exitToMenu.clicked += navigator.OpenMainMenu;

        ApplyResponsiveHud();
        Render();
    }

    private void OnGamePointerDown(PointerDownEvent evt)
    {
        if (evt.button != 0 || _round == null)
            return;

        VisualElement panelRoot = Root.panel?.visualTree;
        if (panelRoot == null || panelRoot.layout.width <= 0f || panelRoot.layout.height <= 0f)
            return;

        float screenX = evt.position.x * Screen.width / panelRoot.layout.width;
        float screenY = Screen.height - evt.position.y * Screen.height / panelRoot.layout.height;
        _round.HandleScreenPosition(new Vector2(screenX, screenY));
    }

    private void Update()
    {
        if (_hud != null && (Screen.width != _lastScreenWidth || Screen.height != _lastScreenHeight))
            ApplyResponsiveHud();
    }

    public void Initialize(int groupSize, int moves, float timeRemaining)
    {
        _groupSize = groupSize;
        _moves = moves;
        _timeRemaining = timeRemaining;
        _hasRound = true;
        _resultShown = false;
        _displayedSeconds = -1;
        Render();
    }

    public void SetMoves(int moves)
    {
        _moves = moves;
        if (Root != null)
            _movesValue.text = moves.ToString();
    }

    public void SetTime(float timeRemaining)
    {
        _timeRemaining = timeRemaining;
        int seconds = Mathf.Max(0, Mathf.CeilToInt(timeRemaining));
        if (seconds == _displayedSeconds)
            return;

        _displayedSeconds = seconds;
        if (Root != null)
            _timeValue.text = FormatTime(seconds);
    }

    public void ShowResult(bool won)
    {
        if (_resultShown)
            return;

        _resultShown = true;
        _won = won;
        RenderResult();
    }

    protected override void RefreshTexts()
    {
        _groupCaption.text = Localization.Get(UiText.GameGroup);
        _movesCaption.text = Localization.Get(UiText.GameMoves);
        _timeCaption.text = Localization.Get(UiText.GameTime);
        _restart.text = Localization.Get(UiText.GameRestart);
        _exitToMenu.text = Localization.Get(UiText.GameExitToMenu);
        RenderResult();
    }

    private void Render()
    {
        if (Root == null)
            return;

        if (_hasRound)
        {
            _groupValue.text = _groupSize.ToString();
            _movesValue.text = _moves.ToString();
        }

        SetTime(_timeRemaining);
        RenderResult();
    }

    private void RenderResult()
    {
        if (Root == null || _resultTitle == null)
            return;

        Root.EnableInClassList("result-win", _resultShown && _won);
        Root.EnableInClassList("result-defeat", _resultShown && !_won);
        _resultTitle.text = Localization.Get(_won ? UiText.GameVictory : UiText.GameDefeat);
        _endMenu.EnableInClassList("is-visible", _resultShown);
    }

    private static string FormatTime(int seconds)
    {
        return $"{seconds / 60}:{seconds % 60:00}";
    }

    private void ApplyResponsiveHud()
    {
        if (_hud == null || Screen.width <= 0 || Screen.height <= 0)
            return;

        _lastScreenWidth = Screen.width;
        _lastScreenHeight = Screen.height;

        // На 4:3-планшетах и коротких экранах поле поднимается выше относительно
        // логического viewport. На вытянутых телефонах оставляем запас под вырез.
        float aspectRatio = (float)Screen.width / Screen.height;
        _hud.style.top = aspectRatio < 0.52f ? 112f : 12f;
    }
}
