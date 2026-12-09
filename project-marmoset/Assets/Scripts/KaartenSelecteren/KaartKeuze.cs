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

    public List<KaartenData> Kaarten = new List<KaartenData>();

    public GameObject[] SpelerHanden;
    public int[] HandIndex;
    public GameObject[] KaartenPrefabs;
    public GameObject KaartenPool;
    //public List<GameObject> kaartenPoolInhoud = new List<GameObject>();
    //public List<int> kaartenPoolKeuzeIndex = new List<int>();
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
        }
    }

    public void PoolSelected(GameObject kaart)
    {
        total = 0;
        for (int i = 0; i < Kaarten.Count; i++)
        {
            if (Kaarten[i].kaart == kaart)
            {
                var kd = Kaarten[i];
                kd.kaartenIndex++;
            }
            total += Kaarten[i].kaartenIndex;
        }

        if (kaart.GetComponent<Kaart>().PuntenKaart == true)
        {
            GiveOrTakePoints(1f, kaart);
        }

        //

        if (total == SpelerManager.Instance.currentPlayers)
        {
            for (int i = 0; i < Kaarten.Count; i++)
            {
                for (int j = i + 1; j < Kaarten.Count; j++)
                {
                    Debug.Log(Kaarten[i]);
                    Kaarten.Sort((a, b) => b.kaartenIndex.CompareTo(a.kaartenIndex));
                    Debug.Log(Kaarten[i]);
                }
            }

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
        foreach (KaartenData kaart in Kaarten)
        {
            kaart.kaart.GetComponent<Kaart>().FlipCard();
        }

        yield return new WaitForSeconds(waitDuration);

        Kaarten[SpelerManager.Instance.currentPlayers - 1].kaart.GetComponent<Kaart>().LoadScene();
    }
}
