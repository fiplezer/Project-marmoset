using System.Collections;
using System.Threading;
using UnityEngine;

public class FruitEnNotenInLaden : MonoBehaviour
{
    [Header("Fruit & Noten lijsten")]
    public GameObject[] FruitsAndNuts;
    public GameObject[] RareFruitsAndNuts;
    public GameObject[] RottingFruitAndNuts;

    private int chance;
    private bool timerSpawn = false;
    private float gravity;
    void Update()
    {   
        //Hier laat ik fruit in spawnen als de timer over is.//
        if (!timerSpawn)
        {
            SpawnRandomFruits();
        }
    }
    // logica voor het laten vallen van het fruit op een willekeurige plek en een willekeurige soort uit de lijst.//
    void SpawnRandomFruits()
    {
        chance = Random.Range(0, 11);
        gravity = Random.Range(0.3f, 1f);
        timerSpawn = true;
        if (chance == 1)
        {
            GameObject fruit = Instantiate(RottingFruitAndNuts[Random.Range(0, FruitsAndNuts.Length)], new Vector2(Random.Range(-8.8f, 8.8f), 10), Quaternion.identity);
            fruit.GetComponent<Rigidbody2D>().gravityScale = gravity;
        }
        else if (chance == 4)
        {
            GameObject fruit = Instantiate(RareFruitsAndNuts[Random.Range(0, FruitsAndNuts.Length)], new Vector2(Random.Range(-8.8f, 8.8f), 10), Quaternion.identity);
            fruit.GetComponent<Rigidbody2D>().gravityScale = gravity;
        }
        else
        {
            GameObject fruit = Instantiate(FruitsAndNuts[Random.Range(0, FruitsAndNuts.Length)], new Vector2(Random.Range(-8.8f, 8.8f), 10), Quaternion.identity);
            fruit.GetComponent<Rigidbody2D>().gravityScale = gravity;
        }
        StartCoroutine(RandomSeconds());
    }

    // De timer voor het random in laten spawnen van het fruit.//
    IEnumerator RandomSeconds()
    {
        yield return new WaitForSeconds(Random.Range(.5f, 3f));
        timerSpawn = false;
    }
}
