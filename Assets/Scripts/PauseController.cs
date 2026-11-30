using UnityEngine;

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
        
    }
    public static void SetPause(bool pause)
    {
        isGamePaused = pause;
    }
}
