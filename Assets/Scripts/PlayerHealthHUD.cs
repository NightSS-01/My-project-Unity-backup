using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerController))]
public class PlayerHealthHUD : MonoBehaviour
{
    private PlayerController jugador;
    private GameObject lienzo;
    private Image[] corazones;
    private Texture2D texturaLlena, texturaVacia;
    private Sprite lleno, vacio;
    private int vidaMaxima;
    private int ultimaVida = -1;

    private static readonly string[] Dibujo = {
        "................",
        ".###......###...",
        ".#WW#....#LLL#..",
        "#WLLR#..#LRRRR#.",
        "#WLRRR##RRRRRRD#",
        "#LRRRRRRRRRRRRD#",
        "#RRRRRRRRRRRRRD#",
        "#RRRRRRRRRRRRRD#",
        ".#RRRRRRRRRRRD#.",
        "..#RRRRRRRRRD#..",
        "...#RRRRRRRD#...",
        "....#RRRRRD#....",
        ".....#RRRD#.....",
        "......#RD#......",
        ".......##.......",
        "................"
    };

    private void Awake()
    {
        jugador = GetComponent<PlayerController>();
        vidaMaxima = Mathf.Max(1, jugador.vidaMaxima);
    }

    private void Start()
    {
        lleno = CrearCorazon(true, out texturaLlena);
        vacio = CrearCorazon(false, out texturaVacia);
        lienzo = new GameObject("HUD de vida", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        Canvas canvas = lienzo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;
        CanvasScaler escala = lienzo.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1920, 1080);
        escala.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        escala.matchWidthOrHeight = 0.5f;

        corazones = new Image[vidaMaxima];
        for (int i = 0; i < corazones.Length; i++)
        {
            GameObject objeto = new GameObject("Corazón " + (i + 1), typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            RectTransform rect = objeto.GetComponent<RectTransform>();
            rect.SetParent(lienzo.transform, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(24 + i * 50, -24);
            rect.sizeDelta = new Vector2(44, 44);
            Image imagen = objeto.GetComponent<Image>();
            imagen.raycastTarget = false;
            imagen.preserveAspect = true;
            corazones[i] = imagen;
        }
        ActualizarCorazones();
    }

    private void LateUpdate()
    {
        if (corazones != null && jugador.vida != ultimaVida)
            ActualizarCorazones();
    }

    private void ActualizarCorazones()
    {
        ultimaVida = jugador.vida;
        for (int i = 0; i < corazones.Length; i++)
            corazones[i].sprite = i < Mathf.Clamp(ultimaVida, 0, vidaMaxima) ? lleno : vacio;
    }

    private static Sprite CrearCorazon(bool completo, out Texture2D textura)
    {
        textura = new Texture2D(16, 16, TextureFormat.RGBA32, false);
        textura.filterMode = FilterMode.Point;
        textura.wrapMode = TextureWrapMode.Clamp;
        Color32[] pixeles = new Color32[256];
        for (int y = 0; y < 16; y++)
        for (int x = 0; x < 16; x++)
        {
            Color32 color;
            char punto = Dibujo[y][x];
            if (punto == '.') color = new Color32(0, 0, 0, 0);
            else if (punto == '#') color = new Color32(30, 20, 34, 255);
            else if (!completo) color = punto == 'W' || punto == 'L'
                ? new Color32(88, 76, 91, 255) : new Color32(55, 45, 61, 255);
            else if (punto == 'W') color = new Color32(255, 225, 205, 255);
            else if (punto == 'L') color = new Color32(255, 113, 105, 255);
            else if (punto == 'D') color = new Color32(143, 37, 66, 255);
            else color = new Color32(222, 57, 77, 255);
            pixeles[(15 - y) * 16 + x] = color;
        }
        textura.SetPixels32(pixeles);
        textura.Apply();
        return Sprite.Create(textura, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16);
    }

    private void OnDestroy()
    {
        if (lienzo != null) Destroy(lienzo);
        if (lleno != null) Destroy(lleno);
        if (vacio != null) Destroy(vacio);
        if (texturaLlena != null) Destroy(texturaLlena);
        if (texturaVacia != null) Destroy(texturaVacia);
    }
}
