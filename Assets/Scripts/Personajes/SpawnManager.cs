using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject personajePrefab;
    public GameObject padre;

    private float startDelay;
    // Start is called before the first frame update
    void Start()
    {
        startDelay = Random.Range(0.5f, 5f);
        Invoke("SpawnRandom", startDelay);
    }
    private void FixedUpdate()
    {
    }

    // Update is called once per frame
    void SpawnRandom()
    {
        Vector2 spawnPos = padre.transform.position;
        GameObject objetoHijo = Instantiate(personajePrefab, spawnPos, personajePrefab.transform.rotation) as GameObject;
        objetoHijo.transform.parent = padre.transform;
        //objetoHijo.transform.position = padre.transform.position;
        startDelay = Random.Range(3f, 6f);
        Invoke("SpawnRandom", startDelay);
    }
}
