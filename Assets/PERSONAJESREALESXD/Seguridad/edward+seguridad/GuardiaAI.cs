using UnityEngine;

public class GuardiaAI : MonoBehaviour
{
    [Header("Puntos de Patrulla")]
    public Transform puntoA;
    public Transform puntoB;

    [Header("Ajustes de Movimiento")]
    public float velocidad = 2.0f;
    public float margenLlegada = 0.2f;

    private Transform destinoActual;
    private Animator anim; // Componente para controlar las animaciones automáticamente

    void Start()
    {
        // Obtener el Animator del guardia
        anim = GetComponent<Animator>();

        // Empieza patrullando hacia el Punto A
        if (puntoA != null)
        {
            destinoActual = puntoA;
        }
    }

    void Update()
    {
        if (destinoActual == null) return;

        // 1. Activar la animación de caminar automáticamente mientras se desplaza
        if (anim != null)
        {
            anim.SetBool("estaCaminando", true);
        }

        // 2. Mover hacia el objetivo manteniendo la altura
        Vector3 objetivoEnPlano = new Vector3(destinoActual.position.x, transform.position.y, destinoActual.position.z);
        transform.position = Vector3.MoveTowards(transform.position, objetivoEnPlano, velocidad * Time.deltaTime);

        // 3. Rotar suavemente hacia la dirección del movimiento
        Vector3 direccion = (objetivoEnPlano - transform.position).normalized;
        if (direccion != Vector3.zero)
        {
            Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo, Time.deltaTime * 5f);
        }

        // 4. Cambiar de destino al alcanzar el punto
        if (Vector3.Distance(transform.position, objetivoEnPlano) <= margenLlegada)
        {
            destinoActual = (destinoActual == puntoA) ? puntoB : puntoA;
        }
    }
}