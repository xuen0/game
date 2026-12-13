using System;
using System.Collections;
using System.Text.Json.Serialization;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
[RequireComponent(typeof(AudioSource))]

public class LevelController : MonoBehaviour
{
    private GameObject[] lanterns;
    [SerializeField] private GameObject camera;
    private bool pass;
    //GameObject lantern;
    public bool shouldRabbitMove = true;

    public AudioClip correctSound;
    public AudioClip incorrectSound;

    public ParticleSystem doorMagic;
    public ParticleSystem doorMagic2;

    void Awake()
    {
        Lantern.playerSequenceStatic = 0;
    }
    IEnumerator offCameraWait()
    {
        yield return new WaitForSeconds(3);
        camera.SetActive(false);
    }
    IEnumerator activeCamera()
    {
        yield return new WaitForSeconds(1);
        camera.SetActive(true);
    }

    void playIncorrectSound()
    {
        AudioSource audio = GetComponent<AudioSource>();
        audio.clip = incorrectSound;
        audio.Play();
    }

    void playCorrectSound()
    {
        AudioSource audio = GetComponent<AudioSource>();
        audio.clip = correctSound ;
        audio.Play();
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
            if(pass == false)
            {
                playIncorrectSound();
                foreach (GameObject lantern in lanterns)
                {
                    Lantern lanternScript = lantern.GetComponent<Lantern>();
                    lanternScript.SetLight(false);
                }
            }
            else
            {
                GameObject exit = GameObject.FindWithTag("StandPoint");
                if (shouldRabbitMove) GameObject.FindWithTag("Rabbit").GetComponent<RabbitMovement>().AddToMoveQueue(exit);
                playCorrectSound();
                foreach (GameObject lantern in lanterns)
                {
                    GameObject sparkOn = lantern.transform.Find("spark").gameObject;
                    sparkOn.SetActive(true);
                }
                StartCoroutine(activeCamera());
                doorMagic.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                doorMagic2.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                GameObject.Find("DoorControl").GetComponent<Animator>().SetBool("DoorOpen", true);
                StartCoroutine(offCameraWait());
            }
        }
    }
}
