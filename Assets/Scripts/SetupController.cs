using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class SetupController : MonoBehaviour
{
    [Serializable]
    private sealed class OptionRow
    {
        public GameObject cardsToggle;
        public GameObject timeToggle;
        public GameObject movesToggle;
        public int cardCount;
        public int timeSeconds;
        public int moveCount;
    }

    [SerializeField] private GameObject _twoCards;
    [SerializeField] private GameObject _threeCards;
    [SerializeField] private GameObject _switcher;
    [SerializeField] private OptionRow _easy;
    [SerializeField] private OptionRow _medium;
    [SerializeField] private OptionRow _hard;
    [SerializeField] private Sprite _onSprite;
    [SerializeField] private Sprite _offSprite;
    [SerializeField] private SceneNavigator _navigator;

    private OptionRow[] _rows;
    private Toggle[] _cardsToggles;
    private Toggle[] _timeToggles;
    private Toggle[] _movesToggles;
    private TMP_Text[] _cardsLabels;

    private Toggle _pairsToggle;
    private Toggle _triplesToggle;
    private Toggle _customToggle;
    private Animation _customAnimation;
    private Image _customImage;
    private bool _applyingPreset;

    private void Awake()
    {
        _rows = new[] { _easy, _medium, _hard };
        _cardsToggles = new Toggle[_rows.Length];
        _timeToggles = new Toggle[_rows.Length];
        _movesToggles = new Toggle[_rows.Length];
        _cardsLabels = new TMP_Text[_rows.Length];

        _pairsToggle = _twoCards.GetComponent<Toggle>();
        _triplesToggle = _threeCards.GetComponent<Toggle>();
        _customToggle = _switcher.GetComponent<Toggle>();
        _customAnimation = _switcher.GetComponent<Animation>();
        _customImage = _switcher.transform.parent.GetComponent<Image>();

        for (int i = 0; i < _rows.Length; i++)
        {
            OptionRow row = _rows[i];
            _cardsToggles[i] = row.cardsToggle.GetComponent<Toggle>();
            _timeToggles[i] = row.timeToggle.GetComponent<Toggle>();
            _movesToggles[i] = row.movesToggle.GetComponent<Toggle>();
            _cardsLabels[i] = row.cardsToggle.GetComponentInChildren<TMP_Text>(true);
        }

        _pairsToggle.onValueChanged.AddListener(OnModeChanged);
        _triplesToggle.onValueChanged.AddListener(OnModeChanged);
        _customToggle.onValueChanged.AddListener(OnCustomModeChanged);

        for (int i = 0; i < _rows.Length; i++)
        {
            int rowIndex = i;
            _cardsToggles[i].onValueChanged.AddListener(isOn => OnOptionChanged(rowIndex, isOn));
            _timeToggles[i].onValueChanged.AddListener(isOn => OnOptionChanged(rowIndex, isOn));
            _movesToggles[i].onValueChanged.AddListener(isOn => OnOptionChanged(rowIndex, isOn));
        }
    }

    private void Start()
    {
        RefreshCardLabels();
        ApplyCustomVisual(_customToggle.isOn);
    }

    private void OnModeChanged(bool _)
    {
        RefreshCardLabels();
    }

    private void OnCustomModeChanged(bool isOn)
    {
        _customAnimation.Play(isOn ? "SwitchOn" : "SwitchOff");
        ApplyCustomVisual(isOn);

        if (!isOn)
            ApplyPreset(_rows[0]);

        RefreshCardLabels();
    }

    private void OnOptionChanged(int rowIndex, bool isOn)
    {
        if (_applyingPreset || !isOn || _customToggle.isOn)
            return;

        ApplyPreset(_rows[rowIndex]);
        RefreshCardLabels();
    }

    private void ApplyPreset(OptionRow selectedRow)
    {
        _applyingPreset = true;
        for (int i = 0; i < _rows.Length; i++)
        {
            bool isSelected = ReferenceEquals(_rows[i], selectedRow);
            _cardsToggles[i].isOn = isSelected;
            _timeToggles[i].isOn = isSelected;
            _movesToggles[i].isOn = isSelected;
        }
        _applyingPreset = false;
    }

    private void RefreshCardLabels()
    {
        int groupSize = _triplesToggle.isOn ? 3 : 2;
        for (int i = 0; i < _rows.Length; i++)
        {
            int playableCount = _rows[i].cardCount / groupSize * groupSize;
            _cardsLabels[i].text = playableCount.ToString();
        }
    }

    private void ApplyCustomVisual(bool isOn)
    {
        _customImage.sprite = isOn ? _onSprite : _offSprite;
    }

    public void StartGame()
    {
        int groupSize = _triplesToggle.isOn ? 3 : 2;
        int cards = SelectedValue(_cardsToggles, row => row.cardCount);
        int timeSeconds = SelectedValue(_timeToggles, row => row.timeSeconds);
        int moves = SelectedValue(_movesToggles, row => row.moveCount);

        GameSession.SetRules(new GameRules(cards, groupSize, timeSeconds, moves));
        _navigator.OpenGame();
    }

    private int SelectedValue(Toggle[] toggles, Func<OptionRow, int> getter)
    {
        for (int i = 0; i < toggles.Length; i++)
        {
            if (toggles[i].isOn)
                return getter(_rows[i]);
        }

        throw new InvalidOperationException("No setup option is selected.");
    }
}
