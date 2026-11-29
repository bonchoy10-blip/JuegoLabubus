
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorResultados : MonoBehaviour
{
    public GameObject imagenGanador;
    public GameObject imagenPerdedor;

    public static bool animalesGanaron;

    void Start()
    {
        imagenGanador.SetActive(animalesGanaron);
        imagenPerdedor.SetActive(!animalesGanaron);
    }

    public void VolverAJugar()
    {
        SceneManager.LoadScene("Juego");
    }

    public void VolverAlMenu()
    {
        MusicaPersistente musica =
            FindFirstObjectByType<MusicaPersistente>();

        if (musica != null)
        {
            musica.ReproducirMusicaMenu();
        }

        SceneManager.LoadScene("pantalla_inicio");
    }
}
