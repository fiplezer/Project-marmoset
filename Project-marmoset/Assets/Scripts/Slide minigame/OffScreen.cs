using System.Collections;
using UnityEngine;

public class OffScreen : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Als player geraakt wordt, licht de persoon uit het spel
        if (other.CompareTag("Player"))
        {
            other.transform.position += new Vector3(-50f, 0f, 0f);
            other.gameObject.GetComponent<SpelerController>().JumpToggle = false;
            other.gameObject.GetComponent<SpelerController>().CrouchToggle = false;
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