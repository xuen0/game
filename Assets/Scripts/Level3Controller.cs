using System;
using System.Collections;
using UnityEngine;

public class Level3Controller : MonoBehaviour
{
    [SerializeField] private GameObject lastLantern;
    [SerializeField] private GameObject firstLantern;
    [SerializeField] private GameObject movingWall;
    [SerializeField] private GameObject rabbitBlocker;
    private Lantern lastLanternScript;
    private Lantern firstLanternScript;
    private MovingWall movingWallScript;
    private GameObject[] lanternList;
    private bool win = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Lantern.playerSequenceStatic = 0;
        lastLanternScript = lastLantern.GetComponent<Lantern>();
        firstLanternScript = firstLantern.GetComponent<Lantern>();
        movingWallScript = movingWall.GetComponent<MovingWall>();
        lanternList = GameObject.FindGameObjectsWithTag("Lantern");
    }

    // Update is called once per frame
    void Update()
    {
        if (lastLantern.GetComponent<Lantern>().isLightOn)
        {
            if(lastLanternScript.playerSequence - firstLanternScript.playerSequence == 1 && movingWallScript.wallIsDown)
            {
                rabbitBlocker.SetActive(true);
            }
        }
        int i = 0;
        foreach(GameObject lantern in lanternList)
        {
            Debug.Log("Lantern" + (i+=1 )+ " is " + lantern.GetComponent<Lantern>().isLightOn);
            if (!lantern.GetComponent<Lantern>().isLightOn) return;
        }
        StartCoroutine(CheckWinCondition());

    }

    IEnumerator CheckWinCondition()
    {
        yield return new WaitForSeconds(3);
        Debug.Log("win");
        movingWallScript.Activate();
        GameObject.Find("DoorControl").GetComponent<Animator>().SetBool("DoorOpen", true);
        GameObject.FindWithTag("Rabbit").GetComponent<RabbitMovement>().AddToMoveQueue(GameObject.FindWithTag("Door"));
        StartCoroutine(DestroyRabbit());
    }

    IEnumerator DestroyRabbit()
    {
        yield return new WaitForSeconds(5);
        Destroy(GameObject.FindWithTag("Rabbit"));
    }
}
