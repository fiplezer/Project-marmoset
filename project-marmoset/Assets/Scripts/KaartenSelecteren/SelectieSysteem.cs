using UnityEngine;

public class SelectieSysteem : MonoBehaviour
{
    public GameObject[] SpelerHanden;
    public GameObject[] Kaarten;
    public GameObject KaartenPool;
    private int handSize = 4;
    void Start()
    {
        //get player hands, fill hands with random cards, let players pick a card from their hand, add said card to pool, let players select 1 card each

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void FillHands()
    {
        foreach(GameObject hand in SpelerHanden)
        {

        }
    }
}
