using UnityEngine;
using UnityEngine.UIElements;

public sealed class MainMenuController : ToolkitController
{
    private SceneNavigator _navigator;
    private Label _title;
    private Label _tagline;
    private Button _start;
    private Button _training;
    private Button _exit;
    private Button _language;

    protected override void Bind(VisualElement root)
    {
        _navigator = GetComponent<SceneNavigator>();
        _title = Find<Label>("game-title");
        _tagline = Find<Label>("game-tagline");
        _start = Find<Button>("start-button");
        _training = Find<Button>("training-button");
        _exit = Find<Button>("exit-button");
        _language = Find<Button>("language-button");

        _start.clicked += _navigator.OpenParamsSelection;
        _training.clicked += _navigator.OpenTraining;
        _exit.clicked += _navigator.Quit;
        _language.clicked += Localization.ToggleLanguage;
    }

    protected override void RefreshTexts()
    {
        _title.text = Localization.Get(UiText.AppTitle);
        _tagline.text = Localization.Get(UiText.AppTagline);
        _start.text = Localization.Get(UiText.MenuStart);
        _training.text = Localization.Get(UiText.MenuTraining);
        _exit.text = Localization.Get(UiText.MenuExit);
        _language.text = Localization.Get(UiText.MenuLanguage);
    }
}
