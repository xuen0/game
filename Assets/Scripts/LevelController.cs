using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class LevelController : MonoBehaviour
{
    private GameObject[] lanterns;
    private bool pass;
    //GameObject lantern;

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
                    Debug.Log("PASSSSSSS");
                    pass = true;
                }
            }
            Lantern.playerSequenceStatic = 0;
            if(pass = true)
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
