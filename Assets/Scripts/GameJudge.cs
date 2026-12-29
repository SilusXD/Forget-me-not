using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class GameJudge : MonoBehaviour
{
    [SerializeField] private GameObject _endMenu;
    [SerializeField] private GameObject _imageVictoryOrDefeat;
    [SerializeField] private Sprite _victory;
    [SerializeField] private Sprite _defeat;
    [SerializeField] private GameObject _modes;
    [SerializeField] private GameObject _steps;
    [SerializeField] private GameObject _time;

    private TMP_Text _modesText;
    private TMP_Text _stepsText;
    private TMP_Text _timeText;
    private Image _resultImage;
    private int _displayedSeconds = -1;

    private void Awake()
    {
        _modesText = _modes.GetComponent<TMP_Text>();
        _stepsText = _steps.GetComponent<TMP_Text>();
        _timeText = _time.GetComponent<TMP_Text>();
        _resultImage = _imageVictoryOrDefeat.GetComponent<Image>();
    }

    public void Initialize(int groupSize, int moves, float timeRemaining)
    {
        _modesText.text = groupSize.ToString();
        SetMoves(moves);
        SetTime(timeRemaining);
    }

    public void SetMoves(int moves)
    {
        _stepsText.text = moves.ToString();
    }

    public void SetTime(float timeRemaining)
    {
        int seconds = Mathf.Max(0, Mathf.CeilToInt(timeRemaining));
        if (seconds == _displayedSeconds)
            return;

        _displayedSeconds = seconds;
        _timeText.text = $"{seconds / 60}:{seconds % 60:00}";
    }

    public void ShowResult(bool won)
    {
        if (_endMenu.activeSelf)
            return;

        _resultImage.sprite = won ? _victory : _defeat;
        _endMenu.SetActive(true);
    }
}
