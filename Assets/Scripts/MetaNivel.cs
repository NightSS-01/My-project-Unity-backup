using UnityEngine;
using UnityEngine.SceneManagement;

public class MetaNivel : MonoBehaviour
{
    public string siguienteEscena = "Nivel2";
    [SerializeField] private JefeNivel jefe;

    private void OnTriggerStay2D(Collider2D otro)
    {
        if (jefe != null && jefe.Derrotado) OnTriggerEnter2D(otro);
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Player"))
        {
            var jugador = otro.GetComponentInParent<PlayerController>();
            if (jugador == null || jugador.vida <= 0) return;
            if (jefe != null && !jefe.Derrotado) return;
            VidaPartida.Guardar(jugador.vida);
            AudioJuego.EfectoTransicion(SonidoJuego.Salida);
            SceneManager.LoadScene(siguienteEscena);
        }
    }
}