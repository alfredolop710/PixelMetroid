using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManagerBalasBoss : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject balaPrefab;
    public GameObject padre;
    public GameObject boss;
    private bool dispara = false;

    private float startDelay;
    // Start is called before the first frame update
    void Start()
    {
        startDelay = Random.Range(0.5f, 5f);
        Invoke("SpawnRandom", startDelay);
    }
    private void FixedUpdate()
    {
        if (boss.GetComponent<BossController>().vidasBoss != 0)
        {
            if (dispara)
            {
                boss.gameObject.GetComponent<Animator>().Play("bossDisparando");
            }
            else boss.gameObject.GetComponent<Animator>().Play("bossQuieto");
        }

    }

    // Update is called once per frame
    void SpawnRandom()
    {
        Vector2 spawnPos = padre.transform.position;
        Invoke("Espera", 0.5f);
        GameObject objetoHijo = Instantiate(balaPrefab, spawnPos, balaPrefab.transform.rotation) as GameObject;
        objetoHijo.transform.parent = padre.transform;
        //objetoHijo.transform.position = padre.transform.position;
        startDelay = Random.Range(3f, 6f);
        dispara = true;
        Invoke("SpawnRandom", startDelay);
    }
    void Espera()
    {
        dispara = false;
    }
}
