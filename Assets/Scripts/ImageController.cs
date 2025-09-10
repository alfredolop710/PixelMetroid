using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ImageController : MonoBehaviour
{
    public Image imagen;
    public Sprite sonidoOn;
    public Sprite sonidoOff;

    public void CheckSonido(bool isOn)
    {
        if (isOn)
        {
            imagen.sprite = sonidoOn;
        }
        else
        {
            imagen.sprite = sonidoOff;
        }
    }
}
