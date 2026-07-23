using UnityEngine;
using TMPro;

public class InventarioManager : MonoBehaviour
{
    [Header("Inventario")]
    public bool tieneBotella = false;
    public bool tieneTrapo = false;
    public bool tienePanoDesmayador = false;

    [Header("UI - Mensaje / Indicador")]
    public TMP_Text textoEstado; // Un texto pequeño en pantalla que avise qué tenemos

    private void Start()
    {
        ActualizarUI("Busca la botella y el trapo...");
    }

    public void AgregarBotella()
    {
        tieneBotella = true;
        Debug.Log("¡Botella obtenida!");
        VerificarCombinacionAutomatica();
    }

    public void AgregarTrapo()
    {
        tieneTrapo = true;
        Debug.Log("¡Trapo obtenido!");
        VerificarCombinacionAutomatica();
    }

    // Comprueba en automático si ya tienes los 2 objetos
    private void VerificarCombinacionAutomatica()
    {
        if (tieneBotella && tieneTrapo && !tienePanoDesmayador)
        {
            // Se consumen los objetos individuales
            tieneBotella = false;
            tieneTrapo = false;

            // Se obtiene el producto final
            tienePanoDesmayador = true;

            Debug.Log("¡COMBINACIÓN AUTOMÁTICA! Has obtenido el Paño Desmayador.");

            // Cambiamos el texto al nuevo objetivo de la misión:
            ActualizarUI("Objetivo: Desmalla al guardia sin que te vea");
        }
        else if (tieneBotella && !tienePanoDesmayador)
        {
            ActualizarUI("Tienes: Botella (Te falta el Trapo)");
        }
        else if (tieneTrapo && !tienePanoDesmayador)
        {
            ActualizarUI("Tienes: Trapo (Te falta la Botella)");
        }
    }

    public void ActualizarUI(string mensaje)
    {
        if (textoEstado != null)
        {
            textoEstado.text = mensaje;
        }
    }
}