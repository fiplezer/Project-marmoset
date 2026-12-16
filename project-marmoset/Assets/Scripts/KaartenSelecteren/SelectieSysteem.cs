using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR;

public class SelectieSysteem : MonoBehaviour
{
    public GameObject[] SpelerHanden;
    public int[] HandIndex;
    public GameObject[] Kaarten;
    public GameObject KaartenPool;
    public List<GameObject> kaartenPoolInhoud = new List<GameObject>();
    public List<int> kaartenPoolKeuzeIndex = new List<int>();
    private int total;

    private int handSize = 3;
    void Start()
    {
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
                GameObject newCard = Instantiate(Kaarten[randomKaart], transform.position, Quaternion.identity, SpelerHanden[i].transform);
                newCard.GetComponent<Kaart>().ID = i;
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
            foreach (GameObject kaarten in kaartenPoolInhoud)
            {
                kaarten.transform.SetParent(KaartenPool.transform, false);
                kaarten.GetComponent<Kaart>().IsPooled = true;
                kaartenPoolKeuzeIndex.Add(kaarten.GetComponent<Kaart>().timesChosen);

                kaarten.GetComponent<Kaart>().FlipCard();
                //flip kaarten
            }
        }
    }

    public void PoolSelected(GameObject kaart)
    {
        total = 0;
        for (int i = 0; i < kaartenPoolKeuzeIndex.Count; i++)
        {
            if (kaartenPoolInhoud[i] == kaart)
            {
                kaartenPoolKeuzeIndex[i]++;
            }
            total += kaartenPoolKeuzeIndex[i];
        }

        if (kaart.GetComponent<Kaart>().PuntenKaart == true)
        {
            //Debug.Log("we");
            GiveOrTakePoints(1f, kaart);
        }

        //Debug.Log($"total ints: {total}");

        if (total == SpelerManager.Instance.currentPlayers)
        {
            //give/take points

            //Debug.Log($"Int count: {kaartenPoolKeuzeIndex.Count}");
            //Debug.Log($"GameObject count: {kaartenPoolInhoud.Count}");

            for (int i = 0; i < kaartenPoolKeuzeIndex.Count; i++)
            {
                Debug.Log(kaartenPoolKeuzeIndex[i]);
                Debug.Log(kaartenPoolInhoud[i]);

                for (int j = i + 1; j < kaartenPoolKeuzeIndex.Count; j++)
                {
                    if (kaartenPoolKeuzeIndex[i] > kaartenPoolKeuzeIndex[j])
                    {
                        (kaartenPoolKeuzeIndex[i], kaartenPoolKeuzeIndex[j]) = (kaartenPoolKeuzeIndex[j], kaartenPoolKeuzeIndex[i]);

                        (kaartenPoolInhoud[i], kaartenPoolInhoud[j]) = (kaartenPoolInhoud[j], kaartenPoolInhoud[i]);
                    }
                    else if (kaartenPoolKeuzeIndex[i] == kaartenPoolKeuzeIndex[j])
                    {
                        Debug.Log("Tie?");
                    } 
                }

                Debug.Log(kaartenPoolKeuzeIndex[i]);
                Debug.Log(kaartenPoolInhoud[i]);

            }

            //reveal cards
            //change to check for ties
            //if point card is selected, give/take points then remove card from pool?

            StartCoroutine(LoadMiniGame(1f));
        }
    }

    IEnumerator GiveOrTakePoints(float waitDuration, GameObject kaart)
    {
        yield return new WaitForSeconds(waitDuration);

        kaart.GetComponent<Kaart>().FlipCard();
        kaart.GetComponent<BoxCollider2D>().enabled = false;
        //flip card, give points, make uninteractable


    }

    IEnumerator LoadMiniGame(float waitDuration)
    {
        foreach (GameObject kaart in kaartenPoolInhoud)
        {
            kaart.GetComponent<Kaart>().FlipCard();
        }

        yield return new WaitForSeconds(waitDuration);

        kaartenPoolInhoud[SpelerManager.Instance.currentPlayers - 1].GetComponent<Kaart>().LoadScene();

    }
}
