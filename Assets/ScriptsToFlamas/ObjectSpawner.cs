using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    // Array / List (Serializados) : De Tipos de Armas
    public List<TipoDeArma> armas = new List<TipoDeArma>();

    public GameObject tank;

    public float tiempoEntreSpawns = 5;
    private float tiempoDesdeElSpawn;
    // Update is called once per frame
    void Update()
    {
        if (tiempoDesdeElSpawn >= tiempoEntreSpawns)
        {
            SpawnearArmaAleatoria();
            tiempoDesdeElSpawn = 0;
        }
        else
        {
            tiempoDesdeElSpawn += Time.deltaTime;
        }
    }

    private void SpawnearArmaAleatoria()
    {
        // Seleccione un tipo de arma aleatoria de nuestra lista
        int numeroMaximo = armas.Count;
        int randomNumber = Random.Range(0, numeroMaximo);
        TipoDeArma tipoDeArmaGuardada = armas[randomNumber];

        Vector3 posicionDeCreacion = (Vector3)Random.insideUnitCircle + tank.transform.position;
        ArmaToFlama.Spawnear(tipoDeArmaGuardada, posicionDeCreacion, Quaternion.identity);
    }
}
