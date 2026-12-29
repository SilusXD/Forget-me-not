using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class SceneNavigator : MonoBehaviour
{
    private const string MainMenuScene = "MainMenu";
    private const string ParamsSelectionScene = "ParamsSelection";
    private const string TrainingScene = "Training";
    private const string GameScene = "Game";

    public int QuitRequestCount { get; private set; }

    public void OpenParamsSelection()
    {
        Load(ParamsSelectionScene);
    }

    public void OpenTraining()
    {
        Load(TrainingScene);
    }

    public void OpenGame()
    {
        Load(GameScene);
    }

    public void OpenMainMenu()
    {
        Load(MainMenuScene);
    }

    public void RestartGame()
    {
        Load(SceneManager.GetActiveScene().name);
    }

    public void Quit()
    {
        QuitRequestCount++;
        Application.Quit();
    }

    private static void Load(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
