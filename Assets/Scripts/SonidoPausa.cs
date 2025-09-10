using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SonidoPausa : MonoBehaviour
{
    public Image imagen;
    public Sprite sonidoOn;
    public Sprite sonidoOff;
    public GameObject sonido;
    private bool isOn = true;

    public void CheckSonido()
    {
        
        if (isOn)
        {
            imagen.sprite = sonidoOff;
            sonido.GetComponent<AudioSource>().volume = 0f;
            isOn = false;
        }
        else
        {
            imagen.sprite = sonidoOn;
            sonido.GetComponent<AudioSource>().volume = 0.267f;
            isOn = true;    
        }
    }
}
