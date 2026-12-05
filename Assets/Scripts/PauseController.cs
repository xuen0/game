using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseController : MonoBehaviour
{
    public GameObject pauseMenu;
    public static bool isGamePaused = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (InputSystem.actions.FindAction("Menu").WasPerformedThisFrame())
        {
            pauseMenu.GetComponent<PauseMenuController>().SetPauseMenuActive(!isGamePaused);

        }
    }
    public static void SetPause(bool pause)
    {
        isGamePaused = pause;
        Time.timeScale = isGamePaused ? 0 : 1;
    }
}
