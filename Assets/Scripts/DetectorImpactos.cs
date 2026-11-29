
using UnityEngine;
using System.Collections.Generic;

public class DetectorImpactos : MonoBehaviour
{
    [Header("Equipo del proyectil")]
    public bool esAnimal = true;

    private HashSet<VidaPersonaje> personajesImpactados =
        new HashSet<VidaPersonaje>();

    public void ReiniciarImpactos()
    {
        personajesImpactados.Clear();
    }

    private void OnCollisionEnter(Collision collision)
    {
        VidaPersonaje personaje =
            collision.gameObject.GetComponentInParent<VidaPersonaje>();

        if (personaje == null)
            return;

        // Evitar dañar al mismo equipo
        if (personaje.EsAnimal == esAnimal)
            return;

        // Evitar dañar varias veces al mismo personaje
        if (personajesImpactados.Contains(personaje))
            return;

        personajesImpactados.Add(personaje);

        personaje.RecibirDanio();

        Debug.Log(
            "¡Impacto contra " + personaje.name + "!"
        );
    }
}
