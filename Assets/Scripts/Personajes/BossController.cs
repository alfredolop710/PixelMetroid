using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BossController : MonoBehaviour
{
    public int vidasBoss = 2;
    private bool muere = false;
    public Canvas canvas;
    public AudioClip golpeSFX;
    public AudioClip bossMuelto;

    private Rigidbody2D bossRB;
    private ControlHUD hud;
    private Animator animacion;
    private AudioSource audioSource;
    // Start is called before the first frame update
    void Start()
    {
        bossRB = GetComponent<Rigidbody2D>();
        animacion = GetComponent<Animator>();
        hud = canvas.GetComponent<ControlHUD>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        hud.SetVidasBoss(vidasBoss);

    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerController>().QuitarVida();
        }
    }
    public void QuitarVida()
    {
        audioSource.PlayOneShot(golpeSFX);
        vidasBoss--;
        hud.SetVidasBoss(vidasBoss);
        if (vidasBoss <= 0)
        {
            muere = true;
            audioSource.PlayOneShot(bossMuelto);
            animacion.Play("bossMuere");
            Destroy(gameObject, 0.5f);
        }
        
    }
}
