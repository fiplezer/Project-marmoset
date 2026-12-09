using UnityEngine;
using UnityEngine.SceneManagement;

public class Kaart : MonoBehaviour, IInteractable
{
    public KaartenData Data;
    private bool picked = false;
    public bool IsPooled = false;
    private GameObject[] kaarten;

    public void Interact()
    {
        if (!picked)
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
            transform.parent.parent.GetComponent<SelectieSysteem>().CheckSelected(this.gameObject);
            picked = true;
        }
        else if (IsPooled)
        {
            //als alle kaarten in pool zitten, laat spelers selecteren
        }
    }

    public void LoadScene()
    {
        SceneManager.LoadScene(Data.SceneLink);
    }
}
