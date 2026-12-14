using System;
using System.Collections;
using UnityEngine;

public class Level3Controller : MonoBehaviour
{
    [SerializeField] private GameObject[] lanternList;
    [SerializeField] private GameObject movingWall;
    [SerializeField] private GameObject rabbitBlocker;
    private MovingWall movingWallScript;
    private Lantern[] lanterns = new Lantern[4];
    private bool win = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Lantern.playerSequenceStatic = 0;
        for (int i = 0; i < 3; i++)
        {
            lanterns[i] = lanternList[i].GetComponent<Lantern>();
        }
        movingWallScript = movingWall.GetComponent<MovingWall>();
    }

    // Update is called once per frame
    void Update()
    {
        if (lanterns[2].isLightOn)
        {
            if(lanterns[2].playerSequence - lanterns[1].playerSequence == 1 && movingWallScript.wallIsDown)
            {
                rabbitBlocker.SetActive(true);
            }
        }
        if (lanterns[0].isLightOn)
        {
            if (lanterns[0].playerSequence - lanterns[2].playerSequence == 1)
            {
                rabbitBlocker.SetActive(false);
            }
        }
        foreach (Lantern lantern in lanterns)
        {
            if (!lantern.isLightOn) return;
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
