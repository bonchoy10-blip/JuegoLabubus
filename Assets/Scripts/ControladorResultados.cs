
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
        SceneManager.LoadScene("pantalla_inicio");
    }
}
