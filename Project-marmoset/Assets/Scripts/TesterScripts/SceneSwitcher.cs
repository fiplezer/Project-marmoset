using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    bool sceneCanSwitch = false;
    private void Start()
    {
        StartCoroutine(switcher());
    }
    private void Update()
    {
        if (sceneCanSwitch)
        {
            SceneManager.LoadScene(4);
        }
    }
    IEnumerator switcher()
    {
        yield return new WaitForSeconds(3);
        sceneCanSwitch = true;
    }
}
