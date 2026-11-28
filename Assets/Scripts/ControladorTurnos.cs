
using UnityEngine;
using System.Collections;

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

    private int turnoActual = 0;
    private bool esperando = false;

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
        if (turnoActual >= 6)
            turnoActual = 0;

        if (turnoActual % 2 == 0)
        {
            int indiceAnimal = turnoActual / 2;

            Debug.Log(
                "¡Turno del animal " + (indiceAnimal + 1) + "!"
            );

            StartCoroutine(PrepararTurnoAnimal(indiceAnimal));
        }
        else
        {
            int indiceNino = turnoActual / 2;

            Debug.Log(
                "¡Turno del niño " + (indiceNino + 1) + "!"
            );

            StartCoroutine(PrepararTurnoNino(indiceNino));
        }
    }

    IEnumerator PrepararTurnoAnimal(int indice)
    {
        yield return controladorCamara.EnfocarPersonaje(
            puntosAnimales[indice]
        );

        controladorAnimales.ActivarTurno(
            puntosAnimales[indice]
        );
    }

    IEnumerator PrepararTurnoNino(int indice)
    {
        yield return controladorCamara.EnfocarPersonaje(
            puntosNinos[indice]
        );

        controladorNinos.ActivarTurno(
            puntosNinos[indice]
        );
    }

    public void SiguienteTurno()
    {
        if (esperando)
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
}
