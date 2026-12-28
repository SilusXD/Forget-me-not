using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Linq;

public class Pause : MonoBehaviour
{
    private bool _active = false;
    private List<Card> _cards;

    [SerializeField] private GameObject _gameMenu;
    [SerializeField] private Sprite _pause;
    [SerializeField] private Sprite _play;

    public void ShowAndHide()
    {
        if(_active)
        {
            HideMenu();
        }
        else
        {
            ShowMenu();
        }
    }

    public void ShowMenu()
    {
        _active = !_active;
        _gameMenu.SetActive(_active);

        PauseGame();

        GetComponentInParent<Image>().sprite = _play;
    }

    public void HideMenu()
    {
        _cards = FindObjectsByType<Card>(FindObjectsSortMode.None).ToList();

        _active = !_active;
        _gameMenu.SetActive(_active);

        foreach (Card card in _cards)
        {
            card.transform.position = new Vector3(card.transform.position.x, card.transform.position.y, card.transform.position.z - 1);
            card.EnableCollider();
        }

        GetComponentInParent<Image>().sprite = _pause;

        Time.timeScale = 1.0f;
        _cards.Clear();
    }

    public void PauseGame()
    {
        _cards = FindObjectsByType<Card>(FindObjectsSortMode.None).ToList();

        foreach (Card card in _cards)
        {
            card.transform.position = new Vector3(card.transform.position.x, card.transform.position.y, card.transform.position.z + 1);
            card.DisableCollider();
        }

        Time.timeScale = 0.0f;

        _cards.Clear();
    }
}
