using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    public float velocidadMovimiento = 5f;
    public float direccionMovimiento;
    public bool mirandoDerecha = true;
    private InputAction moverAction;
    private InputAction saltarAction;
    private InputAction atacarAction;
    public LayerMask layerSuelo;
    public Transform controlSuelo;
    public float rangoColision = 0.2f;
    public float velocidadSalto = 600.0f;
    public bool puedoSaltar;
    private Animator anim;
    private PlayerCrouch crouch;
    // variables ataque
    public GameObject puntoAtaque;
    private Vector3 posicionAtaqueOriginal;


    private void Awake()
    {
        vida = VidaPartida.Consumir(vidaMaxima);
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        crouch = GetComponent<PlayerCrouch>();
        if (puntoAtaque != null) posicionAtaqueOriginal = puntoAtaque.transform.localPosition;
        sprite = GetComponentInChildren<SpriteRenderer>(); 
        colorOriginal = sprite.color;
        moverAction = InputSystem.actions.FindAction("Move");
        saltarAction = InputSystem.actions.FindAction("Jump");
        atacarAction = InputSystem.actions.FindAction("Attack");
    }

    private void Caminar()
    {
        if (!repelido)
        {
            rb.linearVelocity = new Vector2(direccionMovimiento * velocidadMovimiento,
                                            rb.linearVelocity.y);
        }
        if (rb.linearVelocity != Vector2.zero)
        {
            if (!puedoSaltar)
            {
                anim.SetBool("Jumping", true);
            }

            if (!atacando)
            {
                if (direccionMovimiento > 0 && mirandoDerecha == false)
                {
                    Voltear();
                }
                else if (direccionMovimiento < 0 && mirandoDerecha == true)
                {
                Voltear();
                }
            }
        }
        anim.SetFloat("Speed", Mathf.Abs(direccionMovimiento));
        if (Mathf.Abs(direccionMovimiento) > .1f && puedoSaltar && !repelido)
        {
            if (Time.time >= siguientePaso)
            {
                AudioJuego.Efecto(SonidoJuego.Paso);
                siguientePaso = Time.time + .34f;
            }
        }
        else siguientePaso = 0;
    }

    private void Movimiento()
    {
        if (crouch != null && crouch.Agachado && !atacando)
        {
            float horizontal = moverAction.ReadValue<Vector2>().x;
            if ((horizontal > 0.1f && !mirandoDerecha) || (horizontal < -0.1f && mirandoDerecha))
                Voltear();
        }
        direccionMovimiento = crouch != null && crouch.Agachado ? 0f : moverAction.ReadValue<Vector2>().x;
        Caminar();

        if (puedoSaltar && (crouch == null || !crouch.Agachado))
        {
            if (saltarAction.WasPressedThisFrame())
            {
                rb.AddForce(new Vector2(0, velocidadSalto));
                AudioJuego.Efecto(SonidoJuego.Salto);
            }
        }

        if (!puedoSaltar)
        {
            anim.SetFloat("velocidadVertical", rb.linearVelocity.y);
        }
        else
        {
            if (rb.linearVelocity.y < 0)
            {
                anim.SetBool("Jumping", false);
            }
        }
    }

    private void enSuelo()
    {
        puedoSaltar = Physics2D.OverlapCircle(controlSuelo.position, rangoColision, layerSuelo);
    }

    private void Voltear()
    {
        mirandoDerecha = !mirandoDerecha;
        transform.localScale = new Vector2(transform.localScale.x * -1, transform.localScale.y);
    }

    private void OnDrawGizmosSelected()
    {
        if (controlSuelo == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(controlSuelo.position, rangoColision);
    }

    [Header("Ataque")]
    public float duracionAtaque = 0.5f;
    private bool atacando = false;
    private float tiempoAtaque;

    [Header("Vida")]
    [Min(1)] public int vidaMaxima = 3;
    public int vida = 3;
    public float fuerzaRepulsion = 6f;
    public float impulsoVertical = 0.6f;
    public float tiempoRepulsion = 0.25f;
    public float tiempoInvulnerable = 1f;
    public float intervaloParpadeo = 0.08f;

    private SpriteRenderer sprite;
    private Color colorOriginal;
    private bool invulnerable = false;
    private bool repelido = false;
    private float siguientePaso;

    private void Atacar()
    {
        if (atacando)
        {
            tiempoAtaque = tiempoAtaque - Time.deltaTime;

            if (tiempoAtaque <= 0f)
            {
                atacando = false;
                anim.SetBool("CrouchAttacking", false);
            }
            return;
        }

        if (atacarAction.WasPressedThisFrame())
        {
            atacando = true;
            AudioJuego.Efecto(SonidoJuego.Ataque);
            tiempoAtaque = duracionAtaque;
            if (crouch != null && crouch.Agachado)
            {
                anim.SetBool("CrouchAttacking", true);
                anim.SetTrigger("atacarAgachado");
            }
            else anim.SetTrigger("atacar");
        }
    }

    private void OnCollisionStay2D(Collision2D colision)
    {
        if (colision.gameObject.CompareTag("Enemigo"))
        {
            RecibirDanio(1, colision.transform.position);
        }
    }

    public void RecibirDanio(int danio, Vector2 origenGolpe)
    {
        if (invulnerable) return;

        vida = Mathf.Max(0, vida - Mathf.Max(0, danio));
        if (vida > 0) AudioJuego.Efecto(SonidoJuego.Danio);

        Vector2 direccion = ((Vector2)transform.position - origenGolpe).normalized;
        direccion = new Vector2(direccion.x, impulsoVertical);
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(direccion * fuerzaRepulsion, ForceMode2D.Impulse);

        if (vida <= 0)
        {
            Morir();
        }
        else
        {
            StartCoroutine(Repulsion());
            StartCoroutine(Parpadear());
        }
    }

    private IEnumerator Repulsion()
    {
        repelido = true;
        yield return new WaitForSeconds(tiempoRepulsion);
        repelido = false;
    }

    private IEnumerator Parpadear()
    {
        invulnerable = true;
        float tiempo = 0f;

        while (tiempo < tiempoInvulnerable)
        {
            sprite.color = new Color(colorOriginal.r, colorOriginal.g,
                                     colorOriginal.b, 0.3f);
            yield return new WaitForSeconds(intervaloParpadeo);
            sprite.color = colorOriginal;
            yield return new WaitForSeconds(intervaloParpadeo);
            tiempo = tiempo + intervaloParpadeo * 2f;
        }

        sprite.color = colorOriginal;
        invulnerable = false;
    }

    public string escenaDerrota = "GameOver";

    public void MorirPorCaida()
    {
        if (vida <= 0) return;
        vida = 0;
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        Morir();
    }

    private void Morir()
    {
        AudioJuego.EfectoTransicion(SonidoJuego.Muerte);
        invulnerable = true;
        sprite.color = colorOriginal;
        Invoke("CargarDerrota", 1f);
    }

    private void CargarDerrota()
    {
        SceneManager.LoadScene(escenaDerrota);
    }

    public void ActivarHitbox()
    {
        if (crouch != null && crouch.Agachado)
            puntoAtaque.transform.localPosition = posicionAtaqueOriginal + new Vector3(0.045f, -0.12f, 0f);
        puntoAtaque.SetActive(true);
    }

    public void DesactivarHitbox()
    {
        puntoAtaque.SetActive(false);
        puntoAtaque.transform.localPosition = posicionAtaqueOriginal;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (vida <= 0) return;
        enSuelo();
        if (crouch != null) crouch.Actualizar(puedoSaltar && !repelido, atacando);
        Movimiento();
        Atacar();
    }
}
