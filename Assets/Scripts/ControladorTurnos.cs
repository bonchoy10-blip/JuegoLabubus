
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
    public float tiempoEntreTurnos = 3f;

    private int turnoActual = 0;
    private bool esperando = false;

    private ControladorLanzamiento controladorAnimales;
    private DisparoAutomaticoNinos controladorNinos;

    void Start()
    {
        controladorAnimales =
            GetComponent<ControladorLanzamiento>();

        controladorNinos =
            GetComponent<DisparoAutomaticoNinos>();

        if (controladorAnimales == null ||
            controladorNinos == null)
        {
            Debug.LogError(
                "Faltan los controladores de disparo en GameManager."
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

            controladorAnimales.ActivarTurno(
                puntosAnimales[indiceAnimal]
            );
        }
        else
        {
            int indiceNino = turnoActual / 2;

            Debug.Log(
                "¡Turno del niño " + (indiceNino + 1) + "!"
            );

            controladorNinos.ActivarTurno(
                puntosNinos[indiceNino]
            );
        }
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

        yield return new WaitForSeconds(tiempoEntreTurnos);

        turnoActual++;

        esperando = false;

        IniciarTurno();
    }
}
