
using UnityEngine;
using System.Collections;

public class ControladorCamara : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidadMovimiento = 5f;
    public float velocidadZoom = 3f;

    [Header("Acercamiento")]
    public float zoomPersonaje = 5f;
    public Vector3 desplazamientoEnfoque = Vector3.zero;

    [Header("Seguimiento")]
    public float tiempoSeguimiento = 3f;

    private Camera camara;

    private Vector3 posicionVistaGeneral;
    private float zoomVistaGeneral;

    void Awake()
    {
        camara = GetComponent<Camera>();

        posicionVistaGeneral = transform.position;
        zoomVistaGeneral = camara.orthographicSize;
    }

    public IEnumerator EnfocarPersonaje(Transform objetivo)
    {
        Vector3 destino = objetivo.position + desplazamientoEnfoque;

        destino.z = posicionVistaGeneral.z;

        yield return MoverCamara(
            destino,
            zoomPersonaje
        );
    }

    public IEnumerator SeguirProyectil(Transform proyectil)
    {
        float tiempo = 0f;

        while (tiempo < tiempoSeguimiento)
        {
            if (proyectil != null)
            {
                Vector3 destino = new Vector3(
                    proyectil.position.x,
                    proyectil.position.y,
                    posicionVistaGeneral.z
                );

                transform.position = Vector3.Lerp(
                    transform.position,
                    destino,
                    velocidadMovimiento * Time.deltaTime
                );
            }

            tiempo += Time.deltaTime;

            yield return null;
        }

        yield return MoverCamara(
            posicionVistaGeneral,
            zoomVistaGeneral
        );
    }

    public IEnumerator MostrarVistaGeneral()
    {
        yield return MoverCamara(
            posicionVistaGeneral,
            zoomVistaGeneral
        );
    }

    IEnumerator MoverCamara(Vector3 destino, float zoomDestino)
    {
        while (
            Vector3.Distance(transform.position, destino) > 0.05f ||
            Mathf.Abs(camara.orthographicSize - zoomDestino) > 0.05f
        )
        {
            transform.position = Vector3.Lerp(
                transform.position,
                destino,
                velocidadMovimiento * Time.deltaTime
            );

            camara.orthographicSize = Mathf.Lerp(
                camara.orthographicSize,
                zoomDestino,
                velocidadZoom * Time.deltaTime
            );

            yield return null;
        }

        transform.position = destino;
        camara.orthographicSize = zoomDestino;
    }
}
