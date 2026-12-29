using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public abstract class ToolkitController : MonoBehaviour
{
    private PanelRenderer _renderer;
    private int _handledVersion = int.MinValue;
    private static Font _font;
    private static Sprite _floralBackground;

    protected VisualElement Root { get; private set; }
    public VisualElement RootElement => Root;

    protected virtual void Awake()
    {
        _renderer = GetComponent<PanelRenderer>();
    }

    protected virtual void OnEnable()
    {
        if (_renderer == null)
            _renderer = GetComponent<PanelRenderer>();

        _renderer.RegisterUIReloadCallback(OnUIReloaded);
        Localization.Changed += OnLanguageChanged;
    }

    protected virtual void OnDisable()
    {
        Localization.Changed -= OnLanguageChanged;
        if (_renderer != null)
            _renderer.UnregisterUIReloadCallback(OnUIReloaded);
    }

    protected abstract void Bind(VisualElement root);

    protected abstract void RefreshTexts();

    private void OnUIReloaded(PanelRenderer renderer, VisualElement root, int version)
    {
        if (root == null || root.childCount == 0 || (version == _handledVersion && Root != null))
            return;

        _handledVersion = version;
        Root = root;
        if (_font == null)
            _font = Resources.Load<Font>("Fonts/Roboto-Bold");
        if (_font != null)
            root.style.unityFont = _font;
        else
            Debug.LogError("UI font 'Fonts/Roboto-Bold' was not found in Resources.", this);

        VisualElement screen = FindFullScreenRoot(root);
        if (screen != null)
            ApplyFloralBackground(screen);

        Bind(root);
        RefreshTexts();
    }

    private void OnLanguageChanged()
    {
        if (Root != null)
            RefreshTexts();
    }

    protected T Find<T>(string name) where T : VisualElement
    {
        T element = Root.Q<T>(name);
        if (element == null)
            throw new MissingReferenceException($"UI element '{name}' of type {typeof(T).Name} was not found in {name}.");

        return element;
    }

    private static VisualElement FindFullScreenRoot(VisualElement root)
    {
        return root.Q("main-menu") ?? root.Q("setup-screen") ?? root.Q("training-screen");
    }

    private static void ApplyFloralBackground(VisualElement screen)
    {
        if (_floralBackground == null)
        {
            Sprite[] sprites = Resources.LoadAll<Sprite>("Textures/BackgroundMenu");
            if (sprites.Length > 0)
                _floralBackground = sprites[0];
        }

        if (_floralBackground == null)
        {
            Debug.LogError("UI background 'Textures/BackgroundMenu' was not found in Resources.");
            return;
        }

        screen.style.backgroundImage = new StyleBackground(_floralBackground);
    }
}
