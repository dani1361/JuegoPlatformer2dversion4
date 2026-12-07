using UnityEngine;
using UnityEngine.SceneManagement;

public class VictorySceneScript : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string levelSceneName = "Level1";
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private void Start()
    {
        Time.timeScale = 1f;//Asegurar que el tiempo esté funcionando
        Debug.Log("¡NIVEL COMPLETADO!");
    }
    public void ReplayLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(levelSceneName);
    }
    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
        Debug.Log("Cerrando juego...");
    }
}