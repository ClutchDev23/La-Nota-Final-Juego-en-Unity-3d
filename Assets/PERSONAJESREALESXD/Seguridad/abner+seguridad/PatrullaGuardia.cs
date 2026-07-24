using UnityEngine;

public class PatrullaGuardia : MonoBehaviour
{
    [Header("Ruta del Guardia")]
    public Transform[] puntosDeRuta;
    public float velocidadPatrulla = 2f;
    private int indiceActual = 0;

    [Header("Configuración de Persecución")]
    public Transform jugador;
    public float distanciaDeteccion = 10f;
    public float velocidadPersecucion = 3.5f;

    [Header("Configuración de Game Over")]
    public GameObject pantallaGameOver;

    private Animator anim;
    private Rigidbody rb;
    private bool juegoTerminado = false;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            // Evitamos que las físicas roten al personaje de forma extraña
            rb.freezeRotation = true;
        }

        if (pantallaGameOver != null)
        {
            pantallaGameOver.SetActive(false);
        }
    }

    void Update()
    {
        if (juegoTerminado) return;

        // 1. Revisar si debe perseguir al jugador primero
        if (jugador != null)
        {
            float distanciaAlJugador = Vector3.Distance(transform.position, jugador.position);

            if (distanciaAlJugador <= distanciaDeteccion)
            {
                MoverHacia(jugador.position, velocidadPersecucion);
                ActualizarAnimacion(velocidadPersecucion);
                return;
            }
        }

        // 2. Si no persigue, patrullar por los puntos de ruta
        if (puntosDeRuta != null && puntosDeRuta.Length > 0)
        {
            Transform puntoDestino = puntosDeRuta[indiceActual];

            // Verificamos si ya llegó al punto actual
            if (Vector3.Distance(transform.position, puntoDestino.position) < 1.5f)
            {
                indiceActual = (indiceActual + 1) % puntosDeRuta.Length;
                puntoDestino = puntosDeRuta[indiceActual];
            }

            MoverHacia(puntoDestino.position, velocidadPatrulla);
            ActualizarAnimacion(velocidadPatrulla);
        }
        else
        {
            ActualizarAnimacion(0f);
        }
    }

    void MoverHacia(Vector3 destino, float velocidad)
    {
        // Mantener la altura actual para que no se hunda ni flote
        destino.y = transform.position.y;

        // Rotar hacia el objetivo suavemente
        Vector3 direccion = (destino - transform.position).normalized;
        if (direccion != Vector3.zero)
        {
            Quaternion rotacionDeseada = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionDeseada, Time.deltaTime * 5f);
        }

        // Mover usando Rigidbody para respetar las físicas y el suelo
        Vector3 nuevaPosicion = Vector3.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);
        if (rb != null)
        {
            rb.MovePosition(nuevaPosicion);
        }
        else
        {
            transform.position = nuevaPosicion;
        }
    }

    void ActualizarAnimacion(float velocidadMovimiento)
    {
        if (anim != null)
        {
            anim.SetFloat("Velocidad", velocidadMovimiento);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ActivarGameOver();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ActivarGameOver();
        }
    }

    void ActivarGameOver()
    {
        juegoTerminado = true;

        if (anim != null)
        {
            anim.SetFloat("Velocidad", 0);
        }

        if (pantallaGameOver != null)
        {
            pantallaGameOver.SetActive(true);
        }
    }
}