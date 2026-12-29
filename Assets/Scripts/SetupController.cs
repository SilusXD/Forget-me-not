using UnityEngine;
using UnityEngine.UIElements;

public sealed class SetupController : ToolkitController
{
    private readonly SetupSelection _selection = new SetupSelection();
    private readonly Button[,] _optionButtons = new Button[3, 3];

    private SceneNavigator _navigator;
    private Label _title;
    private Label[] _columnTitles;
    private Button[] _groupButtons;
    private Button _customSwitch;
    private Label _customLabel;
    private Button _back;
    private Button _start;

    protected override void Bind(VisualElement root)
    {
        _navigator = GetComponent<SceneNavigator>();
        _title = Find<Label>("setup-title");
        _columnTitles = new[]
        {
            Find<Label>("easy-title"),
            Find<Label>("medium-title"),
            Find<Label>("hard-title"),
            Find<Label>("mode-title")
        };
        _customLabel = Find<Label>("custom-label");
        _customSwitch = Find<Button>("custom-switch");
        _groupButtons = new[] { Find<Button>("group-option-2"), Find<Button>("group-option-3") };
        _back = Find<Button>("back-button");
        _start = Find<Button>("start-button");

        BindOptions(SetupCategory.Cards, 0, "cards-option-0", "cards-option-1", "cards-option-2");
        BindOptions(SetupCategory.Time, 1, "time-option-0", "time-option-1", "time-option-2");
        BindOptions(SetupCategory.Moves, 2, "moves-option-0", "moves-option-1", "moves-option-2");

        _groupButtons[0].clicked += () => SetGroupSize(2);
        _groupButtons[1].clicked += () => SetGroupSize(3);
        _customSwitch.clicked += () =>
        {
            _selection.SetCustom(!_selection.IsCustom);
            RefreshState();
        };
        _back.clicked += _navigator.OpenMainMenu;
        _start.clicked += StartGame;
        RefreshState();
    }

    private void BindOptions(SetupCategory category, int categoryIndex, params string[] names)
    {
        for (int row = 0; row < names.Length; row++)
        {
            int capturedRow = row;
            Button button = Find<Button>(names[row]);
            _optionButtons[categoryIndex, row] = button;
            button.clicked += () =>
            {
                _selection.Select(category, capturedRow);
                RefreshState();
            };
        }
    }

    private void SetGroupSize(int groupSize)
    {
        _selection.SetGroupSize(groupSize);
        RefreshState();
    }

    private void StartGame()
    {
        GameSession.SetRules(_selection.CreateRules());
        _navigator.OpenGame();
    }

    private void RefreshState()
    {
        for (int category = 0; category < 3; category++)
        {
            for (int row = 0; row < 3; row++)
            {
                Button button = _optionButtons[category, row];
                if (button == null)
                    continue;

                bool selected = _selection.SelectedRow((SetupCategory)category) == row;
                SetClass(button, "is-selected", selected);

                if ((SetupCategory)category == SetupCategory.Cards)
                    button.text = _selection.PlayableCardCount(row).ToString();
                else if ((SetupCategory)category == SetupCategory.Time)
                    button.text = FormatTime(SetupSelection.OptionValue(SetupCategory.Time, row));
                else
                    button.text = SetupSelection.OptionValue(SetupCategory.Moves, row).ToString();
            }
        }

        SetClass(_groupButtons[0], "is-selected", _selection.GroupSize == 2);
        SetClass(_groupButtons[1], "is-selected", _selection.GroupSize == 3);
        _groupButtons[0].text = "2";
        _groupButtons[1].text = "3";
        SetClass(_customSwitch, "is-on", _selection.IsCustom);
    }

    protected override void RefreshTexts()
    {
        _title.text = Localization.Get(UiText.SetupTitle);
        _columnTitles[0].text = Localization.Get(UiText.SetupEasy);
        _columnTitles[1].text = Localization.Get(UiText.SetupMedium);
        _columnTitles[2].text = Localization.Get(UiText.SetupHard);
        _columnTitles[3].text = Localization.Get(UiText.SetupMode);
        _customLabel.text = Localization.Get(UiText.SetupCustom);
        _back.text = Localization.Get(UiText.SetupBack);
        _start.text = Localization.Get(UiText.SetupStart);
        RefreshState();
    }

    private static string FormatTime(int seconds)
    {
        return $"{seconds / 60}:{seconds % 60:00}";
    }

    private static void SetClass(VisualElement element, string className, bool enabled)
    {
        if (enabled)
            element.AddToClassList(className);
        else
            element.RemoveFromClassList(className);
    }
}
