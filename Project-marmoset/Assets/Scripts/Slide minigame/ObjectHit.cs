using System.Collections;
using UnityEngine;

public class ObjectHit : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.position += new Vector3(-0.5f, 0f, 0f);
            this.GetComponent<Collider2D>().enabled = false;
            StartCoroutine(DestroyTimer());
        }
    }

    IEnumerator DestroyTimer()
    {
        yield return new WaitForSeconds(5);
        Destroy(this.gameObject);
    }
}