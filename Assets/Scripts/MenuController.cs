using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void Jugar()
    {
        SceneManager.LoadScene("Nivel_0");
    }

    public void Opciones()
    {
        SceneManager.LoadScene("Opciones");
    }

    public void Salir()
    {
        Application.Quit();
        Debug.Log("Salir del juego");
    }
    
    public void VolverMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }
}