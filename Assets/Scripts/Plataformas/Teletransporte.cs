using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teletransporte : MonoBehaviour
{
    public GameObject player;
    public GameObject boss;
    public GameObject sonidoParalax;
    public GameObject enableVidasBoss;
    public AudioClip bossSFX;
    private AudioSource audioSource;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = sonidoParalax.gameObject.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            boss.SetActive(true);
            enableVidasBoss.SetActive(true);
            player.transform.position = new Vector3(63.3f, -18.5f, 0);
            audioSource.Stop();
            audioSource.volume = 0.2f;
            audioSource.PlayOneShot(bossSFX);
        }

    }
}
