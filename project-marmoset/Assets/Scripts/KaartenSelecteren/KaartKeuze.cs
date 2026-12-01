using UnityEngine;

public class KaartKeuze : MonoBehaviour
{
    public GameObject[] Kaarten;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Kaarten.Length >= SpelerManager.Instance.currentPlayers)
        {
            //select 
        }
    }
}
