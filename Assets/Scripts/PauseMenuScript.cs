using UnityEngine;
using UnityEngine.SceneManagement;

#if ENABLE_INPUT_SYSTEM //no sabía sobre esto
using UnityEngine.InputSystem;
#endif

public class PauseMenuScript : MonoBehaviour
{
    [Header("Pause UI")]
    [SerializeField] private GameObject pausePanel;

    private bool isPaused = false;

    void Start()
    {
        //if (pausePanel != null)
        //    pausePanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
        if (pausePanel == null)
        {
            Debug.LogError("PauseMenuScript: PausePanel no asignado.");
            return;
        }
        pausePanel.SetActive(false);
        //Debug.Log("PauseMenuScript inicializado correctamente.");                
    }
    void Update()
    {
        if (EscapePressed())
        {
            Debug.Log("Escape detectado.");

            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }
    private bool EscapePressed()
    {
        bool pressed = false;

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            pressed = true;
        }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            pressed = true;
        }
#endif

        return pressed;
    }

    public void PauseGame()
    {
        if (pausePanel == null)
        {
            Debug.LogError("No se puede pausar: PausePanel es null nulo");
            return;
        }

        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
        Debug.Log("Juego pausado");
    }
    public void ResumeGame()
    {
        if (pausePanel == null)
        {
            Debug.LogError("No se puede reanudar: PausePanel es null.");
            return;
        }

        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
        Debug.Log("Juego reanudado.");
    }
    public void ReturnToMainMenu() //huh, Thank you LoadScene
    {
        Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadScene("MainMenu");
    }
}