
using UnityEngine;

public class VidaPersonaje : MonoBehaviour
{
    [Header("Equipo")]
    public bool esAnimal = true;

    [Header("Vida")]
    public int vidaMaxima = 2;

    [Header("Sprites de vida")]
    public Sprite spriteVidaMedia;
    public Sprite spriteSinVida;
    public SpriteRenderer indicadorVida;

    [Header("Sonidos")]
    public AudioClip sonidoImpacto;
    public AudioClip sonidoCaida;

    private AudioSource reproductorSonido;

    private int vidaActual;
    private bool eliminado = false;

    private ControladorAnimaciones animaciones;

    public bool EstaVivo
    {
        get { return vidaActual > 0; }
    }

    public bool EsAnimal
    {
        get { return esAnimal; }
    }

    void Awake()
    {
        vidaActual = vidaMaxima;

        animaciones = GetComponent<ControladorAnimaciones>();

        reproductorSonido = GetComponent<AudioSource>();

        if (reproductorSonido == null)
            reproductorSonido = gameObject.AddComponent<AudioSource>();

        reproductorSonido.playOnAwake = false;
        reproductorSonido.spatialBlend = 0f;

        if (indicadorVida != null)
            indicadorVida.enabled = false;
    }

    public void RecibirDanio()
    {
        if (eliminado)
            return;

        vidaActual--;

        Debug.Log(
            gameObject.name + " recibió daño. Vida restante: " + vidaActual
        );

        if (vidaActual > 0)
        {
            ReproducirSonido(sonidoImpacto);
            MostrarVidaMedia();
        }
        else
        {
            ReproducirSonido(sonidoImpacto);
            MostrarSinVida();
        }
    }

    void ReproducirSonido(AudioClip sonido)
    {
        if (sonido != null)
            reproductorSonido.PlayOneShot(sonido);
    }

    void MostrarVidaMedia()
    {
        if (indicadorVida != null)
        {
            indicadorVida.sprite = spriteVidaMedia;
            indicadorVida.enabled = true;
        }
    }

    void MostrarSinVida()
    {
        eliminado = true;

        if (indicadorVida != null)
        {
            indicadorVida.sprite = spriteSinVida;
            indicadorVida.enabled = true;
        }

        ReproducirSonido(sonidoCaida);

        if (animaciones != null)
            animaciones.AnimacionCaer();

        Debug.Log(gameObject.name + " quedó fuera de combate.");
    }
}
