using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartGameScene : MonoBehaviour
{
    public void Restart()
    {
        if (Time.timeScale < 1.0f)
        {
            Time.timeScale = 1.0f;
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
