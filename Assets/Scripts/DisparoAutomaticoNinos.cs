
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

    [Header("Animacion")]
    public float retrasoAnimacion = 0.4f;

    [Header("Sonido")]
    public AudioClip sonidoLanzamiento;

    private AudioSource reproductorSonido;

    private ControladorTurnos controladorTurnos;
    private DetectorImpactos detectorImpactos;
    private ControladorAnimaciones animacionesActuales;

    void Start()
    {
        controladorTurnos =
            FindFirstObjectByType<ControladorTurnos>();

        detectorImpactos =
            proyectilNinos.GetComponent<DetectorImpactos>();

        reproductorSonido = GetComponent<AudioSource>();

        if (reproductorSonido == null)
            reproductorSonido = gameObject.AddComponent<AudioSource>();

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

        animacionesActuales =
            puntoLanzamiento.GetComponentInParent<ControladorAnimaciones>();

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

        // Activar animacion del niño
        if (animacionesActuales != null)
            animacionesActuales.AnimacionLanzar();

        // Dar tiempo para que comience el movimiento
        yield return new WaitForSeconds(retrasoAnimacion);

        // Reproducir sonido del lanzamiento
        if (sonidoLanzamiento != null)
            reproductorSonido.PlayOneShot(sonidoLanzamiento);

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
