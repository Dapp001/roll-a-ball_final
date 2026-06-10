using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class JugadorController : MonoBehaviour
{
    private Rigidbody rb;
    private int contador;

    public float velocidad;
    public TextMeshProUGUI textoContador;
    public int totalColeccionables = 12;

    public GameManager gameManager;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        contador = 0;
        SetTextoContador();
    }

    void FixedUpdate()
    {
        float movimientoH = Input.GetAxis("Horizontal");
        float movimientoV = Input.GetAxis("Vertical");

        Vector3 movimiento = new Vector3(movimientoH, 0.0f, movimientoV);

        rb.AddForce(movimiento * velocidad);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Coleccionable"))
        {
            other.gameObject.SetActive(false);
            contador++;
            SetTextoContador();

            if (contador >= totalColeccionables)
            {
                gameManager.GanarJuego();
            }
        }
        if (other.gameObject.CompareTag("Obstaculo"))
        {
            gameManager.PerderJuego();
        }
    }

    void SetTextoContador()
    {
        textoContador.text = "Contador: " + contador.ToString();
    }
}