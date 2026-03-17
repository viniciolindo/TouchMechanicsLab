using System.Collections;
using UnityEngine;

public class FruitSpawner : MonoBehaviour
{
    [Header("Impostazioni Spawner")]
    public GameObject fruitPrefab; // Il Prefab del frutto da lanciare
    public float minDelay = 0.5f;  // Tempo minimo tra un lancio e l'altro
    public float maxDelay = 2.0f;  // Tempo massimo

    [Header("Impostazioni Fisica")]
    public float upwardForceMin = 12f; // Forza del salto minima
    public float upwardForceMax = 16f; // Forza del salto massima

    void Start()
    {
        // Avvia il ciclo infinito di lancio appena inizia il gioco
        StartCoroutine(SpawnFruits());
    }

    IEnumerator SpawnFruits()
    {
        while (true) // Ciclo infinito
        {
            // 1. Aspetta un tempo casuale
            float delay = Random.Range(minDelay, maxDelay);
            yield return new WaitForSeconds(delay);

            // 2. Posizione di partenza (con un po' di variazione sull'asse X)
            Vector2 spawnPosition = transform.position;
            spawnPosition.x += Random.Range(-2f, 2f); // Destra o sinistra casuale

            // 3. Crea il frutto nella scena
            GameObject spawnedFruit = Instantiate(fruitPrefab, spawnPosition, Quaternion.identity);

            // 4. Dagli una bella spinta verso l'alto!
            Rigidbody2D rb = spawnedFruit.GetComponent<Rigidbody2D>();

            // Forza verticale (salto)
            float jumpForce = Random.Range(upwardForceMin, upwardForceMax);
            rb.AddForce(transform.up * jumpForce, ForceMode2D.Impulse);

            // 5. Il trucco per il "Fake 3D": diamogli una rotazione casuale
            rb.AddTorque(Random.Range(-5f, 5f), ForceMode2D.Impulse);

            // 6. Pulizia: distrugge il frutto dopo 5 secondi se non viene tagliato
            Destroy(spawnedFruit, 5f);
        }
    }
}