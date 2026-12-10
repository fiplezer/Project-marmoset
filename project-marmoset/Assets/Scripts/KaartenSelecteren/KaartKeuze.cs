using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR;

public class KaartKeuze : MonoBehaviour
{
    KaartenData kaartenData;
    [System.Serializable] 
    public struct KaartenData
    {
        public int kaartenIndex;
        public GameObject kaart;
    }
    private List<KaartenData> Kaarten = new List<KaartenData>();


    public GameObject[] SpelerHanden;
    public GameObject[] KaartenPrefabs;
    public GameObject KaartenPool;

    private int total;
    private int handSize = 3;


    void Start()
    {
        StartCoroutine(waitForSeconds());
    }

    private IEnumerator waitForSeconds()
    {
        //wait for players to join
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
                //instantiate random card as child of hand
                int randomKaart = Random.Range(0, KaartenPrefabs.Length);
                GameObject newCard = Instantiate(KaartenPrefabs[randomKaart], transform.position, Quaternion.identity, SpelerHanden[i].transform);
                newCard.GetComponent<Kaart>().ID = i;
            }
        }
    }

    public void CheckSelected(GameObject kaart)
    {
        if (Kaarten.Count != SpelerManager.Instance.currentPlayers)
        {
            //voeg kaart toe aan array maar verander positie nog niet
            var kd = new KaartenData();
            kd.kaart = kaart;
            Kaarten.Add(kd);
        }

        if (Kaarten.Count == SpelerManager.Instance.currentPlayers)
        {
            for (int i = 0; i < Kaarten.Count; i++)
            {
                Kaarten[i].kaart.transform.SetParent(KaartenPool.transform, false);
                Kaarten[i].kaart.GetComponent<Kaart>().IsPooled = true;

                var kd = Kaarten[i];
                kd.kaartenIndex = Kaarten[i].kaart.GetComponent<Kaart>().timesChosen;

                Kaarten[i].kaart.GetComponent<Kaart>().FlipCard();
            }

            Transform[] temp = KaartenPool.GetComponentsInChildren<Transform>();

            foreach (Transform kaarten in temp)
            {
                int i = Random.Range(0, temp.Length - 1);
                KaartenPool.transform.GetChild(i).SetSiblingIndex(0);
            }
        }
    }

    public void PoolSelected(GameObject kaart, int spelerID)
    {
        total = 0;
        for (int i = 0; i < Kaarten.Count; i++)
        {
            if (Kaarten[i].kaart == kaart)
            {
                var kd = Kaarten[i];
                kd.kaartenIndex++;
                Kaarten[i] = kd;
            }
            total += Kaarten[i].kaartenIndex;
        }

        if (kaart.GetComponent<Kaart>().PuntenKaart == true)
        {
            StartCoroutine(GiveOrTakePoints(0f, kaart, spelerID));
        }

        if (total == SpelerManager.Instance.currentPlayers)
        {
            for (int i = 0; i < Kaarten.Count; i++)
            {
                for (int j = i + 1; j < Kaarten.Count; j++)
                {
                    Kaarten.Sort((a, b) => b.kaartenIndex.CompareTo(a.kaartenIndex));
                }
            }

            StartCoroutine(LoadMiniGame(1f, spelerID));
        }
    }


    IEnumerator GiveOrTakePoints(float waitDuration, GameObject kaart, int spelerID)
    {
        yield return new WaitForSeconds(waitDuration);

        //flip card, give/take points, make point card uninteractable
        if (kaart.GetComponent<Image>().sprite != kaart.GetComponent<Kaart>().FrontImage)
        {
            kaart.GetComponent<Kaart>().FlipCard();
        }
        kaart.GetComponent<Kaart>().GiveOrTakePoints(spelerID);
        kaart.GetComponent<BoxCollider2D>().enabled = false;
    }

    IEnumerator LoadMiniGame(float waitDuration, int spelerID)
    {
        for (int i = 0; i < Kaarten.Count; i++)
        {
            //flip remaining cards in pool
            if (Kaarten[i].kaart.GetComponent<Image>().sprite != Kaarten[i].kaart.GetComponent<Kaart>().FrontImage)
            {
                Kaarten[i].kaart.GetComponent<Kaart>().FlipCard();
            }
        }

        for (int i = Kaarten.Count - 1; i >= 0; i--)
        {
            if (Kaarten[i].kaart.GetComponent<Kaart>().PuntenKaart)
            {
                //remove point cards from pool
                Kaarten.RemoveAt(i);
            }
        }

        yield return new WaitForSeconds(waitDuration);

        if (Kaarten.Count != 0)
        {
            //if a card remains that isnt a pool card, load the scene from the most picked card
            Debug.Log($"winning card times chosen: {Kaarten[0].kaartenIndex}");
            Debug.Log($"winning card: {Kaarten[0].kaart}");

            Kaarten[0].kaart.GetComponent<Kaart>().LoadScene();
        }
        else
        {
            //empty pool
            Transform[] pool = KaartenPool.GetComponentsInChildren<Transform>();

            for (int i = pool.Length - 1; i >= 0; i--)
            {
                //this makes sure the pool doesnt destroy itself
                if (pool[i] != KaartenPool.transform)
                {
                    //destroy everything in the pool
                    Destroy(pool[i].gameObject);
                }
            }

            for (int i = 0; i < SpelerManager.Instance.currentPlayers; i++)
            {
                //let players interact again
                SpelerManager.Instance.Players[i].GetComponent<SpelerController>().InteractToggle = true;
            }

            //go again
            FillHands();
        }
    }
}
