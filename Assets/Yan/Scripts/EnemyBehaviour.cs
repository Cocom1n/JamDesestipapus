using System.Collections;
using UnityEngine;

public class EnemyBehaviour : Enemy
{
    [Header("Configuración de Ataque")]
    [SerializeField] private float rangoAtaque = 1.5f;
    [SerializeField] private float danioAlien = 15f;
    [SerializeField] private float tiempoEntreAtaques = 1.5f; // Tiempo entre cada ataque
    [SerializeField] private float duracionAnimacionAtaque = 0.5f; // Duración de la animación

    [Header("Referencias")]
    [SerializeField] private Animator animator;

    private CircleCollider2D rangoDeteccion;
    private float tiempoUltimoAtaque;
    private IDaniable objetivoActual; // El objetivo que está atacando actualmente
    private bool estaAtacando;

    void Start()
    {
        animator = GetComponent<Animator>();
        rangoDeteccion = gameObject.AddComponent<CircleCollider2D>();
        rangoDeteccion.isTrigger = true;
        rangoDeteccion.radius = rangoAtaque;

        tiempoUltimoAtaque = -tiempoEntreAtaques; // Para poder atacar inmediatamente
    }

    // Se ejecuta cuando algo ENTRA en el rango
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Intentar obtener un objetivo dañable
        IDaniable objetivo = ObtenerObjetivoDaniable(collision);

        if (objetivo != null && objetivoActual == null)
        {
            objetivoActual = objetivo;
            Debug.Log($"👽 Alien detectó objetivo: {collision.gameObject.name}");
        }
    }

    // ✨ CLAVE: Se ejecuta MIENTRAS algo está dentro del rango
    private void OnTriggerStay2D(Collider2D collision)
    {
        // Si ya tiene un objetivo, seguir atacándolo
        if (objetivoActual != null && !estaAtacando)
        {
            // Verificar si ya pasó suficiente tiempo desde el último ataque
            if (Time.time >= tiempoUltimoAtaque + tiempoEntreAtaques)
            {
                RealizarAtaque();
            }
        }
        // Si no tiene objetivo, intentar conseguir uno
        else if (objetivoActual == null)
        {
            IDaniable nuevoObjetivo = ObtenerObjetivoDaniable(collision);
            if (nuevoObjetivo != null)
            {
                objetivoActual = nuevoObjetivo;
            }
        }
    }

    // Se ejecuta cuando algo SALE del rango
    private void OnTriggerExit2D(Collider2D collision)
    {
        IDaniable objetivo = ObtenerObjetivoDaniable(collision);

        // Si el objetivo que salió era el objetivo actual, liberarlo
        if (objetivo != null && objetivo == objetivoActual)
        {
            objetivoActual = null;
            estaAtacando = false;
            Debug.Log($"👽 Objetivo salió del rango");
        }
    }

    // Método que ejecuta el ataque
    void RealizarAtaque()
    {
        if (objetivoActual == null) return;

        estaAtacando = true;
        tiempoUltimoAtaque = Time.time;

        // Activar animación
        if (animator != null)
        {
            animator.SetTrigger("atacando");
        }

        // Aplicar daño
        objetivoActual.RecibirDanio(danioAlien);
        Debug.Log($"👽 Alien atacó! Daño: {danioAlien}");

        // Terminar el ataque después de la animación
        Invoke(nameof(TerminarAtaque), duracionAnimacionAtaque);
    }

    void TerminarAtaque()
    {
        estaAtacando = false;
    }

    // Método auxiliar para obtener el componente IDaniable correcto
    IDaniable ObtenerObjetivoDaniable(Collider2D collision)
    {
        // Primero intentar obtener directamente (para construcciones)
        IDaniable objetivo = collision.GetComponent<IDaniable>();

        // Si no lo encuentra, buscar en el padre (para jugador/ovejas)
        if (objetivo == null)
        {
            objetivo = collision.GetComponentInParent<IDaniable>();
        }

        // Verificar comida (IMorir)
        if (objetivo == null && collision.CompareTag("Comida"))
        {
            IMorir comida = collision.GetComponent<IMorir>();
            if (comida != null)
            {
                comida.Morir();
                return null; // La comida se consume instantáneamente
            }
        }

        return objetivo;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoAtaque);

        // Dibujar el objetivo actual si existe
        if (objetivoActual != null && Application.isPlaying)
        {
            MonoBehaviour mb = objetivoActual as MonoBehaviour;
            if (mb != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(transform.position, mb.transform.position);
            }
        }
    }
}