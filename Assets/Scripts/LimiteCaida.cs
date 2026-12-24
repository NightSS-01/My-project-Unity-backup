using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class LimiteCaida : MonoBehaviour
{
    [SerializeField] private float alturaMinima = -8f;
    private PlayerController jugador;

    private void Awake()
    {
        jugador = GetComponent<PlayerController>();
    }

    private void Update()
    {
        if (transform.position.y >= alturaMinima) return;
        jugador.MorirPorCaida();
        enabled = false;
    }
}
