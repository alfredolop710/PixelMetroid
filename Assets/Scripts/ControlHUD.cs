using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ControlHUD : MonoBehaviour
{
    public GameObject[] vidasImage;
    public GameObject[] vidasBoss;
    public GameObject enableVidasBoss;
    public GameObject boss;
    public TextMeshProUGUI powerUpsTexto;
    public TextMeshProUGUI tiempoTexto;

    public void SetVidasText(int vidas)
    {
        if (vidas < 1)
        {
            vidasImage[0].gameObject.GetComponent<Image>().color = Color.black;
        }

        if (vidas < 2)
        {
            vidasImage[1].gameObject.GetComponent<Image>().color = Color.black;
        }

        if (vidas < 3)
        {
            vidasImage[2].gameObject.GetComponent<Image>().color = Color.black;
        }
    }
    public void SetPowerUpText(int cuantos)
    {
        powerUpsTexto.text = "x " + cuantos;
    }
    public void SetTiempoText(int tiempo)
    {
        int segundos = tiempo % 60;
        int minutos = tiempo / 60;
        tiempoTexto.text = minutos.ToString("00") + ":" + segundos.ToString("00");
    }
    public void SetVidasBoss(int vidasEnemy)
    {
        if (vidasEnemy <= 0)
        {
            enableVidasBoss.SetActive(false);
            
        }
        for (int i = 1; i <= 50; i++)
        {
            if (vidasEnemy < i)
            {
                vidasBoss[i-1].gameObject.GetComponent<Image>().color = Color.black;
            }
        }
    }
}
