using System.Collections;
using UnityEngine;

public class ObjectHit : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Als player geraakt wordt, verplaats de player een stukje naar links en disable de collider van dit object
        if (other.CompareTag("Player"))
        {
            other.transform.position += new Vector3(-1f, 0f, 0f);
            this.GetComponent<Collider2D>().enabled = false;
            StartCoroutine(DestroyAfterHit());
        }
    }

    IEnumerator DestroyAfterHit()
    {
        yield return new WaitForSeconds(2);
        Destroy(this.gameObject);
    }
}