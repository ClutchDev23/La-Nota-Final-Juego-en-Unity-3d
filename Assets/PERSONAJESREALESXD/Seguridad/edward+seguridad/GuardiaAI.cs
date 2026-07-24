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
        // Si ya se desmayó, no hace nada más
        if (estaDesmayado) return;

        // Revisa si presionas la T cerca de él
        ComprobarTakedown();

        // 1. Animación de caminar
        if (anim != null)
        {
            anim.SetBool("estaCaminando", true);
        }

        // 2. Determinar objetivo (Jugador o Patrulla)
        Vector3 posicionObjetivo;
        float velocidadActual = velocidad;

        if (PuedeVerAlJugador())
        {
            posicionObjetivo = new Vector3(jugador.position.x, transform.position.y, jugador.position.z);
            velocidadActual = velocidadPersecucion;
        }
        else
        {
            if (destinoActual == null) return;
            posicionObjetivo = new Vector3(destinoActual.position.x, transform.position.y, destinoActual.position.z);

            if (Vector3.Distance(transform.position, posicionObjetivo) <= margenLlegada)
            {
                destinoActual = (destinoActual == puntoA) ? puntoB : puntoA;
            }
        }

        // 3. Moverse hacia el objetivo
        transform.position = Vector3.MoveTowards(transform.position, posicionObjetivo, velocidadActual * Time.deltaTime);

        // 4. Rotar hacia la dirección del movimiento
        Vector3 direccion = (posicionObjetivo - transform.position).normalized;
        if (direccion != Vector3.zero)
        {
            Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo, Time.deltaTime * 5f);
        }
    }

    void ComprobarTakedown()
    {
        if (jugador == null) return;

        float distancia = Vector3.Distance(transform.position, jugador.position);

        // Si estás cerca del guardia y presionas la T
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
            anim.SetBool("estaCaminando", false);
            anim.SetTrigger("desmayar"); // ¡AQUÍ ACTIVA LA ANIMACIÓN QUE CONFIGURASTE!
        }

        // Desactiva el collider para que no choques con su cuerpo invisible en el piso
        CapsuleCollider col = GetComponent<CapsuleCollider>();
        if (col != null)
        {
            col.enabled = false;
        }

        Debug.Log("¡Guardia desmayado!");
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
    // Detecta colisiones físicas
    private void OnCollisionEnter(Collision collision)
    {
        // Esto escribirá en la consola CUALQUIER objeto con el que choque el guardia
        Debug.Log("El guardia chocó con: " + collision.gameObject.name + " | Tag: " + collision.gameObject.tag);

        if (!estaDesmayado && collision.gameObject.CompareTag("Player"))
        {
            AtraparJugador();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("El guardia atravesó el Trigger de: " + other.gameObject.name + " | Tag: " + other.gameObject.tag);

        if (!estaDesmayado && other.CompareTag("Player"))
        {
            AtraparJugador();
        }
    }

    void AtraparJugador()
    {
        Debug.Log("¡SE ACTIVÓ ATRAPAR JUGADOR!");

        if (anim != null)
        {
            anim.SetTrigger("atacar");
        }

        if (GameManager.instance != null)
        {
            GameManager.instance.Derrota();
        }
        else
        {
            Debug.LogError("¡ERROR! GameManager.instance es NULL. Revisa tu objeto GameManager en la escena.");
        }
    }
}