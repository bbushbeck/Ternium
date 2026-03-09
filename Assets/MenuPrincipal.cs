using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public void Jugar()
    {
        SceneManager.LoadScene("Simulador");
    }

    public void Configuracion()
    {
        SceneManager.LoadScene("Configuracion");
    }

    public void Salir()
    {
        Application.Quit();
        Debug.Log("Saliendo del juego");
    }
}
