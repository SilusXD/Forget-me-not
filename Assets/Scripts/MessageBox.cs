using UnityEngine;
using UnityEngine.UI;

public sealed class MessageBox : MonoBehaviour
{
    private Image _textImage;
    private RectTransform _rectTransform;

    private void Awake()
    {
        _textImage = transform.Find("TextImage").GetComponent<Image>();
        _rectTransform = GetComponent<RectTransform>();
    }

    public void Show(Sprite sprite)
    {
        _rectTransform.anchoredPosition = Vector2.zero;
        transform.SetAsLastSibling();
        _textImage.sprite = sprite;
    }

    public void Hide()
    {
        Destroy(gameObject);
    }
}
