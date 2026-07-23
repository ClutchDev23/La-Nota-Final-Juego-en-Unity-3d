using UnityEngine;

public class PlayerCrafting : MonoBehaviour
{
    public InventarioManager inventario;
    private GameObject objetoCercano = null;

    void Update()
    {
        if (objetoCercano != null && Input.GetKeyDown(KeyCode.E))
        {
            RecogerObjeto();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Botella") || other.CompareTag("Trapo"))
        {
            objetoCercano = other.gameObject;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == objetoCercano)
        {
            objetoCercano = null;
        }
    }

    void RecogerObjeto()
    {
        if (inventario == null)
        {
            Debug.LogError("¡Asigna el InventarioManager en PlayerCrafting!");
            return;
        }

        if (objetoCercano.CompareTag("Botella"))
        {
            inventario.AgregarBotella();
        }
        else if (objetoCercano.CompareTag("Trapo"))
        {
            inventario.AgregarTrapo();
        }

        Destroy(objetoCercano);
        objetoCercano = null;
    }
}