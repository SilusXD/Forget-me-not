using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ParamsSelection : MonoBehaviour
{
    [SerializeField] private GameObject _customSwitcher;
    [SerializeField] private GameObject _countCards;
    [SerializeField] private GameObject _time;
    [SerializeField] private GameObject _countSteps;

    private TMP_Text _countCardsText;
    private TMP_Text _timeText;
    private TMP_Text _countStepsText;

    private Toggle _customToggle;
    private Toggle _countCardsToggle;
    private Toggle _timeToggle;
    private Toggle _countStepsToggle;

    private bool _countCardsIsOn;
    private bool _timeIsOn;
    private bool _countStepsIsOn;
    private void Awake()
    {
        _customToggle = _customSwitcher.GetComponent<Toggle>();
        _countCardsToggle = _countCards.GetComponent<Toggle>();
        _timeToggle = _time.GetComponent<Toggle>();
        _countStepsToggle = _countSteps.GetComponent<Toggle>();

        _countCardsText = _countCards.transform.Find("Text (TMP)").GetComponent<TMP_Text>();
        _timeText = _time.transform.Find("Text (TMP)").GetComponent<TMP_Text>();
        _countStepsText = _countSteps.transform.Find("Text (TMP)").GetComponent<TMP_Text>();
    }

    private void Start()
    {
        _countCardsIsOn = _countCardsToggle.isOn;
        _timeIsOn = _timeToggle.isOn;
        _countStepsIsOn = _countStepsToggle.isOn;
        SetGameProperties();
    }

    public void SetBaseDifficulty()
    {
        _timeToggle.isOn = true;
        _timeIsOn = true;

        _countCardsToggle.isOn = true;
        _countCardsIsOn = true;

        _countStepsToggle.isOn = true;
        _countStepsIsOn = true;
    }    

    public void SelectDifficulty()
    {
        if(!_customToggle.isOn)
        {
            if ((_countCardsIsOn == false && _countCardsToggle.isOn == true) ||
                (_timeIsOn == false && _timeToggle.isOn == true) ||
                (_countStepsIsOn == false && _countStepsToggle.isOn == true))
            {
                _countCardsToggle.isOn = _countCardsIsOn = true;
                _timeToggle.isOn = _timeIsOn = true;
                _countStepsToggle.isOn = _countStepsIsOn = true;
            }
            else
            {
                _countCardsIsOn = _countCardsToggle.isOn;
                _timeIsOn = _timeToggle.isOn;
                _countStepsIsOn = _countStepsToggle.isOn;
            }
        }
    }

    public void SetGameProperties()
    {
        if (_countCardsToggle.isOn)
        {
            GameProperties.countRows = int.Parse(_countCardsText.text) / GameProperties.countColumns;
        }

        if(_timeToggle.isOn)
        {
            GameProperties.originalTime = (float)(TimeSpan.ParseExact(_timeText.text, @"m\:ss", CultureInfo.InvariantCulture).TotalSeconds);
        }

        if(_countStepsToggle.isOn)
        {
            GameProperties.originalCountOfSteps = int.Parse(_countStepsText.text);
        }
    }

}
