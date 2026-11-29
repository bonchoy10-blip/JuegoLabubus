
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

    private ControladorTurnos controladorTurnos;
    private DetectorImpactos detectorImpactos;

    void Start()
    {
        controladorTurnos =
            FindFirstObjectByType<ControladorTurnos>();

        detectorImpactos =
            proyectilNinos.GetComponent<DetectorImpactos>();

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

        proyectilNinos.isKinematic = false;

        proyectilNinos.linearVelocity = Vector3.zero;
        proyectilNinos.angularVelocity = Vector3.zero;

        proyectilNinos.isKinematic = true;
        proyectilNinos.useGravity = false;

        proyectilNinos.transform.position =
            puntoLanzamiento.position;

        if (detectorImpactos != null)
            detectorImpactos.ReiniciarImpactos();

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

        Debug.Log("¡El niño ha disparado!");

        if (controladorTurnos != null)
            controladorTurnos.SiguienteTurno();
    }
}
