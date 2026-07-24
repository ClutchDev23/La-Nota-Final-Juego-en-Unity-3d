using UnityEngine;
using UnityEngine.SceneManagement; // <-- IMPORTANTE

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI Game Over")]
    public GameObject panelGameOver;

    void Awake()
    {
        if (instance == null) instance = this;
    }

    public void Derrota()
    {
        if (panelGameOver != null) panelGameOver.SetActive(true);
        Time.timeScale = 0f; // Pausa el juego

        // ¡AQUÍ ESTÁ LA SOLUCIÓN! Esto hace que el ratón aparezca y se pueda usar
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    // ESTA ES LA FUNCIÓN DEL BOTÓN
    public void ReiniciarNivel()
    {
        Time.timeScale = 1f; // Reanuda el tiempo OBLIGATORIAMENTE
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // Recarga la escena
    }
}