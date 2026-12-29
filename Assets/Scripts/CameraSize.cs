using UnityEngine;

public class CameraSize : MonoBehaviour
{
    private const float TargetSizeX = 720.0f;
    private const float TargetSizeY = 1280.0f;
    private const float HalfSize = 200.0f;

    private Camera _camera;
    private int _lastScreenWidth;
    private int _lastScreenHeight;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
        ApplyScreenSize();
    }

    private void Update()
    {
        if (Screen.width != _lastScreenWidth || Screen.height != _lastScreenHeight)
            ApplyScreenSize();
    }

    private void ApplyScreenSize()
    {
        _lastScreenWidth = Screen.width;
        _lastScreenHeight = Screen.height;

        if (_camera == null || Screen.width <= 0 || Screen.height <= 0)
            return;

        float screenRatio = (float)Screen.width / Screen.height;
        float targetRatio = TargetSizeX / TargetSizeY;
        float differentSize = screenRatio >= targetRatio ? 1.0f : targetRatio / screenRatio;

        _camera.orthographicSize = TargetSizeX / HalfSize * differentSize;
    }
}
