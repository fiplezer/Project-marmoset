using UnityEngine;
using System.Collections;

public class AutoPause : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(PauseAfterTime());
    }



    IEnumerator PauseAfterTime()
    {
        yield return new WaitForSeconds(180f);

        Time.timeScale = 0f;
    }
}