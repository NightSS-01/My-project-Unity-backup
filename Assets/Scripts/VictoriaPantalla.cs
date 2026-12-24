using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoriaPantalla : MonoBehaviour
{
    public string siguienteEscena = "Victoria";

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Player"))
        {
            SceneManager.LoadScene(siguienteEscena);
        }
    }
}