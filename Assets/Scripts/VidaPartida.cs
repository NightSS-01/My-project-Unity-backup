using UnityEngine;

public static class VidaPartida
{
    private static int? vidaPendiente;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reiniciar()
    {
        vidaPendiente = null;
    }

    public static void Guardar(int vida)
    {
        vidaPendiente = Mathf.Max(0, vida);
    }

    public static int Consumir(int vidaMaxima)
    {
        int maximo = Mathf.Max(1, vidaMaxima);
        int vida = vidaPendiente.HasValue ? Mathf.Clamp(vidaPendiente.Value, 0, maximo) : maximo;
        vidaPendiente = null;
        return vida;
    }
}
