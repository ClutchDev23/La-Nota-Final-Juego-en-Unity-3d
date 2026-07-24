using UnityEngine;

public class JugadorTakedown : MonoBehaviour
{
    [Header("Inventario")]
    public bool tieneTrapoDesmayador = false; // Se activa cuando crafteas el trapo

    [Header("Ajustes Takedown")]
    public float rangoTakedown = 3.0f;
    public LayerMask capaGuardia; // Para detectar al guardia

    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Al presionar la T
        if (Input.GetKeyDown(KeyCode.T))
        {
            if (tieneTrapoDesmayador)
            {
                IntentarTakedown();
            }
            else
            {
                Debug.Log("¡Necesitas craftear el Trapo Desmayador primero!");
            }
        }
    }

    void IntentarTakedown()
    {
        // Busca si hay un guardia cerca
        Collider[] guardiasCerca = Physics.OverlapSphere(transform.position, rangoTakedown);

        foreach (Collider col in guardiasCerca)
        {
            GuardiaAI guardia = col.GetComponent<GuardiaAI>();

            if (guardia != null && !guardia.estaDesmayado)
            {
                // 1. Ejecuta la animación del jugador
                if (anim != null)
                {
                    anim.SetTrigger("takedown");
                }

                // 2. Ejecuta el desmayo en el guardia
                guardia.DesmayarGuardia();

                // 3. Consume el trapo (pasa a false para que no sea infinito)
                tieneTrapoDesmayador = false;
                Debug.Log("¡Usaste el trapo desmayador!");
                break;
            }
        }
    }

    // Para ver el rango en la vista de escena (circulo rojo)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoTakedown);
    }
}