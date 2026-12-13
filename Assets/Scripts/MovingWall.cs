using System.Collections;
using UnityEngine;

public class MovingWall : MonoBehaviour, IActivatable
{
    private Animator animator;
    private bool isActivated = false;
    public bool wallIsDown = false;
    [SerializeField] private int wallTimeSeconds = 10;
    public void Activate()
    {
        MoveDown();
        Debug.Log("wall activate");
        isActivated = true;
    }

    void MoveDown()
    {
        wallIsDown = true;
        animator.SetBool("moveDown", true);
    }
    void MoveUp()
    {
        animator.SetBool("moveDown", false);
        wallIsDown = false;
    }
    IEnumerator WaitForTimer()
    {
        yield return new WaitForSeconds(wallTimeSeconds);
        if(!isActivated) MoveUp();
        
    }
    public bool CanActivate()
    {
        return true;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void Deactivate()
    {
        StartCoroutine(WaitForTimer());
        isActivated = false;
    }
}
