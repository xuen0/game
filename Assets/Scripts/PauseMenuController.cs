using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    public GameObject currentMenu = null;
    public GameObject pausePanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void SetPauseMenuActive(bool active)
    {
        PauseController.SetPause(active);
        ChangeMenu(pausePanel);
        gameObject.SetActive(active);
        currentMenu.SetActive(active);
    }
    public void ChangeMenu(GameObject menu)
    {
        currentMenu.SetActive(false);
        currentMenu = menu;
        currentMenu.SetActive(true);
    }
    public void ReturnToMainMenu()
    {
        currentMenu = null;
        PauseController.SetPause(false);
        SceneManager.LoadScene("Main Menu");
    }
    public void Quit()
    {
        PauseController.SetPause(false);
        Application.Quit();
    }
}
