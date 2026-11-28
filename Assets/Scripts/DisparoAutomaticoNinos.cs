
using UnityEngine;
using System.Collections;

public class DisparoAutomaticoNinos : MonoBehaviour
{
    [Header("Referencias")]
    public Rigidbody proyectilNinos;
    public Transform puntoLanzamientoNino;

    [Header("Configuracion")]
    public float fuerzaDisparo = 120f;
    public float gravedadPersonalizada = 20f;
    public float anguloMinimo = 15f;
    public float anguloMaximo = 65f;
    public float tiempoEspera = 2f;

    private bool disparoRealizado = false;

    void Start()
    {
        PrepararProyectil();
    }

    void FixedUpdate()
    {
        if (!disparoRealizado)
            return;

        proyectilNinos.AddForce(
            Vector3.down * gravedadPersonalizada,
            ForceMode.Acceleration
        );
    }

    void PrepararProyectil()
    {
        proyectilNinos.transform.position =
            puntoLanzamientoNino.position;

        proyectilNinos.useGravity = false;
        proyectilNinos.isKinematic = true;
    }

    public void IniciarDisparo()
    {
        if (!disparoRealizado)
        {
            StartCoroutine(DispararConRetraso());
        }
    }

    IEnumerator DispararConRetraso()
    {
        yield return new WaitForSeconds(tiempoEspera);

        proyectilNinos.transform.position =
            puntoLanzamientoNino.position;

        proyectilNinos.isKinematic = false;
        proyectilNinos.useGravity = false;

        // Elegir un angulo aleatorio
        float angulo = Random.Range(
            anguloMinimo,
            anguloMaximo
        );

        float radianes = angulo * Mathf.Deg2Rad;

        // Direccion hacia la izquierda y hacia arriba
        Vector3 direccion = new Vector3(
            -Mathf.Cos(radianes),
            Mathf.Sin(radianes),
            0f
        );

        proyectilNinos.AddForce(
            direccion * fuerzaDisparo,
            ForceMode.Impulse
        );

        disparoRealizado = true;
    }
}
