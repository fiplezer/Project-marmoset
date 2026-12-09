using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Kaart : MonoBehaviour, IInteractable
{
    public KaartenData Data;
    private bool picked = false;
    public bool IsPooled = false;
    private GameObject[] kaarten;
    public int ID;
    public Sprite FrontImage;
    public Sprite BackImage;
    public int timesChosen = 0;
    public bool PuntenKaart;
    public int Points;

    private Image cardImage;

    private void Start()
    {
        cardImage = GetComponent<Image>();
    }


    public void Interact(int spelerID)
    {
        // && playerinput.playerindex == spelerhanden[i]

        // if (!picked && SpelerID == spelerhanden[i])


        if (!picked && ID == spelerID)
        {
            kaarten = new GameObject[transform.parent.childCount];

            for (int i = 0; i < transform.parent.childCount; i++)
            {
                kaarten[i] = transform.parent.GetChild(i).gameObject;
            }

            //change card sprite to backside, add card to pool

            //get cards from parent that arent this one
            foreach (GameObject kaart in kaarten)
            {
                if (kaart != this.gameObject)
                {
                    Destroy(kaart);
                }
            }
            transform.parent.parent.GetComponent<KaartKeuze>().CheckSelected(this.gameObject);
            picked = true;
        }
        else if (IsPooled)
        {
            //spelers mogen een kaart kiezen, ze mogen dezelfde kaart kiezen als iemand anders
            //check welke kaarten gekozen zijn, als het een punten kaart is, geef punten, ga dan door
            //als het een minigame kaart is, check welke kaart het vaakste gekozen is, laad die minigame
            //als er meerdere minigame kaarten hetzelfde aantal keuzes hebben, kies een random

            //selected card is saved to selectiesysteem

            transform.parent.parent.GetComponent<KaartKeuze>().PoolSelected(this.gameObject);
            SpelerManager.Instance.Players[spelerID].GetComponent<SpelerController>().InteractToggle = false;




            Debug.Log($"Interactor:  {spelerID}");
        }
    }

    public void FlipCard()
    {
        if (transform.GetComponent<Image>().sprite == FrontImage)
        {
            Debug.Log("Flip to back");
            cardImage.sprite = BackImage;
        }
        else
        {
            Debug.Log("Flip to front");
            cardImage.sprite = FrontImage;
        }
    }

    public void LoadScene()
    {
        if (string.IsNullOrWhiteSpace(Data.SceneLink))
        {
            Debug.LogError("Add Scene in SceneLink of Data ScriptableObject");
            return;
        }

        Debug.Log($"Loading Scene: {Data.SceneLink}");
        SceneManager.LoadScene(Data.SceneLink);
    }

    public void GiveOrTakePoints()
    {

    }
}
