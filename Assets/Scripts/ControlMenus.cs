using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControlMenus : MonoBehaviour
{
    public TextMeshProUGUI contadorTexto;
    public GameObject menuPausa;

    public void OnBotonJugar()
    {
        SceneManager.LoadScene("OpcionJugar");
    }
    public void OnBotonNuevaPartida()
    {
        SceneManager.LoadScene("NuevaPartida");
    }
    public void OnBotonGuardar()
    {
        SceneManager.LoadScene("PrimerNivel");
    }
    public void OnBotonCargarPartida()
    {
        SceneManager.LoadScene("CargarPartida");
    }
    public void OnBotonOpciones()
    {
        SceneManager.LoadScene("Audio");
    }
    public void OnBotonSalir()
    {
        Application.Quit();
    }
    public void OnBotonNv2()
    {
        SceneManager.LoadScene("SegundoNivel");
    }


    public void OnBotonVolverMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menus");
    }
    public void OnBotonAtras()
    {
        SceneManager.LoadScene("OpcionJugar");
    }
    public void OnBotonAudio()
    {
        SceneManager.LoadScene("Audio");
    }
    public void OnBotonVideo()
    {
        SceneManager.LoadScene("Video");
    }
    public void OnBotonControles()
    {
        SceneManager.LoadScene("Controles");
    }
    public void OnBotonSocial()
    {
        SceneManager.LoadScene("Social");
    }
    public void OnBotonCreditos()
    {
        SceneManager.LoadScene("Creditos");
    }
    public void OnBotonContinuar()
    {
        Time.timeScale = 1f;
        menuPausa.SetActive(false);
    }
    public void OnBotonRestart1()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("PrimerNivel");
    }
    public void OnBotonRestart2()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SegundoNivel");
    }
}
