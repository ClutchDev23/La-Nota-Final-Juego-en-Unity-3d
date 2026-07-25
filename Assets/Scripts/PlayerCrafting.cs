using UnityEngine;

public class PlayerCrafting : MonoBehaviour
{
    public InventarioManager inventario;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Botella") || other.CompareTag("Trapo"))
        {
            RecogerObjeto(other.gameObject);
        }
    }

    void RecogerObjeto(GameObject objeto)
    {
        if (inventario == null)
        {
            Debug.LogError("¡Asigna el InventarioManager en PlayerCrafting!");
            return;
        }

        if (objeto.CompareTag("Botella"))
        {
            inventario.AgregarBotella();
        }
        else if (objeto.CompareTag("Trapo"))
        {
            inventario.AgregarTrapo();
        }

        Destroy(objeto);
    }
}