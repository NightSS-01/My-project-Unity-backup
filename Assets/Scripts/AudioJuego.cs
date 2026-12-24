using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class AudioJuego : MonoBehaviour
{
    public static AudioJuego Actual { get; private set; }
    [SerializeField] private PerfilAudioZona perfil;
    [SerializeField, Min(0)] private float entrada = 1.2f;
    private AudioSource musica, ambiente, efecto;
    private AudioSource[] espaciales;
    private int siguiente;

    private void Awake()
    {
        Actual = this;
        musica = CrearFuente(false);
        ambiente = CrearFuente(false);
        efecto = CrearFuente(false);
        espaciales = new AudioSource[6];
        for (int i = 0; i < espaciales.Length; i++)
        {
            espaciales[i] = CrearFuente(true);
            espaciales[i].minDistance = 2;
            espaciales[i].maxDistance = 18;
            espaciales[i].rolloffMode = AudioRolloffMode.Linear;
        }
    }

    private AudioSource CrearFuente(bool espacial)
    {
        GameObject objeto = gameObject;
        if (espacial)
        {
            objeto = new GameObject("Efecto espacial");
            objeto.transform.SetParent(transform, false);
        }
        var fuente = objeto.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.spatialBlend = espacial ? 1 : 0;
        fuente.dopplerLevel = 0;
        return fuente;
    }

    private void Start()
    {
        if (perfil == null) return;
        IniciarBucle(musica, perfil.musica);
        IniciarBucle(ambiente, perfil.ambiente);
        StartCoroutine(EntradaSuave());
    }

    private static void IniciarBucle(AudioSource fuente, AudioClip clip)
    {
        if (clip == null) return;
        fuente.clip = clip;
        fuente.loop = true;
        fuente.volume = 0;
        fuente.Play();
    }

    private IEnumerator EntradaSuave()
    {
        float tiempo = 0;
        while (tiempo < entrada)
        {
            tiempo += Time.unscaledDeltaTime;
            AjustarVolumen(Mathf.Clamp01(tiempo / entrada));
            yield return null;
        }
        AjustarVolumen(1);
    }

    private void AjustarVolumen(float factor)
    {
        if (perfil == null) return;
        musica.volume = perfil.volumenMusica * factor;
        ambiente.volume = perfil.volumenAmbiente * factor;
    }

    public static void Efecto(SonidoJuego sonido)
    {
        if (Actual != null) Actual.Reproducir(sonido, null);
    }

    public static void Efecto(SonidoJuego sonido, Vector3 posicion)
    {
        if (Actual != null) Actual.Reproducir(sonido, posicion);
    }

    public static void EfectoTransicion(SonidoJuego sonido)
    {
        if (Actual == null || Actual.perfil == null) return;
        AudioClip clip = Actual.perfil.Obtener(sonido);
        if (clip == null) return;
        var objeto = new GameObject("Audio de transición");
        DontDestroyOnLoad(objeto);
        var fuente = objeto.AddComponent<AudioSource>();
        fuente.spatialBlend = 0;
        fuente.PlayOneShot(clip, Actual.perfil.volumenEfectos);
        Destroy(objeto, clip.length + .1f);
    }

    private void Reproducir(SonidoJuego sonido, Vector3? posicion)
    {
        if (perfil == null) return;
        AudioClip clip = perfil.Obtener(sonido);
        if (clip == null) return;
        AudioSource fuente = efecto;
        if (posicion.HasValue)
        {
            fuente = espaciales[siguiente];
            siguiente = (siguiente + 1) % espaciales.Length;
            fuente.transform.position = posicion.Value;
        }
        fuente.PlayOneShot(clip, perfil.volumenEfectos);
    }

    private void OnDestroy()
    {
        if (Actual == this) Actual = null;
    }
}

