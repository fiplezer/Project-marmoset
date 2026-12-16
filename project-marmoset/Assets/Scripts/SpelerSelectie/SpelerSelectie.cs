using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SpelerSelectie : MonoBehaviour, IInteractable
{
    public SpelerData SpelerData;
    public Sprite DefaultIcon;

    public void Interact(int spelerID)
    {
        //set player sprite to icon
        for (int i = 0; i < SpelerManager.Instance.Players.Count; i++)
        {
            for (int j = 0; j < SpelerManager.Instance.Players.Count; j++)
            {
                if (SpelerManager.Instance.Players[i].playerIndex == spelerID && SpelerManager.Instance.Players[j].playerIndex != spelerID) //check everyother player besides the interactor
                {
                    Debug.Log(SpelerManager.Instance.Players[j].playerIndex);
                    Debug.Log(spelerID);
                    Debug.Log(SpelerManager.Instance.Players[j].GetComponent<SpriteRenderer>().sprite);
                    Debug.Log(SpelerData.Icon);
                    if (SpelerManager.Instance.Players[j].GetComponent<SpriteRenderer>().sprite != SpelerData.Icon)
                    {
                        SpelerManager.Instance.Players[i].GetComponent<SpriteRenderer>().sprite = SpelerData.Icon;

                        //check if all players have an icon, if true, go to card select scene
                        for (int k = 0; k < SpelerManager.Instance.Players.Count; k++)
                        {
                            if (SpelerManager.Instance.Players[k].GetComponent<SpriteRenderer>().sprite == DefaultIcon)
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
