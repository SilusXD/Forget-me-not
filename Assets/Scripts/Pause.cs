using UnityEngine;
using UnityEngine.UI;

public sealed class Pause : MonoBehaviour
{
    [SerializeField] private GameObject _gameMenu;
    [SerializeField] private Sprite _pause;
    [SerializeField] private Sprite _play;

    private GameRound _round;
    private Image _icon;
    private Button _button;

    private void Awake()
    {
        _round = FindAnyObjectByType<GameRound>();
        _icon = GetComponentInParent<Image>();
        _button = GetComponentInParent<Button>();
        _gameMenu.SetActive(false);
    }

    public void ShowAndHide()
    {
        if (_round == null)
            return;

        _round.TogglePause();
        RefreshVisuals();
    }

    public void HideMenu()
    {
        if (_round != null && _round.IsPaused)
            _round.TogglePause();

        RefreshVisuals();
    }

    public void HandleGameEnded()
    {
        _gameMenu.SetActive(false);
        if (_button != null)
            _button.enabled = false;
    }

    private void RefreshVisuals()
    {
        bool paused = _round != null && _round.IsPaused;
        _gameMenu.SetActive(paused);
        if (_icon != null)
            _icon.sprite = paused ? _play : _pause;
    }
}
