using UnityEngine;

public class ProyectilJefe : MonoBehaviour
{
    private Vector2 direccion;
    private float velocidad;
    private float restante;
    private readonly RaycastHit2D[] impactos = new RaycastHit2D[24];
    private ContactFilter2D filtro;

    public void Configurar(Vector2 sentido, float rapidez, Color color)
    {
        direccion = sentido.normalized;
        velocidad = rapidez;
        restante = 16f;
        filtro = new ContactFilter2D { useTriggers = false };
        filtro.SetLayerMask(Physics2D.DefaultRaycastLayers);
        var sprite = GetComponent<SpriteRenderer>();
        if (sprite != null) sprite.color = color;
    }

    private void FixedUpdate()
    {
        if (restante <= 0) { Destroy(gameObject); return; }
        float paso = Mathf.Min(velocidad * Time.fixedDeltaTime, restante);
        int cantidad = Physics2D.CircleCast(transform.position, .13f, direccion, filtro, impactos, paso);
        Collider2D primero = null;
        float distancia = float.MaxValue;
        for (int i = 0; i < cantidad; i++)
        {
            var c = impactos[i].collider;
            if (c == null || c.CompareTag("Enemigo") || c.GetComponentInParent<JefeNivel>() != null) continue;
            if (impactos[i].distance < distancia) { distancia = impactos[i].distance; primero = c; }
        }
        if (primero != null)
        {
            var jugador = primero.GetComponentInParent<PlayerController>();
            if (jugador != null) jugador.RecibirDanio(1, transform.position);
            Destroy(gameObject);
            return;
        }
        transform.position += (Vector3)(direccion * paso);
        restante -= paso;
    }
}

