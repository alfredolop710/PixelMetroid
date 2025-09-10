using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ControlFinNivel : MonoBehaviour
{
    public TextMeshProUGUI mensajeFinalTexto;
    private DatosControlJuego datosJuego;

    public AudioClip ganarSFX;
    public AudioClip perderSFX;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    void Start()
    {
        datosJuego = GameObject.Find("DatosJuego").GetComponent<DatosControlJuego>();
        string mensajeFinal = (datosJuego.Ganado) ? "Has Ganado Machote" : "Has Perdido Crack, intentalo de nuevo";
        if (datosJuego.Ganado)
        {
            mensajeFinal += "\n" + "Puntuacion: " + datosJuego.Puntuacion;
            audioSource.PlayOneShot(ganarSFX);
        }
        else
        {
            audioSource.PlayOneShot(perderSFX);
        }

        mensajeFinalTexto.text = mensajeFinal;
    }

}
