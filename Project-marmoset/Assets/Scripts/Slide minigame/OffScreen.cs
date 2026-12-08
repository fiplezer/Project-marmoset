using System.Collections;
using UnityEngine;

public class OffScreen : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Als player geraakt wordt, licht de persoon uit het spel
        if (other.CompareTag("Player"))
        {
            other.gameObject.SetActive(false);
        }
        // Als object geraakt wordt, start de timer om het object te despawnen
        if (other.CompareTag("Object"))
        {
            StartCoroutine(DestroyTimer(other));
        }
    }
    // timer om het object te despawnen na 1 seconde
    IEnumerator DestroyTimer(Collider2D other)
    {
        yield return new WaitForSeconds(1);
        Destroy(other.gameObject);
    }
}