using UnityEngine;

public class HitboxAtaque : MonoBehaviour
{
    public int danio = 1;

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (!otro.CompareTag("Enemigo")) return;
        var jefe = otro.GetComponentInParent<JefeNivel>();
        if (jefe != null)
        {
            jefe.RecibirDanio(danio, transform.position);
            return;
        }
        var enemigo = otro.GetComponentInParent<Enemigo>();
        if (enemigo != null) enemigo.RecibirDanio(danio, transform.position);
    }
}
