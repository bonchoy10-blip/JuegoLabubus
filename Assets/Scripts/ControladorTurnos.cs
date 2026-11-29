
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class ControladorTurnos : MonoBehaviour
{
    [Header("Personajes animales")]
    public Transform[] puntosAnimales;

    [Header("Personajes niños")]
    public Transform[] puntosNinos;

    [Header("Proyectiles")]
    public Rigidbody proyectilAnimal;
    public Rigidbody proyectilNinos;

    [Header("Configuracion")]
    public float tiempoEntreTurnos = 1f;

    [Header("Pantalla de resultados")]
    public float tiempoCelebracion = 3f;

    private int turnoActual = 0;
    private bool esperando = false;
    private bool partidaTerminada = false;

    private ControladorLanzamiento controladorAnimales;
    private DisparoAutomaticoNinos controladorNinos;
    private ControladorCamara controladorCamara;

    void Start()
    {
        controladorAnimales =
            GetComponent<ControladorLanzamiento>();

        controladorNinos =
            GetComponent<DisparoAutomaticoNinos>();

        controladorCamara =
            FindFirstObjectByType<ControladorCamara>();

        if (controladorAnimales == null ||
            controladorNinos == null ||
            controladorCamara == null)
        {
            Debug.LogError(
                "Falta conectar uno o varios controladores."
            );
            return;
        }

        IniciarTurno();
    }

    void IniciarTurno()
    {
        if (partidaTerminada)
            return;

        // Comprobar si algún equipo ha sido derrotado
        bool animalesVivos = HayPersonajesVivos(puntosAnimales);
        bool ninosVivos = HayPersonajesVivos(puntosNinos);

        if (!animalesVivos || !ninosVivos)
        {
            TerminarPartida(animalesVivos);
            return;
        }

        // Buscar el siguiente personaje que siga vivo
        int intentos = 0;

        while (intentos < 6)
        {
            int indice = turnoActual % 6;

            if (indice % 2 == 0)
            {
                int indiceAnimal = indice / 2;

                if (EstaVivo(puntosAnimales[indiceAnimal]))
                {
                    Debug.Log(
                        "¡Turno del animal " + (indiceAnimal + 1) + "!"
                    );

                    StartCoroutine(
                        PrepararTurnoAnimal(indiceAnimal)
                    );

                    return;
                }
            }
            else
            {
                int indiceNino = indice / 2;

                if (EstaVivo(puntosNinos[indiceNino]))
                {
                    Debug.Log(
                        "¡Turno del niño " + (indiceNino + 1) + "!"
                    );

                    StartCoroutine(
                        PrepararTurnoNino(indiceNino)
                    );

                    return;
                }
            }

            // Saltar al siguiente turno
            turnoActual++;
            intentos++;
        }

        Debug.LogWarning("No se encontró ningún personaje disponible.");
    }

    bool EstaVivo(Transform punto)
    {
        VidaPersonaje vida =
            punto.GetComponentInParent<VidaPersonaje>();

        return vida != null && vida.EstaVivo;
    }

    bool HayPersonajesVivos(Transform[] puntos)
    {
        foreach (Transform punto in puntos)
        {
            if (EstaVivo(punto))
                return true;
        }

        return false;
    }

    IEnumerator PrepararTurnoAnimal(int indice)
    {
        yield return controladorCamara.EnfocarPersonaje(
            puntosAnimales[indice]
        );

        if (partidaTerminada)
            yield break;

        controladorAnimales.ActivarTurno(
            puntosAnimales[indice]
        );
    }

    IEnumerator PrepararTurnoNino(int indice)
    {
        yield return controladorCamara.EnfocarPersonaje(
            puntosNinos[indice]
        );

        if (partidaTerminada)
            yield break;

        controladorNinos.ActivarTurno(
            puntosNinos[indice]
        );
    }

    public void SiguienteTurno()
    {
        if (esperando || partidaTerminada)
            return;

        StartCoroutine(CambiarTurno());
    }

    IEnumerator CambiarTurno()
    {
        esperando = true;

        Rigidbody proyectilActual;

        if (turnoActual % 2 == 0)
            proyectilActual = proyectilAnimal;
        else
            proyectilActual = proyectilNinos;

        yield return controladorCamara.SeguirProyectil(
            proyectilActual.transform
        );

        yield return new WaitForSeconds(tiempoEntreTurnos);

        turnoActual++;

        esperando = false;

        IniciarTurno();
    }

    void HacerBailar(Transform[] equipo)
    {
        foreach (Transform punto in equipo)
        {
            VidaPersonaje vida =
                punto.GetComponentInParent<VidaPersonaje>();

            if (vida != null && vida.EstaVivo)
            {
                ControladorAnimaciones animaciones =
                    vida.GetComponent<ControladorAnimaciones>();

                if (animaciones != null)
                {
                    animaciones.AnimacionBailar();
                }
            }
        }
    }

    void TerminarPartida(bool animalesVivos)
    {
        partidaTerminada = true;

        ControladorResultados.animalesGanaron = animalesVivos;

        if (animalesVivos)
        {
            Debug.Log("¡VICTORIA DE LOS ANIMALES!");
            HacerBailar(puntosAnimales);
        }
        else
        {
            Debug.Log("¡VICTORIA DE LOS NIÑOS!");
            HacerBailar(puntosNinos);
        }

        StartCoroutine(CargarPantallaResultados());
    }

    IEnumerator CargarPantallaResultados()
    {
        yield return new WaitForSeconds(tiempoCelebracion);

        SceneManager.LoadScene("Pantalla_resultado");
    }
}
