using System.Collections;
using UnityEngine;

public class CinematicaProfe : MonoBehaviour
{
    [Header("Cámaras")]
    public Camera camaraPrincipalJuego; // Tu cámara de gameplay
    public GameObject camaraProfe;        // Cámara enfocando al Profe
    public GameObject camaraMiCara;       // Cámara enfocando a tu personaje

    [Header("Tiempos de Tomas (Segundos)")]
    public float tiempoEnfoqueProfe = 2.5f;
    public float tiempoEnfoqueMiCara = 2.0f;

    [Header("Referencias de Personajes")]
    public MonoBehaviour scriptMovimientoJugador; // Tu script de movimiento
    public GuardiaAI scriptIAProfe;              // El script GuardiaAI del Profe

    private bool cinematicaActivada = false;

    private void OnTriggerEnter(Collider other)
    {
        // Verifica si quien cruza es el jugador
        if (other.CompareTag("Player") && !cinematicaActivada)
        {
            cinematicaActivada = true;
            StartCoroutine(EjecutarCinematica());
        }
    }

    IEnumerator EjecutarCinematica()
    {
        // 1. Congelar al jugador
        if (scriptMovimientoJugador != null) scriptMovimientoJugador.enabled = false;

        // 2. Apagar cámara de juego y activar la del Profe
        if (camaraPrincipalJuego) camaraPrincipalJuego.gameObject.SetActive(false);
        if (camaraProfe) camaraProfe.SetActive(true);

        yield return new WaitForSeconds(tiempoEnfoqueProfe);

        // 3. Cambiar cámara a tu cara
        if (camaraProfe) camaraProfe.SetActive(false);
        if (camaraMiCara) camaraMiCara.SetActive(true);

        yield return new WaitForSeconds(tiempoEnfoqueMiCara);

        // 4. Volver a la cámara principal
        if (camaraMiCara) camaraMiCara.SetActive(false);
        if (camaraPrincipalJuego) camaraPrincipalJuego.gameObject.SetActive(true);

        // 5. Devolver control y activar persecución
        if (scriptMovimientoJugador != null) scriptMovimientoJugador.enabled = true;
        if (scriptIAProfe != null) scriptIAProfe.enabled = true;

        // Desactivar el trigger para no repetirlo
        gameObject.SetActive(false);
    }
}