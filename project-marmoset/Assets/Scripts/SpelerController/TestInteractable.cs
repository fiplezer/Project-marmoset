using UnityEngine;

public class TestInteractable : MonoBehaviour, IInteractable
{
    public void Interact(int spelerID)
    {
        Debug.Log("test");
    }
}
