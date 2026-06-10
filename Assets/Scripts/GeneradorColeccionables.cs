using System.Collections.Generic;
using UnityEngine;

public class GeneradorColeccionables : MonoBehaviour
{
    public GameObject[] prefabsColeccionables;
    public int cantidad = 12;

    public float rangoX = 8f;
    public float rangoZ = 8f;
    public float alturaY = 0.5f;

    public float distanciaMinimaEntreColeccionables = 2f;
    public float distanciaMinimaDelJugador = 2f;

    public Transform jugador;

    private List<Vector3> posicionesUsadas = new List<Vector3>();

    void Start()
    {
        GenerarColeccionables();
    }

    void GenerarColeccionables()
    {
        int creados = 0;
        int intentos = 0;

        while (creados < cantidad && intentos < 500)
        {
            intentos++;

            float x = Random.Range(-rangoX, rangoX);
            float z = Random.Range(-rangoZ, rangoZ);

            Vector3 posicion = new Vector3(x, alturaY, z);

            if (PosicionValida(posicion))
            {
                int indice = Random.Range(0, prefabsColeccionables.Length);
                GameObject prefabElegido = prefabsColeccionables[indice];

                GameObject nuevo = Instantiate(
                    prefabElegido,
                    posicion,
                    Quaternion.Euler(45, 45, 45)
                );

                nuevo.transform.SetParent(transform);

                posicionesUsadas.Add(posicion);
                creados++;
            }
        }
    }

    bool PosicionValida(Vector3 posicion)
    {
        if (jugador != null)
        {
            float distanciaJugador = Vector3.Distance(posicion, jugador.position);

            if (distanciaJugador < distanciaMinimaDelJugador)
            {
                return false;
            }
        }

        foreach (Vector3 posicionUsada in posicionesUsadas)
        {
            float distancia = Vector3.Distance(posicion, posicionUsada);

            if (distancia < distanciaMinimaEntreColeccionables)
            {
                return false;
            }
        }

        return true;
    }
}