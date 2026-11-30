using UnityEngine;
using UnityEngine.InputSystem;

public class PauseController : MonoBehaviour
{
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
            SetPause(!isGamePaused);

        }
        Debug.Log("game is paused: " + isGamePaused);
    }
    public static void SetPause(bool pause)
    {
        isGamePaused = pause;
    }
}
