using UnityEngine;
using UnityEngine.SceneManagement;

public class MetaNivel : MonoBehaviour
{
    public string siguienteEscena = "Nivel2";

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Player"))
        {
            var jugador = otro.GetComponentInParent<PlayerController>();
            if (jugador == null || jugador.vida <= 0) return;
            VidaPartida.Guardar(jugador.vida);
            SceneManager.LoadScene(siguienteEscena);
        }
    }
}