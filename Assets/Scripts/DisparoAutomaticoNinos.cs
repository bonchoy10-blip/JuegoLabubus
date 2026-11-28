
using UnityEngine;
using System.Collections;

public class DisparoAutomaticoNinos : MonoBehaviour
{
    [Header("Referencias")]
    public Rigidbody proyectilNinos;

    [Header("Configuracion")]
    public float fuerzaDisparo = 120f;
    public float gravedadPersonalizada = 20f;
    public float anguloMinimo = 15f;
    public float anguloMaximo = 65f;
    public float tiempoEspera = 2f;
    public float tiempoVuelo = 3f;

    private ControladorTurnos controladorTurnos;

    void Start()
    {
        controladorTurnos =
            FindFirstObjectByType<ControladorTurnos>();

        proyectilNinos.isKinematic = true;
        proyectilNinos.useGravity = false;
    }

    void FixedUpdate()
    {
        if (!proyectilNinos.isKinematic)
        {
            proyectilNinos.AddForce(
                Vector3.down * gravedadPersonalizada,
                ForceMode.Acceleration
            );
        }
    }

    public void ActivarTurno(Transform puntoLanzamiento)
    {
        StopAllCoroutines();

        // Primero permitir modificar la velocidad
        proyectilNinos.isKinematic = false;

        proyectilNinos.linearVelocity = Vector3.zero;
        proyectilNinos.angularVelocity = Vector3.zero;

        // Después volver a dejarlo quieto
        proyectilNinos.isKinematic = true;
        proyectilNinos.useGravity = false;

        proyectilNinos.transform.position =
            puntoLanzamiento.position;

        StartCoroutine(Disparar());
    }

    IEnumerator Disparar()
    {
        yield return new WaitForSeconds(tiempoEspera);

        float angulo = Random.Range(
            anguloMinimo,
            anguloMaximo
        );

        float radianes = angulo * Mathf.Deg2Rad;

        Vector3 direccion = new Vector3(
            -Mathf.Cos(radianes),
            Mathf.Sin(radianes),
            0f
        );

        proyectilNinos.isKinematic = false;

        proyectilNinos.AddForce(
            direccion * fuerzaDisparo,
            ForceMode.Impulse
        );

        yield return new WaitForSeconds(tiempoVuelo);

        if (controladorTurnos != null)
            controladorTurnos.SiguienteTurno();
    }
}
