using UnityEngine;

public class BeerGeraakt : MonoBehaviour, IInteractable
{

    public void Interact()
    {
        Destroy(gameObject);
    }
}
