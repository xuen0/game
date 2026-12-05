using System;
using UnityEngine;
[RequireComponent(typeof(AudioSource))]

public class LevelTwoController : MonoBehaviour
{
    public AudioClip DoReMiSOUND;
    public string particleTag = "Level2Light";




    [System.Serializable] //show that custom class inside the Inspector
    public class LanternConnections
    {
        public Lantern lantern;              // The main lantern (e.g., Lantern 1)
        public Lantern[] connectedLanterns;  // The 2 lanterns linked to it (e.g., Lantern 3 & 4)
        public bool lastState;

    }

    // Pass 0 for Lantern 1, 1 for Lantern 2 and other.
    public LanternConnections[] puzzleLanterns = new LanternConnections[5]; //Set have how many item
    private bool isPuzzleSolved = false;


    void playCompleteSound()
    {
        AudioSource audio = GetComponent<AudioSource>();
        audio.clip = DoReMiSOUND;
        audio.Play();
    }

    void CheckAllLanternsLit()
    {
        for (int i = 0; i < puzzleLanterns.Length; i++)
        {
            if (puzzleLanterns[i].lantern == null || !puzzleLanterns[i].lantern.isLightOn)
            {
                return;
            }
        }

        isPuzzleSolved = true;
        Debug.Log("Puzzle Solved! All 5 lanterns are lit.");
        playCompleteSound();   //Sound

        GameObject doorOpen = GameObject.Find("MainDoorOpen");
        doorOpen.GetComponent<Animator>().SetBool("Complete", true);

        GameObject rabbitMove = GameObject.Find("RabbitPrefab");
        rabbitMove.GetComponent<Animator>().SetBool("Complete", true);

        GameObject rabbitMovement = GameObject.Find("RabbitMover");
        rabbitMovement.GetComponent<Animator>().SetBool("Complete", true);

        //Particle Rianbow
        GameObject[] particleObjects = GameObject.FindGameObjectsWithTag(particleTag);
        foreach (GameObject obj in particleObjects)
        {
            ParticleSystem particleSystemLight = obj.GetComponent<ParticleSystem>();
            if (particleSystemLight != null)
            {
                particleSystemLight.Play();
            }
        }
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Find the element in array and remember
        for (int i = 0; i < puzzleLanterns.Length; i++)
        {
            if (puzzleLanterns[i].lantern != null)
            {
                puzzleLanterns[i].lastState = puzzleLanterns[i].lantern.isLightOn;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isPuzzleSolved) return;

        // Watch for any lantern changing its isLightOn state (via On/Off button or E key)
        for (int i = 0; i < puzzleLanterns.Length; i++)
        {
            Lantern current = puzzleLanterns[i].lantern;
            if (current != null && current.isLightOn != puzzleLanterns[i].lastState)
            {
                puzzleLanterns[i].lastState = current.isLightOn;

                // Flip its 2 connected lanterns
                foreach (Lantern linkedLantern in puzzleLanterns[i].connectedLanterns)
                {
                    if (linkedLantern != null)
                    {
                        linkedLantern.SetLight(!linkedLantern.isLightOn);
                    }
                }

                // Sync all recorded states so connected lanterns don't trigger another chain reaction
                for (int j = 0; j < puzzleLanterns.Length; j++)
                {
                    if (puzzleLanterns[j].lantern != null)
                    {
                        puzzleLanterns[j].lastState = puzzleLanterns[j].lantern.isLightOn;
                    }
                }

                CheckAllLanternsLit();
                break;
            }

        }
    }



}
