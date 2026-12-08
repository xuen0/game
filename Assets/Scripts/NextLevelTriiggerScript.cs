using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

public class NextLevelTriiggerScript : MonoBehaviour
{
    public string nextSceneName = "Level 1";

    private bool hasTriggered = false;

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(6);
        SceneManager.LoadScene(nextSceneName);
    }


    private void OnTriggerEnter(Collider touch)
    {
        if (!hasTriggered && touch.CompareTag("Player"))
        {
            hasTriggered = true;
            StartCoroutine(Wait());
            GameObject myLoading = GameObject.Find("Loading");
            myLoading.GetComponent<Animator>().SetBool("IsPressed", true);

        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
