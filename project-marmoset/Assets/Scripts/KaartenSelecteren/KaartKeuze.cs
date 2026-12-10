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

    [Header("Handen")]
    [Tooltip("De gameobjects waar de kaarten in worden gezet.")]
    public GameObject[] SpelerHanden;
    [Header("Kaarten")]
    [Tooltip("De kaarten prefabs.")]
    public GameObject[] KaartenPrefabs;
    [Tooltip("De gameobject waar de kaarten in worden gezet nadat ze voor de eerste keer gekozen worden.")]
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
        //Vul alleen maar de hoeveelheid handen gelijk aan de hoeveelheid spelers met kaarten
        for (int i = 0; i < SpelerManager.Instance.currentPlayers; i++)
        {
            for (int j = 0; j < handSize; j++)
            {
                //instantiate random kaart als kind van Spelerhanden[i]
                int randomKaart = Random.Range(0, KaartenPrefabs.Length);
                GameObject newCard = Instantiate(KaartenPrefabs[randomKaart], transform.position, Quaternion.identity, SpelerHanden[i].transform);
                newCard.GetComponent<Kaart>().ID = i;
            }
        }
    }

    public void CheckSelected(GameObject kaart)
    {
        //als er niet genoeg kaarten gekozen zijn gelijk aan de hoeveelheid spelers in het spel
        if (Kaarten.Count != SpelerManager.Instance.currentPlayers)
        {
            //voeg kaart toe aan array maar verander positie nog niet naar pool
            var kd = new KaartenData();
            kd.kaart = kaart;
            Kaarten.Add(kd);
        }

        //als er evenveel kaarten zijn gekozen als de hoeveelheid spelers in het spel
        if (Kaarten.Count == SpelerManager.Instance.currentPlayers)
        {
            for (int i = 0; i < Kaarten.Count; i++)
            {
                //maak de eerder gekozen kaarten children van KaartenPool, hierdoor bewegen al deze kaarten automatisch naar het midden
                Kaarten[i].kaart.transform.SetParent(KaartenPool.transform, false);
                Kaarten[i].kaart.GetComponent<Kaart>().IsPooled = true;

                //flip kaarten naar de backside
                Kaarten[i].kaart.GetComponent<Kaart>().FlipCard();
            }

            //maak tijdelijke array van childs voor foreach loop
            Transform[] temp = KaartenPool.GetComponentsInChildren<Transform>();

            foreach (Transform kaarten in temp)
            {
                //plaats kaarten op een random plek, dit werkt door de Grid Layout Group op de KaartPool gameobject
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
                //voeg de hoeveelheid dat een kaart gekozen is aan de struct list
                var kd = Kaarten[i];
                kd.kaartenIndex++;
                Kaarten[i] = kd;
            }
            //tel op hoeveel kaarten gekozen zijn
            total += Kaarten[i].kaartenIndex;
        }

        //als een kaart een puntenkaart is, doe punten dingen
        if (kaart.GetComponent<Kaart>().PuntenKaart == true)
        {
            StartCoroutine(GiveOrTakePoints(0f, kaart, spelerID));
        }

        //als er even vaak kaarten zijn gekozen als dat er spelers in het spel zitten, sort kaarten van hoe vaak ze gekozen zijn, van hoog naar laag
        if (total == SpelerManager.Instance.currentPlayers)
        {
            for (int i = 0; i < Kaarten.Count; i++)
            {
                for (int j = i + 1; j < Kaarten.Count; j++)
                {
                    //sort list van hoog naar laag
                    Kaarten.Sort((a, b) => b.kaartenIndex.CompareTo(a.kaartenIndex));
                }
            }

            StartCoroutine(LoadMiniGame(1f, spelerID));
        }
    }


    IEnumerator GiveOrTakePoints(float waitDuration, GameObject kaart, int spelerID)
    {
        yield return new WaitForSeconds(waitDuration);

        //als de kaart niet al omgedraaid is, draai hem naar voren
        if (kaart.GetComponent<Image>().sprite != kaart.GetComponent<Kaart>().FrontImage)
        {
            kaart.GetComponent<Kaart>().FlipCard();
        }
        kaart.GetComponent<Kaart>().GiveOrTakePoints(spelerID);

        //doe de boxcollider uit zodat maar 1 speler de punten kaart mag krijgen
        kaart.GetComponent<BoxCollider2D>().enabled = false;
    }

    IEnumerator LoadMiniGame(float waitDuration, int spelerID)
    {
        for (int i = 0; i < Kaarten.Count; i++)
        {
            //flip de rest van de kaarten in de pool
            if (Kaarten[i].kaart.GetComponent<Image>().sprite != Kaarten[i].kaart.GetComponent<Kaart>().FrontImage)
            {
                Kaarten[i].kaart.GetComponent<Kaart>().FlipCard();
            }
        }

        for (int i = Kaarten.Count - 1; i >= 0; i--)
        {
            //als een kaart een puntenkaart is, verwijder hem uit de list
            if (Kaarten[i].kaart.GetComponent<Kaart>().PuntenKaart)
            {
                Kaarten.RemoveAt(i);
            }
        }

        yield return new WaitForSeconds(waitDuration);

        if (Kaarten.Count != 0)
        {
            //als er nog ten minste een kaart over is, laad de scene van de eerste kaart (eerder al gesorteerd zodat de meest gekozen boven op staat)
            Debug.Log($"winning card times chosen: {Kaarten[0].kaartenIndex}");
            Debug.Log($"winning card: {Kaarten[0].kaart}");

            Kaarten[0].kaart.GetComponent<Kaart>().LoadScene();
        }
        else
        {
            //als er geen kaarten over zijn
            Transform[] pool = KaartenPool.GetComponentsInChildren<Transform>();

            for (int i = pool.Length - 1; i >= 0; i--)
            {
                //Dit zorgt ervoor dat de kaartenpool gameobject zichzelf niet verwijdert
                if (pool[i] != KaartenPool.transform)
                {
                    //destroy alles in de pool
                    Destroy(pool[i].gameObject);
                }
            }

            for (int i = 0; i < SpelerManager.Instance.currentPlayers; i++)
            {
                //laat alle spelers weer interacten
                SpelerManager.Instance.Players[i].GetComponent<SpelerController>().InteractToggle = true;
            }

            //vul alle handen weer met nieuwe kaarten
            FillHands();
        }
    }
}
