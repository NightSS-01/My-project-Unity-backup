using UnityEngine;

public class ProyectilTrampa : MonoBehaviour
{
    private Vector2 direccion;
    private float velocidad;
    private float distanciaRestante;
    private int danio;
    private readonly RaycastHit2D[] impactos = new RaycastHit2D[16];
    private ContactFilter2D filtro;

    public void Configurar(Vector2 sentido, float rapidez, float alcance, int dano)
    {
        direccion = sentido.normalized;
        velocidad = Mathf.Max(0.1f, rapidez);
        distanciaRestante = Mathf.Max(0.1f, alcance);
        danio = dano;
        filtro = new ContactFilter2D { useTriggers = false };
        filtro.SetLayerMask(Physics2D.DefaultRaycastLayers);
    }

    private void FixedUpdate()
    {
        if (distanciaRestante <= 0f) { Destroy(gameObject); return; }
        float paso = Mathf.Min(velocidad * Time.fixedDeltaTime, distanciaRestante);
        int cantidad = Physics2D.CircleCast(transform.position, 0.12f, direccion, filtro, impactos, paso);
        if (cantidad > 0)
        {
            for (int i = 0; i < cantidad; i++)
            {
                var jugador = impactos[i].collider.GetComponentInParent<PlayerController>();
                if (jugador != null)
                {
                    jugador.RecibirDanio(danio, transform.position);
                    break;
                }
            }
            Destroy(gameObject);
            return;
        }
        transform.position += (Vector3)(direccion * paso);
        distanciaRestante -= paso;
    }
}
