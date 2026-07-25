using UnityEngine;
using TMPro;

public class ComputadoraNotas : MonoBehaviour
{
    [Header("UI Pantallas de Notas")]
    public GameObject panelDesaprobado;
    public GameObject panelAprobado;
    public GameObject textoInteractuar;
    public TextMeshProUGUI textoMision;

    [Header("Configuración")]
    public float distanciaInteraccion = 2.5f;
    public Transform jugador;
    public GameObject objetoProfe; // El Profe fuera del salón

    private int estado = 0;

    void Start()
    {
        if (panelDesaprobado) panelDesaprobado.SetActive(false);
        if (panelAprobado) panelAprobado.SetActive(false);
        if (textoInteractuar) textoInteractuar.SetActive(false);

        // Asegura que el profesor empiece oculto
        if (objetoProfe != null)
        {
            objetoProfe.SetActive(false);
        }
    }

    void Update()
    {
        if (jugador == null || estado == 3) return;

        float distancia = Vector3.Distance(transform.position, jugador.position);

        if (estado == 0)
        {
            if (distancia <= distanciaInteraccion)
            {
                if (textoInteractuar) textoInteractuar.SetActive(true);

                if (Input.GetKeyDown(KeyCode.E))
                {
                    AbrirPantallaDesaprobado();
                }
            }
            else
            {
                if (textoInteractuar) textoInteractuar.SetActive(false);
            }
        }
        else if (estado == 1)
        {
            if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space))
            {
                CambiarANotasAprobadas();
            }
        }
        else if (estado == 2)
        {
            if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space))
            {
                CerrarYActivarMision();
            }
        }
    }

    void AbrirPantallaDesaprobado()
    {
        estado = 1;
        if (textoInteractuar) textoInteractuar.SetActive(false);
        if (panelDesaprobado) panelDesaprobado.SetActive(true);
    }

    void CambiarANotasAprobadas()
    {
        estado = 2;
        if (panelDesaprobado) panelDesaprobado.SetActive(false);
        if (panelAprobado) panelAprobado.SetActive(true);
    }

    void CerrarYActivarMision()
    {
        estado = 3;
        if (panelAprobado) panelAprobado.SetActive(false);

        if (textoMision != null)
        {
            textoMision.text = "OBJETIVO: ¡Escapa de la universidad!";
        }

        // Activa al profesor y manda la orden de perseguir
        if (objetoProfe != null)
        {
            objetoProfe.SetActive(true);

            // Busca el nuevo script ProfesorPersigue y arranca la persecución
            ProfesorPersigue profeScript = objetoProfe.GetComponent<ProfesorPersigue>();
            if (profeScript != null)
            {
                profeScript.IniciarPersecucion();
            }
        }

        Debug.Log("¡Notas cambiadas! El profesor viene por ti.");
    }
}