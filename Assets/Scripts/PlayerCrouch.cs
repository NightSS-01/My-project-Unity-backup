using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
[RequireComponent(typeof(CapsuleCollider2D), typeof(Animator))]
public class PlayerCrouch : MonoBehaviour
{
    [SerializeField, Range(0.4f, 0.9f)] private float alturaAgachado = 0.7f;

    private CapsuleCollider2D cuerpo;
    private Animator animador;
    private InputAction accionAgacharse;
    private Vector2 tamanoDePie;
    private Vector2 centroDePie;
    private readonly Collider2D[] obstaculos = new Collider2D[32];

    public bool Agachado { get; private set; }

    private void Awake()
    {
        cuerpo = GetComponent<CapsuleCollider2D>();
        animador = GetComponent<Animator>();
        tamanoDePie = cuerpo.size;
        centroDePie = cuerpo.offset;
        accionAgacharse = InputSystem.actions?.FindAction("Player/Crouch", false);
        animador.SetBool("Crouching", false);
    }

    public void Actualizar(bool enSuelo, bool atacando)
    {
        bool pulsado = accionAgacharse != null && accionAgacharse.IsPressed();
        if (!Agachado && pulsado && enSuelo && !atacando)
            CambiarPostura(true);
        else if (Agachado && !pulsado && !atacando && HayEspacioParaLevantarse())
            CambiarPostura(false);
    }

    private void CambiarPostura(bool agachado)
    {
        Agachado = agachado;
        if (agachado) AudioJuego.Efecto(SonidoJuego.Agacharse);
        if (agachado)
        {
            float altura = Mathf.Max(tamanoDePie.x, tamanoDePie.y * alturaAgachado);
            cuerpo.size = new Vector2(tamanoDePie.x, altura);
            cuerpo.offset = centroDePie - Vector2.up * ((tamanoDePie.y - altura) * 0.5f);
        }
        else
        {
            cuerpo.size = tamanoDePie;
            cuerpo.offset = centroDePie;
        }
        animador.SetBool("Crouching", agachado);
    }

    private bool HayEspacioParaLevantarse()
    {
        Vector3 escala = transform.lossyScale;
        Vector2 tamanoMundo = Vector2.Scale(tamanoDePie, new Vector2(Mathf.Abs(escala.x), Mathf.Abs(escala.y)));
        // Un pequeño margen evita detectar el suelo por el contacto del collider.
        tamanoMundo *= 0.96f;
        Vector2 centroMundo = transform.TransformPoint(centroDePie);
        var filtro = new ContactFilter2D { useTriggers = false };
        filtro.SetLayerMask(Physics2D.DefaultRaycastLayers);
        int cantidad = Physics2D.OverlapCapsule(centroMundo, tamanoMundo, cuerpo.direction,
            transform.eulerAngles.z, filtro, obstaculos);
        for (int i = 0; i < cantidad; i++)
        {
            Collider2D otro = obstaculos[i];
            if (otro != null && otro != cuerpo && !otro.transform.IsChildOf(transform))
                return false;
        }
        return cantidad < obstaculos.Length;
    }
}
