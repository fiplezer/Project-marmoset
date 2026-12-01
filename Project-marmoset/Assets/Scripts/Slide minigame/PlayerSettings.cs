using UnityEngine;

public class PlayerSettings : MonoBehaviour
{
    private void Update()
    {
        if (this.gameObject.transform.position.x == -9f)
        {
            this.gameObject.SetActive(false);
        }
    }
}
