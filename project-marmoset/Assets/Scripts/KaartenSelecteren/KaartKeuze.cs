using UnityEngine;

public class KaartKeuze : MonoBehaviour
{
    public GameObject[] Kaarten;
    void Start()
    {
        //get player hand, fill hand with random cards, let player pick a card, add said card to pool
    }

    void Update()
    {
        if (Kaarten.Length >= SpelerManager.Instance.currentPlayers)
        {
            //select 
        }
    }
}
