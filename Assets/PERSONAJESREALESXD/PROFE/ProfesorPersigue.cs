using UnityEngine;

public class ProfesorPersigue : MonoBehaviour
{
    [Header("Objetivos")]
    public Transform jugador;             // Tu personaje (HUBERT4)
    public GameObject pantallaGameOver;   // El Panel de Game Over

    [Header("Ajustes de Persecución")]
    public float velocidad = 5f;          // Velocidad del profesor
    public float distanciaAtrapado = 1.5f; // Distancia para activar Game Over

    [Header("Ajuste de Suelo")]
    public LayerMask capaSuelo;           // Asigna aquí la capa del piso/escaleras
    public float alturaOffset = 0f;       // Ajuste fino si se sigue hundiendo un poco

    private bool persiguiendo = false;
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void IniciarPersecucion()
    {
        persiguiendo = true;

        if (animator != null)
        {
            animator.SetBool("estaCaminando", true);
        }
    }

    void Update()
    {
        if (!persiguiendo || jugador == null) return;

        // 1. Moverse horizontalmente hacia la posición del jugador
        Vector3 posicionObjetivo = new Vector3(jugador.position.x, transform.position.y, jugador.position.z);

        transform.LookAt(posicionObjetivo);
        transform.position = Vector3.MoveTowards(transform.position, posicionObjetivo, velocidad * Time.deltaTime);

        // 2. DETECTAR PISO/ESCALERAS: Lanzamos un rayo hacia abajo para ajustar la altura 'Y'
        RaycastHit hit;
        // Lanza un rayo desde 2 metros arriba de la cintura hacia abajo
        if (Physics.Raycast(transform.position + Vector3.up * 2f, Vector3.down, out hit, 10f))
        {
            // Ajusta la altura exacta del suelo en ese punto
            Vector3 posicionConPiso = transform.position;
            posicionConPiso.y = hit.point.y + alturaOffset;
            transform.position = posicionConPiso;
        }

        // 3. Comprobar si te atrapó
        float distancia = Vector3.Distance(transform.position, jugador.position);
        if (distancia <= distanciaAtrapado)
        {
            AtraparJugador();
        }
    }

    void AtraparJugador()
    {
        persiguiendo = false;

        if (animator != null)
        {
            animator.SetBool("estaCaminando", false);
        }

        if (pantallaGameOver != null)
        {
            pantallaGameOver.SetActive(true);
        }

        Time.timeScale = 0f;
        Debug.Log("¡El profesor te ha atrapado!");
    }
}