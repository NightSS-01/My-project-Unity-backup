using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NavegacionPantallas : MonoBehaviour
{
    [SerializeField] private GameObject instrucciones;
    [SerializeField] private Button botonCerrar;
    [SerializeField] private Button botonInstrucciones;

    private void Update()
    {
        if (instrucciones != null && instrucciones.activeSelf &&
            Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            CerrarInstrucciones();
    }

    public void MostrarInstrucciones()
    {
        if (instrucciones == null) return;
        AudioJuego.Efecto(SonidoJuego.Interfaz);
        instrucciones.SetActive(true);
        if (EventSystem.current != null && botonCerrar != null)
            EventSystem.current.SetSelectedGameObject(botonCerrar.gameObject);
    }

    public void CerrarInstrucciones()
    {
        if (instrucciones == null) return;
        AudioJuego.Efecto(SonidoJuego.Interfaz);
        instrucciones.SetActive(false);
        if (EventSystem.current != null && botonInstrucciones != null)
            EventSystem.current.SetSelectedGameObject(botonInstrucciones.gameObject);
    }

    public void Reintentar()
    {
        AudioJuego.EfectoTransicion(SonidoJuego.Interfaz);
        Time.timeScale = 1f;
        VidaPartida.Reiniciar();
        SceneManager.LoadScene("Nivel1", LoadSceneMode.Single);
    }

    public void VolverAlMenu()
    {
        AudioJuego.EfectoTransicion(SonidoJuego.Interfaz);
        Time.timeScale = 1f;
        VidaPartida.Reiniciar();
        SceneManager.LoadScene("Menu", LoadSceneMode.Single);
    }
}
