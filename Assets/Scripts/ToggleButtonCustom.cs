using UnityEngine;
using UnityEngine.UI;

public class ToggleButtonCustom : MonoBehaviour
{
    [SerializeField] private ParamsSelection _baseParamSelection; 
    [SerializeField] private GameObject _switcher; 
    [SerializeField] private Sprite _onSprite;
    [SerializeField] private Sprite _offSprite;

    private Image _cutomToggleImage;
    private Toggle _switcherToggle; 
    private Animation _animation;

    private void Awake()
    {
        _cutomToggleImage = GetComponent<Image>();
        _switcherToggle = _switcher.GetComponent<Toggle>();
        _animation = _switcher.GetComponent<Animation>();
    }

    public void OnValueChanged()
    {
        if (_switcherToggle.isOn)
        {
            _animation.Play("SwitchOn");
            Invoke(nameof(ChangeSprite), 0.3f);
        }
        else
        {
            _animation.Play("SwitchOff");
            Invoke(nameof(ChangeSprite), 0.3f);
            _baseParamSelection.SetBaseDifficulty();
        }
    }

    public void ChangeSprite()
    {
        if (_switcherToggle.isOn)
        {
            _cutomToggleImage.sprite = _onSprite;
        }
        else
        {
            _cutomToggleImage.sprite = _offSprite;
        }
    }
}
