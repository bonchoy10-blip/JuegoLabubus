
using UnityEngine;
using UnityEngine.EventSystems;

public class SonidoBoton : MonoBehaviour, IPointerClickHandler
{
    public AudioClip sonidoClick;
    private AudioSource reproductor;

    void Awake()
    {
        reproductor = GetComponent<AudioSource>();

        if (reproductor == null)
            reproductor = gameObject.AddComponent<AudioSource>();

        reproductor.playOnAwake = false;
        reproductor.spatialBlend = 0f;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (sonidoClick != null)
            reproductor.PlayOneShot(sonidoClick);
    }
}
