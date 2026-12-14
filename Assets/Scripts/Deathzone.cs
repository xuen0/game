using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class Deathzone : MonoBehaviour
{
    private GameObject characterEntered = null;
    private bool killingMode = false;
    public AudioClip wrongSound;
    private AudioSource audioSource;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        killingMode = false;
        characterEntered = null;
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (killingMode)
        {
            if (characterEntered.transform.eulerAngles.z >= 45)
            {
                killingMode = false;
                PauseController.SetPause(false);
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            characterEntered.transform.Rotate(50* Vector3.forward * Time.unscaledDeltaTime, Space.Self );
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("death");
        characterEntered = other.gameObject;
        killingMode = true;
        PauseController.SetPause(true);
        audioSource.clip = wrongSound;
        audioSource.Play();
    }
}
