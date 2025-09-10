using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DatosControlJuego : MonoBehaviour
{
    private int puntuacion;
    private bool ganado;
    private int vidasJugador;

    public int Puntuacion { get => puntuacion; set => puntuacion = value; }
    public bool Ganado { get => ganado; set => ganado = value; }
    public int VidasJugador { get => vidasJugador; set => vidasJugador = value; }

    private void Awake()
    {
        int numInstancias = FindObjectsOfType<DatosControlJuego>().Length;
        if (numInstancias != 1)
        {
            Destroy(this.gameObject);
        }
        else 
        { 
            DontDestroyOnLoad(this.gameObject);
        }
    }
}
