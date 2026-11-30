using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitGame : MonoBehaviour
{
    public void Return()
    {
        Time.timeScale = 1.0f;

        SceneManager.LoadScene("MainMenu");
    }
}
