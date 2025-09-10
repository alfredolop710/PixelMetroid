using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float horizontalInput;
    public float speed = 3f;
    public float jumpForce = 5f;
    private int vidas = 3;
    private int puntuacion;
    public int tiempoNivel;
    public bool agachado = false;

    private Rigidbody2D playerRB;
    public SpriteRenderer sprite;
    private Animator animacion;
    private bool vulnerable;
    private float tiempoInicio;
    private float tiempoEmpleado;
    private ControlHUD hud;
    public Canvas canvas;
    public GameObject menuPausa;

    private DatosControlJuego datosJuego;

    public AudioClip saltoSFX;
    public AudioClip vidaSFX;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    // Start is called before the first frame update
    void Start()
    {
        tiempoInicio = Time.time;
        vulnerable = true;
        playerRB = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animacion = GetComponent<Animator>();
        hud = canvas.GetComponent<ControlHUD>();
        datosJuego = GameObject.Find("DatosJuego").GetComponent<DatosControlJuego>();
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        playerRB.velocity = new Vector2(horizontalInput * speed, playerRB.velocity.y);
        if (Input.GetKey(KeyCode.S) && TocarSuelo())
        {
            agachado = true;
            playerRB.velocity = new Vector2(0, 0);
            animarJugador();
        }
        else
        {
            agachado = false;
            animarJugador();
        }

    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.W) && TocarSuelo())
        {
            playerRB.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            audioSource.PlayOneShot(saltoSFX);
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Time.timeScale = 0f;
            menuPausa.SetActive(true);
        }
        
        if (playerRB.velocity.x > 0 ) sprite.flipX = false;
        else if (playerRB.velocity.x < 0 ) sprite.flipX = true;


        hud.SetPowerUpText(GameObject.FindGameObjectsWithTag("PowerUp").Length);
        /*if (GameObject.FindGameObjectsWithTag("PowerUp").Length == 0)
        {
            GanarJuego();
        }*/
        tiempoEmpleado = (int)(Time.time - tiempoInicio);
        if(tiempoNivel - tiempoEmpleado < 0) FinJuego();
        hud.SetTiempoText(tiempoNivel - (int)tiempoEmpleado);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Final"))
        {
            GanarJuego();
        }

    }
    private void animarJugador()
    {
        if (Input.GetKey(KeyCode.S) && playerRB.velocity.y == 0) animacion.Play("jugadorAgachado");
        else if (!TocarSuelo() && vulnerable) animacion.Play("jugadorSaltando");
        else if (!TocarSuelo() && !vulnerable) animacion.Play("jugadorHerido");
        else if ((playerRB.velocity.x > 1 || playerRB.velocity.x < -1) && TocarSuelo() && Input.GetKey(KeyCode.Space)) animacion.Play("jugadorDisparaCorriendo");
        else if ((playerRB.velocity.x > 1 || playerRB.velocity.x < -1) && TocarSuelo()) animacion.Play("jugadorCorriendo");
        else if ((playerRB.velocity.x < 1 || playerRB.velocity.x > -1) && TocarSuelo() && Input.GetKey(KeyCode.Space)) animacion.Play("jugadorDisparaQuieto");
        else if ((playerRB.velocity.x < 1 || playerRB.velocity.x > -1) && TocarSuelo()) animacion.Play("jugadorParado");
    }
    private bool TocarSuelo()
    {
        RaycastHit2D toca = Physics2D.Raycast(transform.position + new Vector3(0, -2f, 0), Vector2.down, 0.1f);
        return toca.collider != null;
    }
    public void FinJuego()
    {
        datosJuego.Ganado = false;
        SceneManager.LoadScene("FinNivel");
    }

    public void QuitarVida()
    {
        if (vulnerable)
        {
            playerRB.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            audioSource.PlayOneShot(vidaSFX);
            vulnerable = false;
            vidas--;
            hud.SetVidasText(vidas);
            if(vidas == 0)
            {
                FinJuego();
            }
            Invoke("HacerVulnerable", 1f);
            sprite.color = Color.red;
        }
        
    }
    private void HacerVulnerable()
    {
        vulnerable = true; 
        sprite.color = Color.white;
    }

    public void IncrementarPuntos(int cantidad)
    {
        puntuacion += cantidad;
    }

    private void GanarJuego()
    {
        puntuacion = (vidas * 100) + (tiempoNivel - (int)tiempoEmpleado);
        datosJuego.Puntuacion = puntuacion;
        datosJuego.Ganado = true;
        datosJuego.VidasJugador = vidas;
        SceneManager.LoadScene("SegundoNivel");
    }

}
