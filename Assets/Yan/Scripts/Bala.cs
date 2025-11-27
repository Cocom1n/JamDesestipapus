using System;
using System.Collections;
using UnityEngine;

public class Bala : MonoBehaviour
{
    [Header("Configuración de Daño")]
    [SerializeField] private float danio = 2.5f;
    [SerializeField] bool destruirAlImpactar = true;

    [Header("Tiempo de Vida")]
    [SerializeField] private float tiempoDeVida = 0.5f;
    private Coroutine rutinaDesactivada;
    private void OnEnable()
    {
        rutinaDesactivada = StartCoroutine(DesactivarLuegoDeTiempo());
    }
    private void OnDisable()
    {
        if (rutinaDesactivada != null)
        {
            StopCoroutine(rutinaDesactivada);
        }
    }
    private IEnumerator DesactivarLuegoDeTiempo()
    {
        yield return new WaitForSeconds(tiempoDeVida);
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        IDaniable objetoDaniable = collision.GetComponent<IDaniable>();

        if (objetoDaniable != null)
        {
            objetoDaniable.RecibirDanio(danio);
            if (destruirAlImpactar)
            {
                gameObject.SetActive(false);
                return;
            }
        }
        if (collision.CompareTag("Piso"))
        {
            gameObject.SetActive(false);
        }
    }
}