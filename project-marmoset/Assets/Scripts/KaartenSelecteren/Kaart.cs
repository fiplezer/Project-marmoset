using UnityEngine;
using UnityEngine.SceneManagement;

public class Kaart : MonoBehaviour, IInteractable
{
    public KaartenData Data;

    public void Interact()
    {
        SceneManager.LoadScene(Data.SceneLink);
    }
}
