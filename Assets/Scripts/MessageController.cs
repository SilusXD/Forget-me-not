using UnityEngine;
using UnityEngine.UIElements;

public sealed class MessageController : ToolkitController
{
    private VisualElement _layer;
    private Label _label;
    private bool _shown;

    protected override void Bind(VisualElement root)
    {
        _layer = Find<VisualElement>("shuffle-message");
        _label = Find<Label>("shuffle-label");
        RenderVisibility();
    }

    public void ShowShuffle()
    {
        _shown = true;
        RenderVisibility();
    }

    public void HideShuffle()
    {
        _shown = false;
        RenderVisibility();
    }

    protected override void RefreshTexts()
    {
        _label.text = Localization.Get(UiText.GameShuffle);
    }

    private void RenderVisibility()
    {
        if (_layer != null)
            _layer.EnableInClassList("is-visible", _shown);
    }
}
