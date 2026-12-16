using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Kaart : MonoBehaviour, IInteractable
{
    public KaartenData Data;
    private bool picked = false;
    public bool IsPooled = false;
    private GameObject[] kaarten;
    public int ID; //ID van het hand waar de kaarten inzitten (elke kaart in een hand heeft dezelfde ID)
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
        //als deze kaart nog niet mee geinteract is, en de meegekregen spelerID hetzelfde is als de kaart id
        if (!picked && ID == spelerID)
        {
            kaarten = new GameObject[transform.parent.childCount];

            for (int i = 0; i < transform.parent.childCount; i++)
            {
                //get alle kaarten in deze hand
                kaarten[i] = transform.parent.GetChild(i).gameObject;
            }

            foreach (GameObject kaart in kaarten)
            {
                //destroy elke andere kaart in deze hand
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
            //geselecteerde kaart is opgeslagen bij KaartKeuze
            transform.parent.parent.GetComponent<KaartKeuze>().PoolSelected(this.gameObject, spelerID);

            //zorgt ervoor dat de speler maar met 1 kaart mag interacten
            SpelerManager.Instance.Players[spelerID].GetComponent<SpelerController>().InteractToggle = false;

            Debug.Log($"Interactor:  {spelerID}");
        }
    }

    public void FlipCard()
    {
        if (transform.GetComponent<Image>().sprite == FrontImage)
        {
            cardImage.sprite = BackImage;
        }
        else
        {
            cardImage.sprite = FrontImage;
        }
    }

    public void LoadScene()
    {
        //als er geen scene staat in Data.SceneLink
        if (string.IsNullOrWhiteSpace(Data.SceneLink))
        {
            Debug.LogError("Add Scene in SceneLink of Data ScriptableObject");
            return;
        }

        //Laad Scene
        Debug.Log($"Loading Scene: {Data.SceneLink}");

        //Onthoud om wanneer je terug gaat naar kaartselectie scene om de interact toggle weer aan te doen
        SceneManager.LoadScene(Data.SceneLink);
    }

    public void GiveOrTakePoints(int spelerID)
    {
        //do point dingen
        Points = Data.Points;
        Debug.Log($"Point Stuff! {Points}");
        Debug.Log($"Do points stuff to {spelerID}");
    }
}
