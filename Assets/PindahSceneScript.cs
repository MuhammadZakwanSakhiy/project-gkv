using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Ini wajib ada untuk mengatur perpindahan scene

public class PindahScene : MonoBehaviour
{
    // Fungsi ini yang akan dipanggil oleh tombol Canvas
    public void KeSceneTujuan(string namaScene)
    {
        SceneManager.LoadScene(namaScene);
    }
}