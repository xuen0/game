using UnityEngine;

public interface IActivatable
{
    public bool CanActivate();
        
    public void Activate();

    public void Deactivate();
}
