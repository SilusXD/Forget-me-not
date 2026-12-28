using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class TrainingController : MonoBehaviour
{
    [SerializeField] private GameObject _stepImage;
    [SerializeField] private GameObject _stepText;

    [SerializeField] private List<Sprite> _stepsSpites;
    [SerializeField] private List<string> _stepsTexts;

    private RectTransform _stepImageCompRectTransform;
    private Image _stepImageCompImage;
    private TMP_Text _stepTextCompText;
    private int _stepIndex = 0;

    private void Awake()
    {
        _stepImageCompRectTransform = _stepImage.GetComponent<RectTransform>();
        _stepImageCompImage = _stepImage.GetComponent<Image>();
        _stepTextCompText = _stepText.GetComponent<TMP_Text>();
    }

    private void Start()
    {
        SetStepData(_stepsSpites[_stepIndex], _stepsTexts[_stepIndex]);
    }

    public void Back()
    {
        if(_stepIndex > 0)
        {
            _stepIndex--;
        }
        else
        {
            _stepIndex = _stepsTexts.Count - 1;
        }

        SetStepData(_stepsSpites[_stepIndex], _stepsTexts[_stepIndex]);
    }

    public void Next()
    {
        if(_stepIndex < _stepsTexts.Count - 1)
        {
            _stepIndex++;
        }
        else
        {
            _stepIndex = 0;
        }

        SetStepData(_stepsSpites[_stepIndex], _stepsTexts[_stepIndex]);
    }

    private void SetStepData(Sprite sprite, string text)
    {
        var newWidth = _stepImageCompRectTransform.rect.height * (sprite.rect.width / sprite.rect.height);

        _stepImageCompRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, newWidth);
        _stepImageCompImage.sprite = sprite;
        _stepTextCompText.text = text;
    }
}
