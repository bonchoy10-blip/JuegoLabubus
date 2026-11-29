
using UnityEngine;

public class ControladorAnimaciones : MonoBehaviour
{
    public Animator animator;

    public void AnimacionLanzar()
    {
        animator.SetTrigger("Lanzar");
    }

    public void AnimacionCaer()
    {
        animator.SetTrigger("Caer");
    }

    public void AnimacionBailar()
    {
        animator.SetTrigger("Bailar");
    }
}
