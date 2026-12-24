using UnityEngine;

public class HitboxAtaque : MonoBehaviour
{
    public int danio = 1;

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Enemigo"))
        {
            Enemigo enemigo = otro.GetComponent<Enemigo>();
            enemigo.RecibirDanio(danio, transform.position);
        }
    }
}
