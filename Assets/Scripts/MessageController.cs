using UnityEngine;

public sealed class MessageController : MonoBehaviour
{
    [SerializeField] private MessageBox _messageBoxPrefab;
    [SerializeField] private Sprite _textImage;
    [SerializeField] private Canvas _canvas;

    public MessageBox ShowShuffle()
    {
        MessageBox message = Instantiate(_messageBoxPrefab, _canvas.transform, false);
        message.Show(_textImage);
        return message;
    }
}
