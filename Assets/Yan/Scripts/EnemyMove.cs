using UnityEngine;
using System.Collections.Generic;

// ==================== ENUMERADOR DE ESTADOS ====================

public enum EstadoAlien
{
    Patrullando,    // Moviéndose hacia el objetivo
    Atacando,       // Golpeando algo
    Aturdido,       // No puede moverse (lazo, etc)
    Idle            // Esperando entre ataques
}

// ==================== CONTROLADOR PRINCIPAL ====================

public class AlienController : MonoBehaviour, IDesactivarMovimiento
{
    [Header("Referencias")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Configuración Movimiento")]
    [SerializeField] private float velocidadMovimiento = 2f;
    [SerializeField] private float centroMapa = 0f;

    [Header("Configuración Ataque")]
    [SerializeField] private float rangoAtaque = 1.5f;
    [SerializeField] private float danioAlien = 15f;
    [SerializeField] private float tiempoEntreAtaques = 2f;
    [SerializeField] private float duracionAnimacionAtaque = 0.5f;

    [Header("Detección Continua")]
    [SerializeField] private float tiempoRedeteccion = 0.2f; // Buscar objetivos cada X segundos

    // Estado actual
    private EstadoAlien estadoActual;
    private EstadoAlien estadoAnterior;

    // Variables de movimiento
    private float direccion;

    // Variables de ataque
    private CircleCollider2D rangoDeteccion;
    private IDaniable objetivoActual;
    private GameObject objetivoGameObject;
    private float tiempoUltimoAtaque;
    private float tiempoEsperaActual;
    private float tiempoUltimaDeteccion;

    // Variables de aturdimiento
    private float tiempoAturdimiento;

    // Lista de todos los objetivos en rango
    private List<GameObject> objetivosEnRango = new List<GameObject>();

    void Start()
    {
        // Configurar componentes
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (animator == null) animator = GetComponent<Animator>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();

        // Configurar rango de detección
        rangoDeteccion = gameObject.GetComponent<CircleCollider2D>();
        if (rangoDeteccion == null)
        {
            rangoDeteccion = gameObject.AddComponent<CircleCollider2D>();
        }
        rangoDeteccion.isTrigger = true;
        rangoDeteccion.radius = rangoAtaque;

        // Inicializar
        DetectarDireccionInicial();
        CambiarEstado(EstadoAlien.Patrullando);
        tiempoUltimoAtaque = -tiempoEntreAtaques;
    }

    void Update()
    {
        // Re-detectar objetivos periódicamente solo si no hay objetivo
        if (objetivoActual == null && Time.time >= tiempoUltimaDeteccion + tiempoRedeteccion)
        {
            BuscarObjetivoCercano();
            tiempoUltimaDeteccion = Time.time;
        }

        ActualizarEstado();
    }

    void FixedUpdate()
    {
        AplicarMovimiento();
    }

    // ==================== MÁQUINA DE ESTADOS ====================

    void ActualizarEstado()
    {
        switch (estadoActual)
        {
            case EstadoAlien.Patrullando:
                Estado_Patrullando();
                break;

            case EstadoAlien.Atacando:
                Estado_Atacando();
                break;

            case EstadoAlien.Idle:
                Estado_Idle();
                break;

            case EstadoAlien.Aturdido:
                Estado_Aturdido();
                break;
        }
    }

    void CambiarEstado(EstadoAlien nuevoEstado)
    {
        // Cambiar estado
        estadoActual = nuevoEstado;

        // Entrar al nuevo estado
        switch (estadoActual)
        {
            case EstadoAlien.Patrullando:
                Debug.Log("👽 Estado: PATRULLANDO");
                break;

            case EstadoAlien.Atacando:
                Debug.Log("👽 Estado: ATACANDO");
                break;

            case EstadoAlien.Idle:
                Debug.Log("👽 Estado: ESPERANDO");
                tiempoEsperaActual = 0f;
                break;

            case EstadoAlien.Aturdido:
                Debug.Log("👽 Estado: ATURDIDO");
                break;
        }
    }

    // ==================== ESTADOS ====================

    void Estado_Patrullando()
    {
        // Verificar constantemente si hay objetivo válido
        if (objetivoActual != null && objetivoGameObject != null)
        {
            CambiarEstado(EstadoAlien.Atacando);
        }
    }

    void Estado_Atacando()
    {
        // Verificar si el objetivo sigue siendo válido
        if (!ObjetivoEsValido())
        {
            // Intentar encontrar otro objetivo antes de volver a patrullar
            LiberarObjetivo();
            BuscarObjetivoCercano();

            if (objetivoActual == null)
            {
                CambiarEstado(EstadoAlien.Patrullando);
            }
            return;
        }

        // Verificar si el objetivo sigue en rango (usando distancia 2D)
        float distancia = Vector2.Distance(
            new Vector2(transform.position.x, transform.position.y),
            new Vector2(objetivoGameObject.transform.position.x, objetivoGameObject.transform.position.y)
        );

        if (distancia > rangoAtaque + 0.5f) // Un poco de margen
        {
            Debug.Log($"👽 Objetivo fuera de rango: {distancia:F2}");
            LiberarObjetivo();
            CambiarEstado(EstadoAlien.Patrullando);
            return;
        }

        // Esperar cooldown antes de atacar de nuevo
        if (Time.time >= tiempoUltimoAtaque + tiempoEntreAtaques)
        {
            RealizarAtaque();
        }
    }

    void Estado_Idle()
    {
        tiempoEsperaActual += Time.deltaTime;

        // Verificar que el objetivo siga válido mientras espera
        if (!ObjetivoEsValido())
        {
            LiberarObjetivo();
            BuscarObjetivoCercano();
        }

        // Después de esperar, volver a atacar o patrullar
        if (tiempoEsperaActual >= duracionAnimacionAtaque)
        {
            if (ObjetivoEsValido())
            {
                CambiarEstado(EstadoAlien.Atacando);
            }
            else
            {
                CambiarEstado(EstadoAlien.Patrullando);
            }
        }
    }

    void Estado_Aturdido()
    {
        tiempoAturdimiento -= Time.deltaTime;

        if (tiempoAturdimiento <= 0)
        {
            // Validar objetivo antes de volver al estado anterior
            if (estadoAnterior == EstadoAlien.Atacando && !ObjetivoEsValido())
            {
                LiberarObjetivo();
                BuscarObjetivoCercano();
                CambiarEstado(EstadoAlien.Patrullando);
                return;
            }

            // Volver al estado anterior
            CambiarEstado(estadoAnterior);
        }
    }

    // ==================== VALIDACIÓN ====================

    bool ObjetivoEsValido()
    {
        if (objetivoActual == null || objetivoGameObject == null)
            return false;

        if (!objetivoGameObject.activeInHierarchy)
            return false;

        return true;
    }

    // ==================== MOVIMIENTO ====================

    void AplicarMovimiento()
    {
        // Solo moverse si está patrullando
        if (estadoActual == EstadoAlien.Patrullando)
        {
            rb.linearVelocity = new Vector2(velocidadMovimiento * direccion, rb.linearVelocity.y);
        }
        else
        {
            // Frenar en todos los demás estados
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    void DetectarDireccionInicial()
    {
        if (transform.position.x < centroMapa)
            direccion = 1f;
        else
            direccion = -1f;

        ActualizarSprite();
    }

    public void CambiarDireccion()
    {
        direccion *= -1f;
        ActualizarSprite();
    }

    void ActualizarSprite()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = (direccion > 0);
        }
    }

    // ==================== ATAQUE ====================

    void RealizarAtaque()
    {
        if (!ObjetivoEsValido())
        {
            BuscarObjetivoCercano();
            if (objetivoActual == null)
            {
                CambiarEstado(EstadoAlien.Patrullando);
                return;
            }
        }

        tiempoUltimoAtaque = Time.time;

        // Activar animación
        if (animator != null)
        {
            animator.SetTrigger("atacando");
        }

        // Aplicar daño
        objetivoActual.RecibirDanio(danioAlien);
        Debug.Log($"👽 ¡GOLPE! Daño: {danioAlien} a {objetivoGameObject.name}");

        // Cambiar a estado Idle (espera)
        CambiarEstado(EstadoAlien.Idle);
    }

    // ==================== DETECCIÓN ====================

    // ✅ FIXED: Buscar el objetivo más cercano usando distancia 2D
    void BuscarObjetivoCercano()
    {
        // Limpiar objetivos destruidos o inactivos
        objetivosEnRango.RemoveAll(obj => obj == null || !obj.activeInHierarchy);

        if (objetivosEnRango.Count == 0)
        {
            LiberarObjetivo();
            return;
        }

        // Encontrar el más cercano
        GameObject mejorObjetivo = null;
        float distanciaMasCercana = float.MaxValue;

        foreach (GameObject obj in objetivosEnRango)
        {
            if (obj == null) continue;

            // ✅ USAR DISTANCIA 2D (ignora el eje Z)
            float distancia = Vector2.Distance(
                new Vector2(transform.position.x, transform.position.y),
                new Vector2(obj.transform.position.x, obj.transform.position.y)
            );

            // ✅ Si está en la lista del trigger, ya está en rango
            // Solo buscamos el más cercano
            if (distancia < distanciaMasCercana)
            {
                IDaniable daniable = ObtenerObjetivoDaniable(obj.GetComponent<Collider2D>());
                if (daniable != null)
                {
                    mejorObjetivo = obj;
                    distanciaMasCercana = distancia;
                }
            }
        }

        if (mejorObjetivo != null)
        {
            IDaniable daniable = ObtenerObjetivoDaniable(mejorObjetivo.GetComponent<Collider2D>());
            if (daniable != null)
            {
                objetivoActual = daniable;
                objetivoGameObject = mejorObjetivo;
                Debug.Log($"👽 Objetivo adquirido: {mejorObjetivo.name} a {distanciaMasCercana:F2}m");
            }
        }
        else
        {
            LiberarObjetivo();
        }
    }

    void LiberarObjetivo()
    {
        if (objetivoGameObject != null)
        {
            Debug.Log($"👽 Objetivo liberado: {objetivoGameObject.name}");
        }
        objetivoActual = null;
        objetivoGameObject = null;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Agregar a la lista de objetivos en rango
        if (!objetivosEnRango.Contains(collision.gameObject))
        {
            IDaniable daniable = ObtenerObjetivoDaniable(collision);
            if (daniable != null)
            {
                objetivosEnRango.Add(collision.gameObject);
                Debug.Log($"👽 Objetivo entró en rango: {collision.gameObject.name} (Total: {objetivosEnRango.Count})");

                // Si no tiene objetivo actual, buscar el mejor
                if (objetivoActual == null)
                {
                    BuscarObjetivoCercano();
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        // Remover de la lista
        if (objetivosEnRango.Contains(collision.gameObject))
        {
            objetivosEnRango.Remove(collision.gameObject);
            Debug.Log($"👽 Objetivo salió de rango: {collision.gameObject.name} (Quedan: {objetivosEnRango.Count})");

            // Si era el objetivo actual, buscar otro
            if (objetivoGameObject == collision.gameObject)
            {
                LiberarObjetivo();
                BuscarObjetivoCercano();

                // Si no hay más objetivos, volver a patrullar
                if (objetivoActual == null)
                {
                    CambiarEstado(EstadoAlien.Patrullando);
                }
            }
        }
    }

    IDaniable ObtenerObjetivoDaniable(Collider2D collision)
    {
        if (collision == null) return null;

        // Intentar obtener directamente (construcciones)
        IDaniable objetivo = collision.GetComponent<IDaniable>();

        // Buscar en el padre (jugador/ovejas)
        if (objetivo == null)
        {
            objetivo = collision.GetComponentInParent<IDaniable>();
        }

        // Comida especial
        if (objetivo == null && collision.CompareTag("Comida"))
        {
            IMorir comida = collision.GetComponent<IMorir>();
            if (comida != null)
            {
                comida.Morir();
                return null;
            }
        }

        return objetivo;
    }

    // ==================== INTERFACE IDesactivarMovimiento ====================

    public void DesactivarMovimiento(float duracion)
    {
        estadoAnterior = estadoActual;
        tiempoAturdimiento = duracion;
        CambiarEstado(EstadoAlien.Aturdido);
    }

    public void ReactivarMovimiento()
    {
        if (estadoActual == EstadoAlien.Aturdido)
        {
            CambiarEstado(estadoAnterior);
        }
    }

    // ==================== DEBUG ====================

    private void OnDrawGizmosSelected()
    {
        // Rango de ataque
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoAtaque);

        // Objetivo actual
        if (objetivoGameObject != null && Application.isPlaying)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, objetivoGameObject.transform.position);

            // Dibujar esfera en el objetivo
            Gizmos.DrawWireSphere(objetivoGameObject.transform.position, 0.3f);

            // Mostrar distancia 2D
            float dist = Vector2.Distance(
                new Vector2(transform.position.x, transform.position.y),
                new Vector2(objetivoGameObject.transform.position.x, objetivoGameObject.transform.position.y)
            );
            Gizmos.color = dist <= rangoAtaque ? Color.green : Color.yellow;
            Gizmos.DrawWireSphere(objetivoGameObject.transform.position, 0.5f);
        }

        // Todos los objetivos en rango
        if (Application.isPlaying)
        {
            Gizmos.color = Color.cyan;
            foreach (GameObject obj in objetivosEnRango)
            {
                if (obj != null && obj != objetivoGameObject)
                {
                    Gizmos.DrawLine(transform.position, obj.transform.position);

                    // Mostrar distancia 2D para debug
                    float dist = Vector2.Distance(
                        new Vector2(transform.position.x, transform.position.y),
                        new Vector2(obj.transform.position.x, obj.transform.position.y)
                    );

                    // Si está muy lejos del rango, dibujarlo en rojo (para debug)
                    if (dist > rangoAtaque + 0.5f)
                    {
                        Gizmos.color = new Color(1f, 0f, 1f, 0.5f); // Magenta = problema
                        Gizmos.DrawWireSphere(obj.transform.position, 0.2f);
                    }
                }
            }
        }

        // Dirección de movimiento
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, Vector3.right * direccion * 2f);
    }

    private void OnGUI()
    {
        // Mostrar estado actual en pantalla (solo en editor)
        if (Application.isPlaying)
        {
            Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2);
            string info = $"<b>{estadoActual}</b>";

            if (objetivoGameObject != null)
            {
                float dist = Vector2.Distance(
                    new Vector2(transform.position.x, transform.position.y),
                    new Vector2(objetivoGameObject.transform.position.x, objetivoGameObject.transform.position.y)
                );
                info += $"\n→ {objetivoGameObject.name}\n  ({dist:F1}m)";
            }

            info += $"\nEn rango: {objetivosEnRango.Count}";

            // Estilo
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 11;
            style.normal.textColor = Color.white;
            style.alignment = TextAnchor.MiddleCenter;

            GUI.Label(new Rect(screenPos.x - 70, Screen.height - screenPos.y, 140, 70), info, style);
        }
    }
}