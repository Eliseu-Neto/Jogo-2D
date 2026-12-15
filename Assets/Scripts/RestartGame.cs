using UnityEngine;

public class RestartGame : MonoBehaviour
{
    public void LoadScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Projeto21");
        Time.timeScale = 1; //e la vamos nós
        
    }
}
