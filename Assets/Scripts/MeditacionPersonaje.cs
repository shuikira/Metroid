using System.Collections;
using UnityEngine;

public class MeditacionPersonaje : MonoBehaviour
{
    public float tiempoEnIdle = 20f;
    public float tiempoMeditando = 7f;

    IEnumerator Start()
    {
        Animator anim = GetComponent<Animator>();

        while (true)
        {
            yield return new WaitForSeconds(tiempoEnIdle);
            anim.SetBool("Meditando", true);

            // Espera a que termine de subir
            yield return new WaitUntil(() =>
                anim.GetCurrentAnimatorStateInfo(0).IsName("meditacion_bucle"));

            yield return new WaitForSeconds(tiempoMeditando);
            anim.SetBool("Meditando", false);

            // Espera a que baje antes de volver a contar
            yield return new WaitUntil(() =>
                anim.GetCurrentAnimatorStateInfo(0).IsName("idle"));
        }
    }
}