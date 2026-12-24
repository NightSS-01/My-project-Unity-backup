using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
public class JefeNivel : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private string nombreJefe = "Guardián";
    [SerializeField, Min(1)] private int vidaMaxima = 12;
    [Header("Movimiento")]
    [SerializeField, Min(.1f)] private float velocidad = 2.2f;
    [SerializeField] private float limiteIzquierdo = 48f;
    [SerializeField] private float limiteDerecho = 54f;
    [SerializeField] private LayerMask suelo = 1 << 3;
    [SerializeField, Min(1)] private float deteccion = 14f;
    [Header("Proyectiles")]
    [SerializeField] private ProyectilJefe proyectil;
    [SerializeField, Min(.2f)] private float intervalo = 2.2f;
    [SerializeField, Min(.1f)] private float velocidadProyectil = 4.5f;
    [SerializeField] private Color colorProyectil = new Color(1f, .65f, .25f);
    [SerializeField] private GameObject corona;

    public int VidaActual { get; private set; }
    public int VidaMaxima => vidaMaxima;
    public bool Derrotado { get; private set; }

    private Rigidbody2D cuerpo;
    private CapsuleCollider2D col;
    private SpriteRenderer imagen;
    private PlayerController jugador;
    private GameObject lienzo;
    private RectTransform relleno;
    private TextMeshProUGUI contador;
    private float proximoDisparo;
    private float inmuneHasta;
    private Color colorOriginal;

    private void Awake()
    {
        VidaActual = vidaMaxima;
        cuerpo = GetComponent<Rigidbody2D>();
        col = GetComponent<CapsuleCollider2D>();
        imagen = GetComponent<SpriteRenderer>();
        if (imagen != null) colorOriginal = imagen.color;
    }

    private void Start()
    {
        jugador = FindFirstObjectByType<PlayerController>();
        velocidad = jugador != null ? Mathf.Min(velocidad, jugador.velocidadMovimiento * .65f) : velocidad;
        proximoDisparo = Time.time + 1.2f;
        CrearBarra();
        ActualizarBarra();
    }

    private void FixedUpdate()
    {
        if (Derrotado || jugador == null || jugador.vida <= 0) return;
        float dx = jugador.transform.position.x - cuerpo.position.x;
        float distancia = Vector2.Distance(cuerpo.position, jugador.transform.position);
        int direccion = distancia <= deteccion && Mathf.Abs(dx) > .65f ? (dx > 0 ? 1 : -1) : 0;
        if (direccion != 0 && PuedeAvanzar(direccion))
            cuerpo.linearVelocity = new Vector2(direccion * velocidad, cuerpo.linearVelocity.y);
        else cuerpo.linearVelocity = new Vector2(0, cuerpo.linearVelocity.y);
        if (imagen != null && Mathf.Abs(dx) > .2f) imagen.flipX = dx < 0;
        if (corona != null && Mathf.Abs(dx) > .2f)
        {
            Vector3 p = corona.transform.localPosition;
            p.x = Mathf.Abs(p.x) * (dx < 0 ? -1 : 1);
            corona.transform.localPosition = p;
        }
    }

    private bool PuedeAvanzar(int direccion)
    {
        float siguiente = cuerpo.position.x + direccion * velocidad * Time.fixedDeltaTime;
        if (siguiente < limiteIzquierdo || siguiente > limiteDerecho) return false;
        Bounds b = col.bounds;
        Vector2 centro = b.center;
        if (Physics2D.Raycast(centro, Vector2.right * direccion, b.extents.x + .15f, suelo)) return false;
        Vector2 punta = new Vector2(centro.x + direccion * (b.extents.x + .12f), b.min.y + .12f);
        return Physics2D.Raycast(punta, Vector2.down, .5f, suelo);
    }

    private void Update()
    {
        if (Derrotado || jugador == null || jugador.vida <= 0) return;
        if (Time.time < proximoDisparo) return;
        Vector2 origen = col.bounds.center;
        Vector2 destino = jugador.GetComponent<Collider2D>().bounds.center;
        if (Vector2.Distance(origen, destino) > deteccion) return;
        foreach (var impacto in Physics2D.LinecastAll(origen, destino))
            if (impacto.collider.GetComponent<UnityEngine.Tilemaps.TilemapCollider2D>() != null ||
                impacto.collider.GetComponentInParent<CompuertaNivel>() != null) return;
        proximoDisparo = Time.time + intervalo;
        if (proyectil == null) return;
        Vector2 direccion = (destino - origen).normalized;
        Vector2 inicio = origen + direccion * (Mathf.Max(col.bounds.extents.x, col.bounds.extents.y) + .24f);
        var orb = Instantiate(proyectil, inicio, Quaternion.identity);
        orb.Configurar(direccion, velocidadProyectil, colorProyectil);
        AudioJuego.Efecto(SonidoJuego.Trampa, inicio);
    }

    public void RecibirDanio(int cantidad, Vector2 origen)
    {
        if (Derrotado || cantidad <= 0 || Time.time < inmuneHasta) return;
        inmuneHasta = Time.time + .18f;
        VidaActual = Mathf.Max(0, VidaActual - cantidad);
        ActualizarBarra();
        if (VidaActual == 0)
        {
            Derrotado = true;
            col.enabled = false;
            cuerpo.linearVelocity = Vector2.zero;
            cuerpo.simulated = false;
            if (imagen != null) imagen.enabled = false;
            if (corona != null) corona.SetActive(false);
            if (lienzo != null) Destroy(lienzo, .7f);
        }
        else if (imagen != null)
        {
            StopAllCoroutines();
            StartCoroutine(Destello());
        }
    }

    private System.Collections.IEnumerator Destello()
    {
        imagen.color = Color.white;
        yield return new WaitForSeconds(.1f);
        if (imagen != null) imagen.color = colorOriginal;
    }

    private void CrearBarra()
    {
        lienzo = new GameObject("Barra del jefe", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        var canvas = lienzo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 950;
        var escala = lienzo.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1920, 1080);
        escala.matchWidthOrHeight = .5f;
        var marco = CrearImagen(lienzo.transform, "Marco", new Color32(177, 135, 76, 225), new Vector2(600, 70));
        marco.anchorMin = marco.anchorMax = marco.pivot = new Vector2(.5f, 1);
        marco.anchoredPosition = new Vector2(0, -24);
        var fondo = CrearImagen(marco, "Fondo", new Color32(19, 27, 35, 225), new Vector2(596, 66));
        fondo.anchorMin = fondo.anchorMax = fondo.pivot = new Vector2(.5f, .5f);
        fondo.anchoredPosition = Vector2.zero;
        var titulo = CrearTexto(fondo, nombreJefe, TextAlignmentOptions.MidlineLeft).rectTransform;
        titulo.anchorMin = titulo.anchorMax = titulo.pivot = new Vector2(0, 1);
        titulo.anchoredPosition = new Vector2(12, -2);
        titulo.sizeDelta = new Vector2(430, 32);
        contador = CrearTexto(fondo, "", TextAlignmentOptions.MidlineRight);
        var numero = contador.rectTransform;
        numero.anchorMin = numero.anchorMax = numero.pivot = new Vector2(1, 1);
        numero.anchoredPosition = new Vector2(-12, -2);
        numero.sizeDelta = new Vector2(120, 32);
        var baseVida = CrearImagen(fondo, "Vida total", new Color32(52, 43, 46, 255), new Vector2(568, 19));
        baseVida.anchorMin = baseVida.anchorMax = baseVida.pivot = new Vector2(.5f, 0);
        baseVida.anchoredPosition = new Vector2(0, 10);
        relleno = CrearImagen(baseVida, "Vida actual", new Color32(213, 83, 66, 255), Vector2.zero);
        relleno.anchorMin = Vector2.zero;
        relleno.anchorMax = Vector2.one;
        relleno.offsetMin = relleno.offsetMax = Vector2.zero;
    }

    private static RectTransform CrearImagen(Transform padre, string nombre, Color color, Vector2 tam)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var r = go.GetComponent<RectTransform>();
        r.SetParent(padre, false);
        r.sizeDelta = tam;
        var img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return r;
    }

    private static TextMeshProUGUI CrearTexto(Transform padre, string texto, TextAlignmentOptions alineacion)
    {
        var go = new GameObject("Texto", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(padre, false);
        var t = go.GetComponent<TextMeshProUGUI>();
        t.text = texto;
        t.fontSize = 22;
        t.color = new Color32(238, 224, 198, 255);
        t.alignment = alineacion;
        t.raycastTarget = false;
        return t;
    }

    private void ActualizarBarra()
    {
        if (relleno != null)
            relleno.anchorMax = new Vector2((float)VidaActual / Mathf.Max(1, vidaMaxima), 1);
        if (contador != null) contador.text = VidaActual + " / " + vidaMaxima;
    }

    private void OnDestroy()
    {
        if (lienzo != null) Destroy(lienzo);
    }
}

