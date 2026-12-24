using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoriaPantalla : MonoBehaviour
{
    public string siguienteEscena = "Victoria";

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Player"))
        {
            var jugador = otro.GetComponentInParent<PlayerController>();
            if (jugador == null || jugador.vida <= 0) return;
            AudioJuego.EfectoTransicion(SonidoJuego.Salida);
            SceneManager.LoadScene(siguienteEscena);
        }
    }
}