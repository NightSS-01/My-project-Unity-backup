using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class EnemigoPatrulla : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 2f;
    public bool empezarHaciaDerecha = true;

    [Header("Detección")]
    public LayerMask capaSuelo;          // Capa(s) del suelo/paredes (NO incluyas la del enemigo)
    public float distanciaSuelo = 0.3f;  // Qué tan abajo busca suelo delante del enemigo
    public float distanciaPared = 0.1f;  // Margen extra para detectar pared

    private Rigidbody2D rb;
    private Collider2D col;
    private SpriteRenderer sprite;

    private int direccion = 1;           // 1 = derecha, -1 = izquierda
    private float finAturdimiento = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        sprite = GetComponent<SpriteRenderer>();

        direccion = empezarHaciaDerecha ? 1 : -1;
        ActualizarSprite();
    }

    private void FixedUpdate()
    {
        // Si está aturdido (por una repulsión), no tocamos la velocidad
        if (Time.time < finAturdimiento) return;

        // Solo decidimos girar si está tocando el suelo
        if (EstaEnSuelo())
        {
            if (HayPared() || !HaySueloAdelante())
            {
                Girar();
            }
        }

        rb.linearVelocity = new Vector2(direccion * velocidad, rb.linearVelocity.y);
    }

    // Lo llama el script Enemigo cuando recibe un golpe
    public void Aturdir(float segundos)
    {
        finAturdimiento = Time.time + segundos;
    }

    // Para detenerlo del todo (por ejemplo al morir)
    public void Detener()
    {
        finAturdimiento = float.MaxValue;
        rb.linearVelocity = Vector2.zero;
    }

    private void Girar()
    {
        direccion *= -1;
        ActualizarSprite();
    }

    private void ActualizarSprite()
    {
        // Asume que tu sprite original mira a la DERECHA.
        // Si mira a la izquierda, cambia a: sprite.flipX = direccion > 0;
        if (sprite != null) sprite.flipX = direccion < 0;
    }

    private bool EstaEnSuelo()
    {
        Bounds b = col.bounds;
        Vector2 origen = new Vector2(b.center.x, b.min.y + 0.05f);
        return Physics2D.Raycast(origen, Vector2.down, distanciaSuelo, capaSuelo);
    }

    private bool HaySueloAdelante()
    {
        Bounds b = col.bounds;
        Vector2 origen = new Vector2(
            b.center.x + direccion * (b.extents.x + 0.05f),
            b.min.y + 0.05f
        );
        return Physics2D.Raycast(origen, Vector2.down, distanciaSuelo, capaSuelo);
    }

    private bool HayPared()
    {
        Bounds b = col.bounds;
        Vector2 origen = b.center;
        float distancia = b.extents.x + distanciaPared;
        return Physics2D.Raycast(origen, Vector2.right * direccion, distancia, capaSuelo);
    }

    // Líneas de ayuda en la vista Scene
    private void OnDrawGizmosSelected()
    {
        Collider2D c = col != null ? col : GetComponent<Collider2D>();
        if (c == null) return;

        int dir = Application.isPlaying ? direccion : (empezarHaciaDerecha ? 1 : -1);
        Bounds b = c.bounds;

        Gizmos.color = Color.red;
        Vector2 o1 = new Vector2(b.center.x + dir * (b.extents.x + 0.05f), b.min.y + 0.05f);
        Gizmos.DrawLine(o1, o1 + Vector2.down * distanciaSuelo);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(b.center, b.center + Vector3.right * dir * (b.extents.x + distanciaPared));
    }
}