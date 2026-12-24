using UnityEngine;
using UnityEngine.SceneManagement;

public class LimiteCaida : MonoBehaviour
{
    [SerializeField] private float alturaMinima = -8f;

    private void Update()
    {
        if (transform.position.y < alturaMinima)
            {
            var jugador = GetComponent<PlayerController>();
            if (jugador != null && jugador.vida <= 0) return;
            if (jugador != null) VidaPartida.Guardar(jugador.vida);
            SceneManager.LoadScene(gameObject.scene.name);
        }
    }
}
