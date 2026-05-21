using Unity.VisualScripting;
using UnityEngine;

public class TestFireBtn : MonoBehaviour, IInteractable
{
    public FireHireManager fireHireManager;
    public void OnInteract()
    {
        fireHireManager.FireEmployee(fireHireManager.returnEmployees()[0]);
    }
    public void OnHighlight()
    {

    }

    public void OnUnHighlight()
    {

    }
}
