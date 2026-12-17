using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class SpelerSelectie : MonoBehaviour, IInteractable
{
    public SpelerData SpelerData;
    public Sprite DefaultIcon;

    public void Interact(int spelerID)
    {
        List<PlayerInput> PlayerList = new List<PlayerInput>();
        PlayerList = SpelerManager.Instance.Players;

        //set player sprite to icon
        for (int i = 0; i < PlayerList.Count; i++)
        {
            for (int j = 0; j < PlayerList.Count; j++)
            {
                if (PlayerList[i].playerIndex == spelerID && PlayerList[j].playerIndex != spelerID) //check everyother player besides the interactor
                {
                    if (PlayerList[j].GetComponent<SpriteRenderer>().sprite != SpelerData.Icon)
                    {
                        PlayerList[i].GetComponent<SpelerController>().spelerData = SpelerData;
                        PlayerList[i].GetComponent<SpriteRenderer>().sprite = SpelerData.Finger;

                        //check if all players have an icon, if true, go to card select scene
                        for (int k = 0; k < PlayerList.Count; k++)
                        {
                            if (PlayerList[k].GetComponent<SpriteRenderer>().sprite == DefaultIcon)
                            {
                                return;
                            }
                        }
                        Debug.Log("Load Scene");
                        SceneManager.LoadScene("KaartenSelecteren");

                        return;
                    }

                    Debug.Log("other player already has this icon");
                    return;
                }
            }
        }
    }
}
