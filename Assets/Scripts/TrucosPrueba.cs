
using UnityEngine;

public class TrucosPrueba : MonoBehaviour
{
    void Update()
    {
        // F1: Los animales pierden
        if (Input.GetKeyDown(KeyCode.F1))
        {
            EliminarEquipo(true);
        }

        // F2: Los niños pierden
        if (Input.GetKeyDown(KeyCode.F2))
        {
            EliminarEquipo(false);
        }
    }

    void EliminarEquipo(bool animales)
    {
        VidaPersonaje[] personajes =
            FindObjectsByType<VidaPersonaje>(FindObjectsSortMode.None);

        foreach (VidaPersonaje personaje in personajes)
        {
            if (personaje.EsAnimal == animales)
            {
                while (personaje.EstaVivo)
                {
                    personaje.RecibirDanio();
                }
            }
        }

        if (animales)
            Debug.Log("¡TRUCO ACTIVADO! Los animales han perdido.");
        else
            Debug.Log("¡TRUCO ACTIVADO! Los niños han perdido.");
    }
}
