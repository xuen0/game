using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class PauseMenuController : MonoBehaviour
{
    public GameObject currentMenu;
    public GameObject pausePanel;
    private AudioSource clickSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        clickSound = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
    }
    public void SetPauseMenuActive(bool active)
    {
        gameObject.SetActive(active);
        clickSound.Play();
        PauseController.SetPause(active);
        ChangeMenu(pausePanel);
        currentMenu.SetActive(active);
    }
    public void ChangeMenu(GameObject menu)
    {
        clickSound.Play();
        currentMenu.SetActive(false);
        currentMenu = menu;
        currentMenu.SetActive(true);
    }
    public void ReturnToMainMenu()
    {
        clickSound.Play();
        currentMenu = null;
        PauseController.SetPause(false);
        SceneManager.LoadScene("Main Menu");
    }
    public void Quit()
    {
        clickSound.Play();
        PauseController.SetPause(false);
        Application.Quit();
    }
}
