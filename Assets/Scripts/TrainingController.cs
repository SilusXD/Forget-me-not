using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class TrainingController : ToolkitController
{
    [SerializeField] private List<Sprite> _stepsSprites = new List<Sprite>();

    private VisualElement _stepImage;
    private Label _stepText;
    private Label _progress;
    private Button _back;
    private Button _next;
    private Button _exit;
    private int _stepIndex;

    protected override void Bind(VisualElement root)
    {
        _stepImage = Find<VisualElement>("step-image");
        _stepText = Find<Label>("step-text");
        _progress = Find<Label>("training-progress");
        _back = Find<Button>("back-button");
        _next = Find<Button>("next-button");
        _exit = Find<Button>("exit-button");

        SceneNavigator navigator = GetComponent<SceneNavigator>();
        _back.clicked += () => Move(-1);
        _next.clicked += () => Move(1);
        _exit.clicked += navigator.OpenMainMenu;
        Render();
    }

    protected override void RefreshTexts()
    {
        _back.text = Localization.Get(UiText.TrainingBack);
        _next.text = Localization.Get(UiText.TrainingNext);
        _exit.text = Localization.Get(UiText.TrainingExit);
        Render();
    }

    public void Back()
    {
        Move(-1);
    }

    public void Next()
    {
        Move(1);
    }

    private void Move(int delta)
    {
        if (_stepsSprites.Count == 0)
            return;

        _stepIndex = (_stepIndex + delta + _stepsSprites.Count) % _stepsSprites.Count;
        Render();
    }

    private void Render()
    {
        if (Root == null)
            return;

        int count = _stepsSprites.Count;
        if (count == 0)
        {
            _stepText.text = string.Empty;
            _progress.text = string.Empty;
            return;
        }

        _stepIndex = Mathf.Clamp(_stepIndex, 0, count - 1);
        _stepImage.style.backgroundImage = new StyleBackground(_stepsSprites[_stepIndex]);
        _stepText.text = Localization.Get($"{UiText.TrainingStepPrefix}{_stepIndex + 1:00}");
        _progress.text = string.Format(Localization.Get(UiText.TrainingProgress), _stepIndex + 1, count);
    }
}
