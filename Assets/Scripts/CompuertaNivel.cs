using UnityEngine;

public class CompuertaNivel : MonoBehaviour
{
    [SerializeField] private Collider2D bloqueo;
    [SerializeField] private GameObject visual;
    public bool Abierta { get; private set; }

    private void Awake()
    {
        if (bloqueo == null) bloqueo = GetComponent<Collider2D>();
    }

    public void Abrir()
    {
        if (Abierta) return;
        Abierta = true;
        AudioJuego.Efecto(SonidoJuego.Compuerta, transform.position);
        if (bloqueo != null) bloqueo.enabled = false;
        if (visual != null) visual.SetActive(false);
    }
}
