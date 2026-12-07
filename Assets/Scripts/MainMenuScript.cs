using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    public string gameSceneName = "Level1";

    public void StartGame()
    {
        Time.timeScale = 1f;//mantiene el tiempo, ...hace algo en el menu?
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Cerrando juego...");
    }
}