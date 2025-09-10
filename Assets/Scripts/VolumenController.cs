using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VolumenController : MonoBehaviour
{
    public Image imagen;
    public Sprite sonidoOff;
    public Sprite sonido1;
    public Sprite sonido2;
    public Sprite sonido3;
    public void SliderSonido(float value)
    {
        if (value == 0) 
        {
            imagen.sprite = sonidoOff;
        }
        else if (value > 0 && value <= 40)
        {
            imagen.sprite = sonido1;
        }
        else if (value > 40 && value <= 70)
        {
            imagen.sprite = sonido2;
        }
        else if (value > 70 && value <= 100)
        {
            imagen.sprite = sonido3;
        }

    }
}
