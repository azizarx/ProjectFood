using UnityEngine;

public class spawner : MonoBehaviour
{
    public GameObject[] ingrediants;
   

    void Start()
    {
        InvokeRepeating("SpawnIngrediant", 2.0f, 1.5f);
    }

    

    void SpawnIngrediant()
    {
        Vector3 position = new Vector3(Random.Range(-8.5f, 8.5f), transform.position.y, transform.position.z);
        int index = Random.Range(0, ingrediants.Length);
        Instantiate(ingrediants[index], position, Quaternion.identity);
    }
}
