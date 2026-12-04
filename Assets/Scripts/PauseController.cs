using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseController : MonoBehaviour
{
    public GameObject pauseMenuPanel;
    public static bool isGamePaused = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (InputSystem.actions.FindAction("Pause").WasPerformedThisFrame())
        {
            pauseMenuPanel.GetComponent<PauseMenuController>().SetMenuActive(!pauseMenuPanel.activeSelf);

        }
    }
    public static void SetPause(bool pause)
    {
        isGamePaused = pause;
        Time.timeScale = isGamePaused ? 0 : 1;
    }
}
