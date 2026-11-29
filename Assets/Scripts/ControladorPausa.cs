
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorPausa : MonoBehaviour
{
    private MusicaPersistente musica;

    void Start()
    {
        musica = FindFirstObjectByType<MusicaPersistente>();
    }

    public void Reanudar()
    {
        Time.timeScale = 1f;
        SceneManager.UnloadSceneAsync("Pausa");
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Juego");
    }

    public void SalirAlMenu()
    {
        Time.timeScale = 1f;

        if (musica != null)
            musica.ReproducirMusicaMenu();

        SceneManager.LoadScene("pantalla_inicio");
    }
}
