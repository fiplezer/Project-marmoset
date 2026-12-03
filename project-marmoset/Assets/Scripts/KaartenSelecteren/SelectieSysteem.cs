using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

public class SelectieSysteem : MonoBehaviour
{
    public GameObject[] SpelerHanden;
    public int[] HandIndex;
    public GameObject[] Kaarten;
    public GameObject KaartenPool;
    public List<GameObject> kaartenPoolInhoud = new List<GameObject>();

    private int handSize = 3;
    void Start()
    {
        //spawn players hands depending on the currentplayer amount, add them to spelerhanden
        //get player hands, fill hands with random cards, let players pick a card from their hand, add said card to pool, let players select 1 card each
        //SpawnHands();
        //FillHands();
        StartCoroutine(waitForSeconds());
    }

    private IEnumerator waitForSeconds()
    {
        yield return new WaitForSeconds(10f);
        FillHands();
    }

    public void FillHands()
    {
        //Vul alleen maar de hoeveelheid handen gelijk aan de hoeveelheid spelers
        for (int i = 0; i < SpelerManager.Instance.currentPlayers; i++)
        {
            for (int j = 0; j < handSize; j++)
            {
                //instantia random card as child of hand
                int randomKaart = Random.Range(0, Kaarten.Length);
                Instantiate(Kaarten[randomKaart], transform.position, Quaternion.identity, SpelerHanden[i].transform);
            }
        }
    }

    public void CheckSelected(GameObject kaart)
    {
        if (kaartenPoolInhoud.Count != SpelerManager.Instance.currentPlayers)
        {
            //voeg kaart toe aan array maar verander positie nog niet
            kaartenPoolInhoud.Add(kaart);
        }

        if (kaartenPoolInhoud.Count == SpelerManager.Instance.currentPlayers)
        {
            //beweeg kaarten naar pool
            //of flip kaart wanneer ze gekozen worden
            foreach (GameObject kaarten in kaartenPoolInhoud)
            {
                kaarten.transform.SetParent(KaartenPool.transform, false);
                kaarten.GetComponent<Kaart>().IsPooled = true;
                //flip kaarten
            }
        }
    }
}
