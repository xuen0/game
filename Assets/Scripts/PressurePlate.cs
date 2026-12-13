using System;
using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    [SerializeField] GameObject objectConnected;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    //private void OnTriggerEnter(Collider other)
    //{
    //    Debug.Log("stepped on");
    //    objectConnected.GetComponent<IActivatable>().Activate();
    //}
    private void OnTriggerStay(Collider other)
    {
        objectConnected.GetComponent<IActivatable>().Activate();

    }
    private void OnTriggerExit(Collider other)
    {
        objectConnected.GetComponent<IActivatable>().Deactivate();

    }
}
