using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para manejar escenas

public class CambiarEscena : MonoBehaviour
{
    public string nombreEscena; // Escribe el nombre exacto de la escena en el Inspector

    public void CargarEscena()
    {
        SceneManager.LoadScene(nombreEscena);
    }
}