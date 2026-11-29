
using UnityEngine;
using UnityEngine.SceneManagement;

public class AbrirPausa : MonoBehaviour
{
    public void PausarJuego()
    {
        Time.timeScale = 0f;

        SceneManager.LoadScene(
            "Pausa",
            LoadSceneMode.Additive
        );
    }
}
