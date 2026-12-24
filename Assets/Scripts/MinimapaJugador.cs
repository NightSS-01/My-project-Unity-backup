using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerController))]
public class MinimapaJugador : MonoBehaviour
{
    private const float Ancho = 460f;
    private const float Alto = 220f;
    private static readonly Color ColorJugador = new Color32(117, 235, 231, 255);
    private static readonly Color ColorInterruptor = new Color32(255, 190, 91, 255);
    private static readonly Color ColorSalida = new Color32(143, 230, 148, 255);
    private static readonly Color Borde = new Color32(169, 135, 82, 215);
    private static readonly Color Fondo = new Color32(17, 28, 37, 195);

    private GameObject lienzo;
    private RectTransform contenido;
    private RectTransform marcadorJugador;
    private Vector2 minimo;
    private Vector2 tamano;
    private readonly List<Texture2D> texturas = new List<Texture2D>();
    private readonly List<Sprite> sprites = new List<Sprite>();
    private Sprite circulo, rombo, salida;

    private void Start()
    {
        var mapas = new List<Tilemap>();
        foreach (var mapa in FindObjectsByType<Tilemap>(FindObjectsSortMode.None))
            if (mapa.gameObject.scene == gameObject.scene &&
                mapa.GetComponent<TilemapCollider2D>() != null &&
                mapa.cellBounds.size.x > 0 && mapa.cellBounds.size.y > 0)
                mapas.Add(mapa);

        if (mapas.Count == 0) return;
        bool primero = true;
        Vector2 maximo = Vector2.zero;
        foreach (var mapa in mapas)
        {
            Vector2 a = mapa.CellToWorld(mapa.cellBounds.min);
            Vector2 b = mapa.CellToWorld(mapa.cellBounds.max);
            Vector2 bajo = Vector2.Min(a, b), alto = Vector2.Max(a, b);
            if (primero) { minimo = bajo; maximo = alto; primero = false; }
            else { minimo = Vector2.Min(minimo, bajo); maximo = Vector2.Max(maximo, alto); }
        }
        minimo -= Vector2.one;
        maximo += Vector2.one;
        tamano = maximo - minimo;
        if (tamano.x <= 0 || tamano.y <= 0) return;

        Sprite plano = CrearPlano(mapas);
        circulo = CrearIcono(0);
        rombo = CrearIcono(1);
        salida = CrearIcono(2);

        lienzo = new GameObject("HUD minimapa", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        var canvas = lienzo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 900;
        var escala = lienzo.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1920, 1080);
        escala.matchWidthOrHeight = .5f;

        var panel = Imagen(lienzo.transform, "Marco", null, Borde, Vector2.zero, new Vector2(Ancho, Alto));
        panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(1, 0);
        panel.anchoredPosition = new Vector2(-24, 24);
        Imagen(panel, "Fondo", null, Fondo, new Vector2(2, 2), new Vector2(Ancho - 4, Alto - 4));
        Texto(panel, "MAPA", new Vector2(12, 192), new Vector2(420, 24), 20, Borde);
        Imagen(panel, "Separador", null, Borde, new Vector2(12, 189), new Vector2(436, 1));
        var area = Imagen(panel, "Plano", null, new Color32(9, 19, 26, 85),
            new Vector2(12, 30), new Vector2(436, 156));
        contenido = Rectangulo(area, "Geometria", new Vector2(3, 3), new Vector2(430, 150));
        Imagen(contenido, "Terreno", plano, Color.white, Vector2.zero, new Vector2(430, 150));

        marcadorJugador = Marcador(circulo, ColorJugador, "Jugador", transform.position);
        var interruptores = FindObjectsByType<InterruptorNivel>(FindObjectsSortMode.None);
        int cantidad = 0;
        foreach (var interruptor in interruptores)
        {
            if (interruptor.gameObject.scene != gameObject.scene) continue;
            Marcador(rombo, ColorInterruptor, "Interruptor", interruptor.transform.position);
            cantidad++;
        }
        foreach (var meta in FindObjectsByType<MetaNivel>(FindObjectsSortMode.None))
            if (meta.gameObject.scene == gameObject.scene)
                Marcador(salida, ColorSalida, "Salida", meta.transform.position);
        foreach (var meta in FindObjectsByType<VictoriaPantalla>(FindObjectsSortMode.None))
            if (meta.gameObject.scene == gameObject.scene)
                Marcador(salida, ColorSalida, "Salida", meta.transform.position);

        Leyenda(panel, circulo, ColorJugador, "Tú", 12);
        if (cantidad > 0)
        {
            Leyenda(panel, rombo, ColorInterruptor, "Interruptor", 110);
            Leyenda(panel, salida, ColorSalida, "Salida", 300);
        }
        else Leyenda(panel, salida, ColorSalida, "Salida", 110);
    }

    private void LateUpdate()
    {
        if (marcadorJugador != null) Posicionar(marcadorJugador, transform.position);
    }

