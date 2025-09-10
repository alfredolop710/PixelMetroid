using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManagerBalaPlayer : MonoBehaviour
{
    public GameObject balaPlayer;
    public GameObject padre;
    public AudioClip disparoSFX;
    public float fireRate = 1f;
    public float timeSinceLastFire = 1f;

    private PlayerController jugador;
    private AudioSource audioSource;
    public bool derecha;
    public bool agachado;

    private void Start()
    {
        jugador = FindAnyObjectByType<PlayerController>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        derecha = jugador.sprite.flipX ? false : true;
        agachado = jugador.agachado ? true : false;
        timeSinceLastFire += Time.deltaTime;
        if (agachado && derecha) { transform.position = padre.transform.position + new Vector3(0.69f, -0.62f, 0); }
        else if (agachado && !derecha) { transform.position = padre.transform.position + new Vector3(-0.69f, -0.62f, 0); }
        else if (!agachado && derecha) { transform.position = padre.transform.position + new Vector3(0.69f, 0.19f, 0); }
        else if (!agachado && !derecha) { transform.position = padre.transform.position + new Vector3(-0.69f, 0.19f, 0); }
        if (Input.GetKey(KeyCode.Space) && timeSinceLastFire > fireRate)
        {
            audioSource.PlayOneShot(disparoSFX);
            Instantiate(balaPlayer, transform.position, balaPlayer.transform.rotation);
            timeSinceLastFire = 0f;
        }
    }
}
