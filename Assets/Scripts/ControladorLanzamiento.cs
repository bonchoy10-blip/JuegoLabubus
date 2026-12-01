
using UnityEngine;
using System.Collections;

public class ControladorLanzamiento : MonoBehaviour
{
    [Header("Referencias")]
    public Rigidbody proyectil;
    public LineRenderer lineaTrayectoria;

    [Header("Configuracion")]
    public float fuerzaMaxima = 60f;
    public float distanciaMaxima = 2f;
    public float longitudLinea = 3f;
    public float gravedadPersonalizada = 20f;

    [Header("Animacion")]
    public float retrasoAnimacion = 0.4f;

    [Header("Interfaz")]
    public GameObject panelInstrucciones;

    [Header("Sonido")]
    public AudioClip sonidoLanzamiento;

    private AudioSource reproductorSonido;

    private bool instruccionesMostradas = true;

    private Camera camara;
    private Vector3 posicionInicial;

    private bool apuntando = false;
    private bool lanzado = false;
    private bool puedeDisparar = false;

    private ControladorTurnos controladorTurnos;
    private DetectorImpactos detectorImpactos;
    private ControladorAnimaciones animacionesActuales;

    void Start()
    {
        camara = Camera.main;

        controladorTurnos =
            FindFirstObjectByType<ControladorTurnos>();

        detectorImpactos =
            proyectil.GetComponent<DetectorImpactos>();

        reproductorSonido = GetComponent<AudioSource>();

        if (reproductorSonido == null)
            reproductorSonido = gameObject.AddComponent<AudioSource>();

        if (lineaTrayectoria != null)
        {
            lineaTrayectoria.enabled = false;
            lineaTrayectoria.positionCount = 2;
        }
    }

    void Update()
    {
        if (!puedeDisparar || lanzado)
            return;

        if (Input.GetMouseButtonDown(0))
            apuntando = true;

        if (apuntando && Input.GetMouseButton(0))
            Apuntar();

        if (apuntando && Input.GetMouseButtonUp(0))
            Lanzar();
    }

    void FixedUpdate()
    {
        if (!lanzado)
            return;

        proyectil.AddForce(
            Vector3.down * gravedadPersonalizada,
            ForceMode.Acceleration
        );
    }

    public void ActivarTurno(Transform nuevoPunto)
    {
        PrepararTurno(nuevoPunto);

        animacionesActuales =
            nuevoPunto.GetComponentInParent<ControladorAnimaciones>();

        puedeDisparar = true;

        Debug.Log("¡Animal listo para disparar!");
    }

    public void PrepararTurno(Transform nuevoPunto)
    {
        posicionInicial = nuevoPunto.position;

        apuntando = false;
        lanzado = false;
        puedeDisparar = false;

        proyectil.isKinematic = false;

        proyectil.linearVelocity = Vector3.zero;
        proyectil.angularVelocity = Vector3.zero;

        proyectil.isKinematic = true;
        proyectil.useGravity = false;

        proyectil.transform.position = posicionInicial;

        if (detectorImpactos != null)
            detectorImpactos.ReiniciarImpactos();

        if (lineaTrayectoria != null)
            lineaTrayectoria.enabled = false;
    }

    void Apuntar()
    {
        Vector3 posicionMouse = Input.mousePosition;

        posicionMouse.z = Mathf.Abs(
            camara.transform.position.z - posicionInicial.z
        );

        Vector3 posicionMundo =
            camara.ScreenToWorldPoint(posicionMouse);

        Vector3 direccion = posicionInicial - posicionMundo;

        direccion.z = 0f;

        direccion = Vector3.ClampMagnitude(
            direccion,
            distanciaMaxima
        );

        proyectil.transform.position =
            posicionInicial - direccion;

        if (lineaTrayectoria != null)
        {
            lineaTrayectoria.enabled = true;

            lineaTrayectoria.SetPosition(0, posicionInicial);

            lineaTrayectoria.SetPosition(
                1,
                posicionInicial +
                direccion.normalized * longitudLinea
            );
        }
    }

    void Lanzar()
    {
        apuntando = false;
        puedeDisparar = false;

        if (instruccionesMostradas && panelInstrucciones != null)
        {
            panelInstrucciones.SetActive(false);
            instruccionesMostradas = false;
        }

        if (lineaTrayectoria != null)
            lineaTrayectoria.enabled = false;

        Vector3 direccion =
            posicionInicial - proyectil.transform.position;

        direccion.z = 0f;

        float fuerza = Mathf.Clamp(
            direccion.magnitude / distanciaMaxima,
            0f,
            1f
        ) * fuerzaMaxima;

        fuerza *= 4f;

        StartCoroutine(
            LanzarConRetraso(direccion, fuerza)
        );
    }

    IEnumerator LanzarConRetraso(Vector3 direccion, float fuerza)
    {
        if (animacionesActuales != null)
            animacionesActuales.AnimacionLanzar();

        yield return new WaitForSeconds(retrasoAnimacion);

        lanzado = true;

        if (sonidoLanzamiento != null)
            reproductorSonido.PlayOneShot(sonidoLanzamiento);

        proyectil.isKinematic = false;
        proyectil.useGravity = false;

        proyectil.AddForce(
            direccion.normalized * fuerza,
            ForceMode.Impulse
        );

        Debug.Log("¡El animal ha disparado!");

        if (controladorTurnos != null)
            controladorTurnos.SiguienteTurno();
    }
}
