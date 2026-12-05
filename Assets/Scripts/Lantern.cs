using UnityEditor;
using UnityEngine;

public class Lantern : MonoBehaviour, IInteractable
{
    public GameObject lightOn;
    public GameObject promptUI;
    public bool isLightOn = false;
    public bool shouldRabbitMove = true;

    public int lanternSequence;
    public static int playerSequenceStatic = 0;
    public int playerSequence = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetLight(isLightOn);
    }

    // Update is called once per frame
    void Update()
    {
       
    }


    // Pass in true to turn on light, pass in false to turn off light
    public void SetLight(bool on)
    {
        Material material = GetComponent<MeshRenderer>().material;

        Animator anim = GetComponent<Animator>();
        if (on)
        {
            material.EnableKeyword("_EMISSION");
            isLightOn = true;

            if (anim != null)
            {
                anim.SetBool("LightOn", true);
            }
           

            if (shouldRabbitMove) GameObject.FindWithTag("Rabbit").GetComponent<RabbitMovement>().AddToMoveQueue(gameObject);
            playerSequenceStatic++;
            playerSequence = playerSequenceStatic;
        }
        else
        {
            material.DisableKeyword("_EMISSION");
            isLightOn = false;

            if (anim != null)
            {
                anim.SetBool("LightOn", false);
            }
        }


    }

    public bool CanInteract()
    {
        return !isLightOn;
    }

    public void Interact()
    {
        SetLight(true);
    }
}








// Custom Editor for the Inspector for testing before player interaction implementation
[CustomEditor(typeof(Lantern))]
public class LanternEditor : Editor
{
    override public void OnInspectorGUI()
    {
        Lantern lantern = (Lantern)target;
        if (GUILayout.Button("On/Off"))
        {
            lantern.SetLight(!lantern.isLightOn);
        }
        DrawDefaultInspector();
    }
}