using UnityEngine;

public class PauseMenuController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void PauseClicked()
    {
        PauseController.SetPause(true);
        gameObject.SetActive(true);
    }
    public void CloseMenu()
    {
        PauseController.SetPause(false);
        gameObject.SetActive(false);
    }
}
