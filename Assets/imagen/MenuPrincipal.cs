using UnityEngine;

public class MenuLobby : MonoBehaviour
{
    [Header("Paneles UI")]
    public GameObject canvasDelMenu;
    public GameObject panelCreditos;

    void Start()
    {
        // Esto asegura que, apenas inicie la escena, el cursor SÍ se vea para poder hacer clic en el menú
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void Jugar()
    {
        if (canvasDelMenu != null)
        {
            canvasDelMenu.SetActive(false);
        }

        // Esto oculta el cursor y lo bloquea en el centro para que puedas mover tu cámara cómodamente
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void MostrarCreditos()
    {
        if (panelCreditos != null)
        {
            panelCreditos.SetActive(true);
        }
    }

    public void OcultarCreditos()
    {
        if (panelCreditos != null)
        {
            panelCreditos.SetActive(false);
        }
    }

    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}