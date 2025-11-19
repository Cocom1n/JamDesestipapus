using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [Header("Referencias de Armas")]
    [SerializeField] private DisparoEscopeta escopeta;
    [SerializeField] private DisparoLazo lazo;
    [SerializeField] private BuildingSystem buildingSystem;

    [Header("Visual de Armas (Opcional)")]
    [SerializeField] private GameObject escopetaVisual;
    [SerializeField] private GameObject lazoVisual;
    [SerializeField] private GameObject buildingVisual;

    private enum TipoArma { Escopeta, Lazo, Constructor }
    private TipoArma armaActual = TipoArma.Escopeta;

    void Start()
    {
        // Obtener referencias si no están asignadas
        if (escopeta == null)
            escopeta = GetComponent<DisparoEscopeta>();
        if (lazo == null)
            lazo = GetComponent<DisparoLazo>();
        if (buildingSystem == null)
            buildingSystem = GetComponent<BuildingSystem>();

        ActualizarArma();

        // 🆕 Conectar el sprite del buildingVisual con el BuildingSystem
        ConectarSpriteConstructor();
    }

    void Update()
    {
        // Cambiar arma con CTRL
        if (Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl))
        {
            CambiarArma();
        }

        // Disparar con clic izquierdo (solo si el arma está activa)
        if (Input.GetMouseButtonDown(0))
        {
            if (armaActual == TipoArma.Escopeta && escopeta != null && escopeta.enabled)
            {
                escopeta.Disparar();
            }
            else if (armaActual == TipoArma.Lazo && lazo != null && lazo.enabled)
            {
                lazo.LanzarLazo();
            }
            // BuildingSystem maneja su propio clic en su Update()
        }
    }

    void CambiarArma()
    {
        // Ciclar entre las armas
        switch (armaActual)
        {
            case TipoArma.Escopeta:
                armaActual = TipoArma.Lazo;
                break;
            case TipoArma.Lazo:
                armaActual = TipoArma.Constructor;
                break;
            case TipoArma.Constructor:
                armaActual = TipoArma.Escopeta;
                break;
        }

        ActualizarArma();
    }

    void ActualizarArma()
    {
        // Activar/desactivar scripts de armas
        if (escopeta != null)
            escopeta.enabled = (armaActual == TipoArma.Escopeta);
        if (lazo != null)
            lazo.enabled = (armaActual == TipoArma.Lazo);
        if (buildingSystem != null)
            buildingSystem.enabled = (armaActual == TipoArma.Constructor);

        // Activar/desactivar visuales
        if (escopetaVisual != null)
            escopetaVisual.SetActive(armaActual == TipoArma.Escopeta);
        if (lazoVisual != null)
            lazoVisual.SetActive(armaActual == TipoArma.Lazo);
        if (buildingVisual != null)
            buildingVisual.SetActive(armaActual == TipoArma.Constructor);

        // Mostrar en consola qué arma está equipada
        Debug.Log($"🔫 Arma actual: {armaActual}");
    }

    // 🆕 Conectar el SpriteRenderer del buildingVisual con el BuildingSystem
    void ConectarSpriteConstructor()
    {
        if (buildingSystem != null && buildingVisual != null)
        {
            // Buscar el SpriteRenderer en el buildingVisual
            SpriteRenderer sprite = buildingVisual.GetComponent<SpriteRenderer>();

            if (sprite == null)
            {
                // Si no tiene uno, buscarlo en los hijos
                sprite = buildingVisual.GetComponentInChildren<SpriteRenderer>();
            }

            if (sprite != null)
            {
                // Asignar el sprite al BuildingSystem
                buildingSystem.AsignarSpriteEnMano(sprite);
                Debug.Log("✅ SpriteRenderer conectado al BuildingSystem");
            }
            else
            {
                Debug.LogWarning("⚠️ buildingVisual no tiene SpriteRenderer. Crea uno manualmente.");
            }
        }
    }

    // Métodos públicos para verificar arma equipada
    public bool EsLazoEquipado() => armaActual == TipoArma.Lazo;
    public bool EsEscopetaEquipada() => armaActual == TipoArma.Escopeta;
    public bool EsConstructorEquipado() => armaActual == TipoArma.Constructor;
}