using UnityEngine;

[RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class InterruptorNivel : MonoBehaviour
{
    [SerializeField] private CompuertaNivel compuerta;
    [SerializeField] private Color colorActivado = new Color(0.55f, 1f, 0.72f);
    private bool activado;
    private SpriteRenderer indicador;

    private void Awake()
    {
        indicador = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (activado || !otro.CompareTag("Player")) return;
        activado = true;
        AudioJuego.Efecto(SonidoJuego.Interruptor, transform.position);
        if (indicador != null) indicador.color = colorActivado;
        if (compuerta != null) compuerta.Abrir();
    }
}
