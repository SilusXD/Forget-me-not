using System.Globalization;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ModeSelection : MonoBehaviour
{
    [SerializeField] private GameObject _twoCards;
    [SerializeField] private GameObject _threeCards;

    private TMP_Text _twoCardsText;
    private TMP_Text _threeCardsText;

    private Toggle _twoCardsToggle;
    private Toggle _threeCardsToggle;

    private void Awake()
    {
        _twoCardsText = _twoCards.transform.Find("Text (TMP)").GetComponent<TMP_Text>();
        _threeCardsText = _threeCards.transform.Find("Text (TMP)").GetComponent<TMP_Text>();

        _twoCardsToggle = _twoCards.GetComponent<Toggle>();
        _threeCardsToggle = _threeCards.GetComponent<Toggle>();
    }

    private void Start()
    {
        SetGameProperties();
    }

    public void SetGameProperties()
    {
        if (_twoCardsToggle.isOn)
        {
            GameProperties.countOfClosedCards = int.Parse(_twoCardsText.text);
        }
        else if (_threeCardsToggle.isOn)
        {
            GameProperties.countOfClosedCards = int.Parse(_threeCardsText.text);
        }
    }
}
