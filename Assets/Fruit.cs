using UnityEngine;

public class Fruit : MonoBehaviour
{
    [Header("Impostazioni Taglio")]
    public GameObject slicedFruitPrefab; // Inserisci qui il prefab del frutto tagliato

    // Questa funzione scatta in automatico quando un Trigger (la Lama) entra nel Collider
    void OnTriggerEnter2D(Collider2D other)
    {
        // Controlliamo se l'oggetto che ci ha toccato è proprio la Lama
        if (other.CompareTag("Blade"))
        {
            TagliaFrutto();
        }
    }

    void TagliaFrutto()
    {
        // 1. IL PRESTIGIO: Creiamo il frutto tagliato nella stessa posizione e rotazione di quello intero
        GameObject sliced = Instantiate(slicedFruitPrefab, transform.position, transform.rotation);

        // 2. LA FISICA: Troviamo i Rigidbody delle due metà e le facciamo "schizzare" via
        // GetComponentsInChildren trova i Rigidbody di HalfLeft e HalfRight
        Rigidbody2D[] slices = sliced.GetComponentsInChildren<Rigidbody2D>();

        foreach (Rigidbody2D slice in slices)
        {
            // Creiamo una forza casuale per spingerli un po' in su e di lato
            Vector2 forceDirection = new Vector2(Random.Range(-3f, 3f), Random.Range(2f, 5f));
            slice.AddForce(forceDirection, ForceMode2D.Impulse);

            // Li facciamo anche ruotare in modo caotico
            slice.AddTorque(Random.Range(-5f, 5f), ForceMode2D.Impulse);
        }

        // 3. LA PULIZIA: Distruggiamo le metà dopo 3 secondi per non intasare la memoria
        Destroy(sliced, 3f);

        // 4. L'ILLUSIONE: Distruggiamo questo frutto intero!
        Destroy(gameObject);
    }
}