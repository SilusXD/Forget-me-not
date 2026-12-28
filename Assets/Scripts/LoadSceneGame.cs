using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneGame : MonoBehaviour
{
    public void Load()
    {
        SceneManager.LoadScene("Game");
    }
}
