using System;
using System.Collections;
using System.Text.Json.Serialization;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TutorialLevelController : MonoBehaviour
{
    private GameObject[] lanterns;
    private bool pass;
    //GameObject lantern;
    public bool shouldRabbitMove = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lanterns = GameObject.FindGameObjectsWithTag("Lantern");
    }

    // Update is called once per frame
    void Update()
    {
        if (Lantern.playerSequenceStatic == lanterns.Length)
        {
            foreach (GameObject lantern in lanterns)
            {
                Lantern lanternScript = lantern.GetComponent<Lantern>();
                if (lanternScript.isLightOn)
                {
                    pass = true;
                    break;
                }
            }
            Lantern.playerSequenceStatic = 0;
            if(pass)
            {
                Debug.Log("win");
                GameObject.Find("DoorControl").GetComponent<Animator>().SetBool("DoorOpen", true);
                GameObject.FindWithTag("Rabbit").GetComponent<RabbitMovement>().AddToMoveQueue(GameObject.FindWithTag("Door"));
                StartCoroutine(DestroyRabbit());
            }
        }
    }

    IEnumerator DestroyRabbit()
    {
        yield return new WaitForSeconds(6);
        Destroy(GameObject.FindWithTag("Rabbit"));
    }
}
