using UnityEngine;
using UnityEngine.InputSystem;

public class NormaalFruitOfNoten : MonoBehaviour
{
    //ScoreManagerScript scoreManagerScript;
    //public GameObject thisFruit;
    public int Points;

    //private void Start()
    //{
    //    thisFruit = this.gameObject;
    //    scoreManagerScript = FindAnyObjectByType<ScoreManagerScript>();
    //}
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //if (collision.gameObject == scoreManagerScript.player01)
        //{ 
        //    scoreManagerScript.FruitScorePlayer01Omhoog(thisFruit.tag);
        //    Destroy(thisFruit);
        //}
        //else if (collision.gameObject == scoreManagerScript.player02)
        //{
        //    scoreManagerScript.FruitScorePlayer02Omhoog(thisFruit.tag);
        //    Destroy(thisFruit);
        //}
        //else if (collision.gameObject == scoreManagerScript.player03)
        //{
        //    scoreManagerScript.FruitScorePlayer03Omhoog(thisFruit.tag);
        //    Destroy(thisFruit);
        //}
        //else if (collision.gameObject == scoreManagerScript.player04)
        //{
        //    scoreManagerScript.FruitScorePlayer04Omhoog(thisFruit.tag);
        //    Destroy(thisFruit);
        //}

        if (collision.gameObject.tag == "Player")
        {
            SpelerManager.Instance.GiveOrTakePoints(Points, collision.gameObject.GetComponent<PlayerInput>().playerIndex);
        }
    }
}
