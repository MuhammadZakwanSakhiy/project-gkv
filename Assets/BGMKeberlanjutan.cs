using UnityEngine;

public class BGMKeberlanjutan : MonoBehaviour
{
    private static BGMKeberlanjutan instance;

    void Awake()
    {
        // Sistem Singleton: Memastikan objek musik hanya ada 1 di seluruh game
        if (instance == null)
        {
            instance = this;
            // Instruksi sakti agar objek ini TIDAK DIHANCURKAN saat pindah scene
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            // Jika balik lagi ke scene awal, hancurkan objek duplikatnya agar lagu tidak double
            Destroy(gameObject); 
        }
    }
}