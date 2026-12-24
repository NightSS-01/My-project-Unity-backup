using UnityEngine;

public enum SonidoJuego
{
    Salto, Ataque, Agacharse, Danio, Muerte, Interruptor, Compuerta, Trampa, Salida, Paso, Interfaz
}

[CreateAssetMenu(menuName = "Audio/Perfil de zona", fileName = "PerfilAudioZona")]
public class PerfilAudioZona : ScriptableObject
{
    [Header("Zona")]
    public string nombreZona;
    public AudioClip musica;
    public AudioClip ambiente;
    [Range(0, 1)] public float volumenMusica = .35f;
    [Range(0, 1)] public float volumenAmbiente = .28f;
    [Range(0, 1)] public float volumenEfectos = .6f;

    [Header("Efectos")]
    public AudioClip salto;
    public AudioClip ataque;
    public AudioClip agacharse;
    public AudioClip danio;
    public AudioClip muerte;
    public AudioClip interruptor;
    public AudioClip compuerta;
    public AudioClip trampa;
    public AudioClip salida;
    public AudioClip paso;
    public AudioClip interfaz;

    public AudioClip Obtener(SonidoJuego sonido)
    {
        switch (sonido)
        {
            case SonidoJuego.Salto: return salto;
            case SonidoJuego.Ataque: return ataque;
            case SonidoJuego.Agacharse: return agacharse;
            case SonidoJuego.Danio: return danio;
            case SonidoJuego.Muerte: return muerte;
            case SonidoJuego.Interruptor: return interruptor;
            case SonidoJuego.Compuerta: return compuerta;
            case SonidoJuego.Trampa: return trampa;
            case SonidoJuego.Salida: return salida;
            case SonidoJuego.Paso: return paso;
            case SonidoJuego.Interfaz: return interfaz;
            default: return null;
        }
    }
}

