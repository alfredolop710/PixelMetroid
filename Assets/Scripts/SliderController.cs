using System.Collections;
using System.Collections.Generic;
using System.Reflection.Emit;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SliderController : MonoBehaviour
{
    public TextMeshProUGUI numeroScrollText;
    public void SliderFuncion(float value)
    {
        numeroScrollText.text = value.ToString();
    }
    public void CheckFuncion(bool isOn)
    {
        if (isOn)
        {
            numeroScrollText.text = "On";
        }
        else 
        { 
            numeroScrollText.text = "Off";
        }

    }
}
