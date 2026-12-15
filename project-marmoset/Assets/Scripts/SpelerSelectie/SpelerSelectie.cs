using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using Unity.VisualScripting;

public class SpelerSelectie : MonoBehaviour, IInteractable
{
    public SpelerData SpelerData;
    public void Interact(int spelerID)
    {
        //set interacting player to spelerdata
        foreach (PlayerInput player in SpelerManager.Instance.Players)
        {
            if (player.playerIndex == spelerID)
            {
                player.GetComponent<Image>().sprite = SpelerData.Icon;
            }
        }
    }
}
