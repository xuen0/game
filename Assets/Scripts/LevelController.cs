using UnityEngine;
using UnityEngine.InputSystem;

public class LevelController : MonoBehaviour
{
    private GameObject[] lanterns;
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

        }
    }
}
