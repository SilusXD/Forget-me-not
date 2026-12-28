using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MessageBox : MonoBehaviour
{
    private Image _textImage;

    private void Awake()
    {
        _textImage = transform.Find("TextImage").GetComponent<Image>();
    }
    public void ShowMessage(Sprite textImage)
    {
        transform.position = Vector3.zero;
        transform.SetSiblingIndex(3);
        _textImage.sprite = textImage;
    }

    public void HideMessage()
    {
        Destroy(gameObject);
    }
        
}
