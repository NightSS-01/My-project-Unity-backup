using UnityEngine;

public class TrampaProyectil : MonoBehaviour
{
    [Header("Proyectil")]
    [SerializeField] private ProyectilTrampa proyectil;
    [SerializeField, Min(0.1f)] private float velocidad = 5f;
    [SerializeField, Min(0.1f)] private float alcance = 6f;
    [SerializeField, Min(1)] private int danio = 1;
    [SerializeField, Min(0.05f)] private float distanciaSalida = 0.3f;

    [Header("Tiempo")]
    [SerializeField, Min(0.2f)] private float periodo = 2.5f;
    [SerializeField, Min(0.05f)] private float aviso = 0.6f;
    [SerializeField, Min(0f)] private float desfaseInicial;

    private SpriteRenderer indicador;
    private float restante;

    private void OnEnable()
    {
        indicador = GetComponent<SpriteRenderer>();
        restante = Mathf.Max(0.2f, periodo) + desfaseInicial;
    }

    private void Update()
    {
        float ciclo = Mathf.Max(0.2f, periodo);
        restante -= Time.deltaTime;
        float ventana = Mathf.Clamp(aviso, 0.05f, ciclo);
        if (indicador != null)
        {
            float pulso = restante <= ventana ? 0.5f + 0.5f * Mathf.Sin(Time.time * 24f) : 0f;
            indicador.color = Color.Lerp(new Color(0.55f, 0.85f, 1f), Color.white, pulso);
        }
        if (restante > 0f) return;
        restante += ciclo;
        if (proyectil == null) return;
        AudioJuego.Efecto(SonidoJuego.Trampa, transform.position);
        Vector2 direccion = transform.right;
        Vector3 origen = transform.position + (Vector3)(direccion * distanciaSalida);
        var instancia = Instantiate(proyectil, origen, transform.rotation);
        instancia.Configurar(direccion, velocidad, alcance, danio);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(transform.position, transform.position + transform.right * alcance);
    }
}
