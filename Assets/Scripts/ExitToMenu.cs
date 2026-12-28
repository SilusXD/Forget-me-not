using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitToMenu : MonoBehaviour
{
    public void ToMenu()
    {
        if (Time.timeScale < 1.0f)
        {
            Time.timeScale = 1.0f;
        }
        SceneManager.LoadScene("MainMenu");
    }
}
