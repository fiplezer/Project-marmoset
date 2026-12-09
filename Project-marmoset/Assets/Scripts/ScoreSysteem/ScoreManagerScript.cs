using UnityEngine;

public class ScoreManagerScript : MonoBehaviour
{
    NormaalFruitOfNoten normaalFruitOfNoten;

    [Header("players")]
    public GameObject player01;
    public GameObject player02;
    public GameObject player03;
    public GameObject player04;

    [Header("fruitEnNoten")]
    public int FruitScorePlayer01 = 0;
    public int FruitScorePlayer02 = 0;
    public int FruitScorePlayer03 = 0;
    public int FruitScorePlayer04 = 0;

    [Header("globaleScores")]
    public int GlobaleScorePlayer01 = 0;
    public int GlobaleScorePlayer02 = 0;
    public int GlobaleScorePlayer03 = 0;
    public int GlobaleScorePlayer04 = 0;

    void Start()
    {
        SpelerManager spelerManager = FindAnyObjectByType<SpelerManager>();
   
        player01 = spelerManager.Players[0].gameObject;
        player02 = spelerManager.Players[1].gameObject;
        player03 = spelerManager.Players[2].gameObject;
        player04 = spelerManager.Players[3].gameObject;
    }

    public void FruitScorePlayer01Omhoog(string fruitTag)
    {
        if (fruitTag == "normaal")
        {
            FruitScorePlayer01 += 1;
        }
        else if (fruitTag == "rare")
        {
            FruitScorePlayer01 += 5;
        }
        else if (fruitTag == "verot")
        {
            FruitScorePlayer01 -= 1;
        } 

        Debug.Log(FruitScorePlayer01);
    }

    public void FruitScorePlayer02Omhoog(string fruitTag)
    {
        if (fruitTag == "normaal")
        {
            FruitScorePlayer02 += 1;
        }
        else if (fruitTag == "rare")
        {
            FruitScorePlayer02 += 5;
        }
        else if (fruitTag == "verot")
        {
            FruitScorePlayer02 -= 1;
        }
        Debug.Log(FruitScorePlayer02);
    }

    public void FruitScorePlayer03Omhoog(string fruitTag)
    {
        if (fruitTag == "normaal")
        {
            FruitScorePlayer03 += 1;
        }
        else if (fruitTag == "rare")
        {
            FruitScorePlayer03 += 5;
        }
        else if (fruitTag == "verot")
        {
            FruitScorePlayer03 -= 1;
        }
        Debug.Log(FruitScorePlayer03);
    }

    public void FruitScorePlayer04Omhoog(string fruitTag)
    {
        if (fruitTag == "normaal")
        {
            FruitScorePlayer04 += 1;
        }
        else if (fruitTag == "rare")
        {
            FruitScorePlayer04 += 5;
        }
        else if (fruitTag == "verot")
        {
            FruitScorePlayer04 -= 1;
        }
        Debug.Log(FruitScorePlayer04);
    }
}
