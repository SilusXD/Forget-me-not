using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameJudge : MonoBehaviour
{
    private Pause _pause;
    private GameVariables _variables;

    [SerializeField] private GameObject _endMenu;
    [SerializeField] private GameObject _pauseButton;
    [SerializeField] private GameObject _imageVictoryOrDefeat;
    [SerializeField] private Sprite _victory;
    [SerializeField] private Sprite _defeat;

    [SerializeField] private GameObject _modes;
    [SerializeField] private GameObject _steps;
    [SerializeField] private GameObject _time;

    private void Awake()
    {
        _variables = FindFirstObjectByType<GameVariables>();
        _pause = FindFirstObjectByType<Pause>();
    }

    void Start()
    {
        _modes.GetComponent<TMP_Text>().text = GameProperties.countOfClosedCards.ToString();
        _steps.GetComponent<TMP_Text>().text = "X";
        _time.GetComponent<TMP_Text>().text = "X";
    }

    void Update()
    {
        _steps.GetComponent<TMP_Text>().text = _variables.countOfSteps.ToString();

        if (_variables.startTimer)
        {
            _variables.time -= Time.deltaTime;
            _time.GetComponent<TMP_Text>().text = TimeSpan.FromSeconds(_variables.time).ToString(@"m\:ss");
        }

        CheckVictoryOrDefeat();
    }

    public void CheckVictoryOrDefeat()
    {

        if (_variables.time <= 0.0f)
        {
            ShowEndMenu(_defeat);
        }

        if (_variables.cardsIsDeleted && _variables.countOfSteps >= 0 && _variables.cardsIsCompared )
        {
            ShowEndMenu(_victory);
        }
        else if(!_variables.cardsIsDeleted && _variables.countOfSteps <= 0 && _variables.cardsIsCompared)
        {
            ShowEndMenu(_defeat);
        }
    }

    private void ShowEndMenu(Sprite _VictoryOrDefeat)
    {
        if(!_endMenu.activeSelf)
        {
            _pauseButton.GetComponent<Button>().enabled = false;
            _pause.PauseGame();
            _imageVictoryOrDefeat.GetComponent<Image>().sprite = _VictoryOrDefeat;
            _endMenu.SetActive(true);
        }
    }
}
