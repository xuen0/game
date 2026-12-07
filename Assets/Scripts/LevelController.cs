using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class LevelController : MonoBehaviour
{
    private GameObject[] lanterns;
    private bool pass;
    //GameObject lantern;
    public bool shouldRabbitMove = true;


    void Awake()
    {
        Lantern.playerSequenceStatic = 0;
    }


    IEnumerator Wait()
    {
        yield return new WaitForSeconds(1);
    }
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
                if(lanternScript.playerSequence != lanternScript.lanternSequence)
                {
                    pass = false;
                    Debug.Log("LOSERRRRR");
                    Lantern.playerSequenceStatic = 0;
                    break;
                }
                else
                {
                    GameObject door = GameObject.FindWithTag("Door");
                    Debug.Log("PASSSSSSS");
                    pass = true;
                    if (shouldRabbitMove) GameObject.FindWithTag("Rabbit").GetComponent<RabbitMovement>().AddToMoveQueue(door);
                    if(GameObject.FindWithTag("Rabbit").GetComponent<RabbitMovement>().isWaiting == true) 
                        GameObject.Find("DoorControl").GetComponent<Animator>().SetBool("DoorOpen",true);
                }
            }
            Lantern.playerSequenceStatic = 0;
            if(pass == false)
            {
                foreach (GameObject lantern in lanterns)
                {
                    Lantern lanternScript = lantern.GetComponent<Lantern>();
                    lanternScript.SetLight(false);
                }
            }
        }
    }
}