    private Sprite CrearPlano(List<Tilemap> mapas)
    {
        int ancho = Mathf.Clamp(Mathf.CeilToInt(tamano.x * 4), 32, 1024);
        int alto = Mathf.Clamp(Mathf.CeilToInt(tamano.y * 4), 32, 512);
        var pixeles = new Color32[ancho * alto];
        foreach (var mapa in mapas)
        {
            foreach (var celda in mapa.cellBounds.allPositionsWithin)
            {
                if (!mapa.HasTile(celda)) continue;
                Vector2 a = mapa.CellToWorld(celda);
                Vector2 b = mapa.CellToWorld(celda + new Vector3Int(1, 1, 0));
                Vector2 bajo = Vector2.Min(a, b), altoMundo = Vector2.Max(a, b);
                int x0 = Mathf.Clamp(Mathf.RoundToInt((bajo.x - minimo.x) / tamano.x * ancho), 0, ancho - 1);
                int x1 = Mathf.Clamp(Mathf.RoundToInt((altoMundo.x - minimo.x) / tamano.x * ancho), x0 + 1, ancho);
                int y0 = Mathf.Clamp(Mathf.RoundToInt((bajo.y - minimo.y) / tamano.y * alto), 0, alto - 1);
                int y1 = Mathf.Clamp(Mathf.RoundToInt((altoMundo.y - minimo.y) / tamano.y * alto), y0 + 1, alto);
                for (int y = y0; y < y1; y++)
                for (int x = x0; x < x1; x++)
                    pixeles[y * ancho + x] = y == y1 - 1
                        ? new Color32(128, 164, 161, 220)
                        : new Color32(71, 106, 116, 190);
            }
        }
        return CrearSprite(ancho, alto, pixeles);
    }

    private Sprite CrearIcono(int forma)
    {
        const int n = 17;
        var pixeles = new Color32[n * n];
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            int dx = Mathf.Abs(x - 8), dy = Mathf.Abs(y - 8);
            bool dentro = forma == 0 ? dx * dx + dy * dy <= 49 :
                forma == 1 ? dx + dy <= 8 : dx <= 6 && dy <= 6 && (dx >= 4 || dy >= 4);
            if (dentro) pixeles[y * n + x] = new Color32(255, 255, 255, 255);
        }
        return CrearSprite(n, n, pixeles);
    }

    private Sprite CrearSprite(int ancho, int alto, Color32[] pixeles)
    {
        var textura = new Texture2D(ancho, alto, TextureFormat.RGBA32, false);
        textura.filterMode = FilterMode.Point;
        textura.wrapMode = TextureWrapMode.Clamp;
        textura.SetPixels32(pixeles);
        textura.Apply();
        var sprite = Sprite.Create(textura, new Rect(0, 0, ancho, alto), new Vector2(.5f, .5f), 100);
        texturas.Add(textura);
        sprites.Add(sprite);
        return sprite;
    }

    private RectTransform Marcador(Sprite forma, Color color, string nombre, Vector3 mundo)
    {
        var borde = Imagen(contenido, nombre, forma, new Color32(10, 20, 26, 255), Vector2.zero, new Vector2(20, 20));
        borde.pivot = new Vector2(.5f, .5f);
        Imagen(borde, "Color", forma, color, new Vector2(2, 2), new Vector2(16, 16));
        Posicionar(borde, mundo);
        return borde;
    }

    private void Posicionar(RectTransform marcador, Vector3 mundo)
    {
        Vector2 normal = new Vector2((mundo.x - minimo.x) / tamano.x, (mundo.y - minimo.y) / tamano.y);
        marcador.anchoredPosition = new Vector2(Mathf.Clamp01(normal.x) * 430, Mathf.Clamp01(normal.y) * 150);
    }

    private void Leyenda(Transform padre, Sprite forma, Color color, string nombre, float x)
    {
        Imagen(padre, nombre, forma, color, new Vector2(x, 7), new Vector2(18, 18));
        Texto(padre, nombre, new Vector2(x + 23, 4), new Vector2(165, 24), 17, Color.white);
    }

    private static RectTransform Rectangulo(Transform padre, string nombre, Vector2 posicion, Vector2 tam)
    {
        var objeto = new GameObject(nombre, typeof(RectTransform));
        var r = objeto.GetComponent<RectTransform>();
        r.SetParent(padre, false);
        r.anchorMin = r.anchorMax = r.pivot = Vector2.zero;
        r.anchoredPosition = posicion;
        r.sizeDelta = tam;
        return r;
    }

    private static RectTransform Imagen(Transform padre, string nombre, Sprite sprite, Color color, Vector2 pos, Vector2 tam)
    {
        var r = Rectangulo(padre, nombre, pos, tam);
        var imagen = r.gameObject.AddComponent<Image>();
        imagen.sprite = sprite;
        imagen.color = color;
        imagen.raycastTarget = false;
        return r;
    }

    private static void Texto(Transform padre, string texto, Vector2 pos, Vector2 tam, float fuente, Color color)
    {
        var r = Rectangulo(padre, texto, pos, tam);
        var t = r.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = texto;
        t.fontSize = fuente;
        t.color = color;
        t.alignment = TextAlignmentOptions.MidlineLeft;
        t.raycastTarget = false;

    }

    private void OnDestroy()
    {
        if (lienzo != null) Destroy(lienzo);
        foreach (var sprite in sprites) if (sprite != null) Destroy(sprite);
        foreach (var textura in texturas) if (textura != null) Destroy(textura);
    }
}

