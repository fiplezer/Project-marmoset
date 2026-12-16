
using UnityEngine;

public class CharacterTransform : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Beetle"))
        {
            other.GetComponent<Animator>().SetTrigger("StartFlying");

            other.GetComponent<ObjectMovement>().StartFlying();
        }
    }
}
