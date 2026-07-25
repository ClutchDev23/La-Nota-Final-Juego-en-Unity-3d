using UnityEngine;

public class GuardiaAI : MonoBehaviour
{
    [Header("Puntos de Patrulla")]
    public Transform puntoA;
    public Transform puntoB;

    [Header("Detección y Persecución")]
    public Transform jugador;
    public float rangoVision = 15f;
    public float anguloVision = 60f;
    public float velocidadPersecucion = 3.5f;

    [Header("Ajustes de Movimiento")]
    public float velocidad = 2.0f;
    public float margenLlegada = 0.2f;

    [Header("Takedown / Desmayo")]
    public float distanciaTakedown = 3.0f; // Qué tan cerca debes estar para apretar T
    public bool estaDesmayado = false;

    [Header("Interfaz / Game Over")]
    public GameObject pantallaGameOver; // Panel de "TE NOQUEARON"

    private Transform destinoActual;
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();

        if (puntoA != null)
        {
            destinoActual = puntoA;
        }
    }

    void Update()
    {
        // Si ya se desmayó, cancelamos todo el comportamiento
        if (estaDesmayado) return;

        // Revisa si presionas la T cerca de él para desmayarlo
        ComprobarTakedown();

        Vector3 posicionObjetivo;
        float velocidadActual;

        // --- SISTEMA DE DETECCIÓN Y MOVIMIENTO ---
        if (PuedeVerAlJugador())
        {
            // MODO PERSECUCIÓN (VIO AL JUGADOR)
            posicionObjetivo = new Vector3(jugador.position.x, transform.position.y, jugador.position.z);
            velocidadActual = velocidadPersecucion;

            // Transición a animación de Correr
            ActualizarAnimaciones(estaCaminando: false, estaCorriendo: true);
        }
        else
        {
            // MODO PATRULLA / IDLE
            if (destinoActual == null)
            {
                // Si no tiene puntos de patrulla asignados (como el Profe parado fuera del salón), se queda en IDLE
                ActualizarAnimaciones(estaCaminando: false, estaCorriendo: false);
                return;
            }

            posicionObjetivo = new Vector3(destinoActual.position.x, transform.position.y, destinoActual.position.z);
            velocidadActual = velocidad;

            // Animación de Caminar mientras patrulla
            ActualizarAnimaciones(estaCaminando: true, estaCorriendo: false);

            if (Vector3.Distance(transform.position, posicionObjetivo) <= margenLlegada)
            {
                destinoActual = (destinoActual == puntoA) ? puntoB : puntoA;
            }
        }

        // Moverse hacia el objetivo
        transform.position = Vector3.MoveTowards(transform.position, posicionObjetivo, velocidadActual * Time.deltaTime);

        // Rotar hacia la dirección del movimiento
        Vector3 direccion = (posicionObjetivo - transform.position).normalized;
        if (direccion != Vector3.zero)
        {
            Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo, Time.deltaTime * 5f);
        }
    }

    // Método auxiliar para controlar las animaciones de manera limpia
    void ActualizarAnimaciones(bool estaCaminando, bool estaCorriendo)
    {
        if (anim == null) return;

        // Si usas el parámetro "estaCaminando" para patrullas normales
        anim.SetBool("estaCaminando", estaCaminando);

        // Parámetro para activar la animación de CORRER (Profesor / Persecución)
        anim.SetBool("EstaCorriendo", estaCorriendo);
    }

    void ComprobarTakedown()
    {
        if (jugador == null) return;

        float distancia = Vector3.Distance(transform.position, jugador.position);

        if (distancia <= distanciaTakedown && Input.GetKeyDown(KeyCode.T))
        {
            DesmayarGuardia();
        }
    }

    public void DesmayarGuardia()
    {
        estaDesmayado = true;

        if (anim != null)
        {
            ActualizarAnimaciones(false, false);
            anim.SetTrigger("desmayar");
        }

        // Desactiva el collider para no chocar con el personaje en el suelo
        CapsuleCollider col = GetComponent<CapsuleCollider>();
        if (col != null)
        {
            col.enabled = false;
        }

        Debug.Log("¡Enemigo desmayado!");
    }

    bool PuedeVerAlJugador()
    {
        if (jugador == null) return false;

        Vector3 direccionAlJugador = (jugador.position - transform.position);
        float distancia = direccionAlJugador.magnitude;

        if (distancia <= rangoVision)
        {
            float angulo = Vector3.Angle(transform.forward, direccionAlJugador);
            if (angulo <= anguloVision / 2f)
            {
                return true;
            }
        }

        return false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!estaDesmayado && collision.gameObject.CompareTag("Player"))
        {
            AtraparJugador();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!estaDesmayado && other.CompareTag("Player"))
        {
            AtraparJugador();
        }
    }

    void AtraparJugador()
    {
        Debug.Log("¡TE ATRAPARON!");

        if (pantallaGameOver != null)
        {
            pantallaGameOver.SetActive(true);
            Time.timeScale = 0f;
        }

        if (GameManager.instance != null)
        {
            GameManager.instance.Derrota();
        }
    }
}