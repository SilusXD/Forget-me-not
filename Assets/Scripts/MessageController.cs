using UnityEngine;

public class MessageController : MonoBehaviour
{
    [SerializeField] private MessageBox _messageBoxPrefab;
    [SerializeField] private Sprite _textImage;
    [SerializeField] private Canvas _canvas;

    private GameVariables _variables;
    private CardCollector _cardCollector;

    private void Awake()
    {
        _variables = FindFirstObjectByType<GameVariables>();
        _cardCollector = FindFirstObjectByType<CardCollector>();
    }

    public void ShowMessageShuffle()
    {
        _cardCollector.HideCards();

        var messageBox = Instantiate(_messageBoxPrefab);
        messageBox.transform.SetParent(_canvas.transform, false);
        messageBox.ShowMessage(_textImage);
        messageBox.Invoke(nameof(messageBox.HideMessage), 3.0f);

        _cardCollector.Invoke(nameof(_cardCollector.ShowCards), 3.0f);
    }
}
