using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public float tiempoInicial = 60f;
    private float tiempoActual;

    public TextMeshProUGUI textoTimer;
    public TextMeshProUGUI textoGanar;
    public TextMeshProUGUI textoPerder;

    public bool ultimoNivel = false;

    private bool juegoTerminado = false;

    void Start()
    {
        tiempoActual = tiempoInicial;

        if (textoGanar != null)
            textoGanar.text = "";

        if (textoPerder != null)
            textoPerder.text = "";
    }

    void Update()
    {
        if (juegoTerminado)
            return;

        tiempoActual -= Time.deltaTime;

        if (textoTimer != null)
            textoTimer.text = "Tiempo: " + Mathf.CeilToInt(tiempoActual).ToString();

        if (tiempoActual <= 0)
        {
            PerderJuego();
        }
    }

    public void GanarJuego()
    {
        if (juegoTerminado)
            return;

        juegoTerminado = true;

        if (textoGanar != null)
            textoGanar.text = "¡Ganaste!";

        StartCoroutine(SiguienteEscena());
    }

    public void PerderJuego()
    {
        if (juegoTerminado)
            return;

        juegoTerminado = true;

        if (textoPerder != null)
            textoPerder.text = "¡Perdiste!";

        StartCoroutine(VolverAlMenu());
    }

    IEnumerator SiguienteEscena()
    {
        yield return new WaitForSeconds(5f);

        if (ultimoNivel)
        {
            SceneManager.LoadScene("MenuPrincipal");
        }
        else
        {
            int escenaActual = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(escenaActual + 1);
        }
    }

    IEnumerator VolverAlMenu()
    {
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene("MenuPrincipal");
    }
}