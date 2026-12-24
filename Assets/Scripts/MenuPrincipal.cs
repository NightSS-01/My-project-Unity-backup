using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public string primerNivel = "Nivel1";

    public void Jugar()
    {
        AudioJuego.EfectoTransicion(SonidoJuego.Interfaz);
        VidaPartida.Reiniciar();
        SceneManager.LoadScene(primerNivel);
    }

    public void Salir()
    {
        Application.Quit();
        Debug.Log("Salir del juego");
    }

    public class PantallaFinal : MonoBehaviour
    {
        public string nivel = "Nivel1";
        public string menu = "Menu";

        public void Reintentar() { SceneManager.LoadScene(nivel); }
        public void VolverAlMenu() { SceneManager.LoadScene(menu); }
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager instancia;
        public int puntaje = 0;
        public int vidas = 3;

        private void Awake()
        {
            if (instancia == null)
            {
                instancia = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
