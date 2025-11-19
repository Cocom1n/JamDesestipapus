using UnityEngine;
using UnityEngine.Tilemaps;
using TMPro;

public class BuildingSystem : MonoBehaviour
{
    [Header("Tilemaps")]
    public Tilemap previewTilemap;
    public Tilemap obstacleTilemap;
    public Tilemap buildTilemap;

    [Header("Materiales de Construcción")]
    public BuildingMaterial[] materiales;
    private int materialActualIndex = 0;

    [Header("Colores de Preview")]
    public Color colorValido = new Color(0f, 1f, 0f, 0.5f);
    public Color colorInvalido = new Color(1f, 0f, 0f, 0.5f);
    public Color colorFueraDeAlcance = new Color(1f, 0.5f, 0f, 0.5f);

    [Header("⭕ Radio de Alcance")]
    [SerializeField] private float radioAlcance = 3f;
    [SerializeField] private bool mostrarRadioAlcance = true;

    [Header("📊 UI World Space")]
    [SerializeField] private Canvas canvasWorldSpace;
    [SerializeField] private TextMeshProUGUI textoInventario;
    [SerializeField] private Vector3 offsetUI = new Vector3(0f, 1.8f, 0f);

    [Header("Inventario Inicial")]
    [SerializeField] private int cantidadInicialMadera = 20;
    [SerializeField] private int cantidadInicialPiedra = 10;
    [SerializeField] private int cantidadInicialMetal = 5;

    [Header("🔊 Sonidos (Opcional)")]
    [SerializeField] private AudioClip sonidoConstruir;
    [SerializeField] private AudioClip sonidoCambiarMaterial;
    [SerializeField] private AudioClip sonidoSinMaterial;
    private AudioSource audioSource;

    private Vector3Int lastCellPos = Vector3Int.zero;
    private BuildingMaterial MaterialActual => materiales[materialActualIndex];
    private int[] inventario;

    // 🆕 Referencia al visual del arma
    private SpriteRenderer spriteEnMano;

    void Start()
    {
        ValidarReferencias();
        InicializarInventario();
        ConfigurarAudio();
        ActualizarUI();
    }

    void OnEnable()
    {
        // Cuando se activa el BuildingSystem, actualizar el sprite y mostrar UI
        ActualizarVisualMano();
        MostrarUI(true);
    }
    void OnDisable()
    {
        // Ocultar UI cuando se desactiva el modo constructor
        MostrarUI(false);

        if (previewTilemap != null)
        {
            previewTilemap.ClearAllTiles();
        }
    }

    void Update()
    {
        // Cambiar material con la rueda del mouse
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0f)
        {
            CambiarMaterial(scroll > 0 ? 1 : -1);
        }

        ActualizarPreview();
        ActualizarPosicionUI();

        // Construir con clic izquierdo
        if (Input.GetMouseButtonDown(0))
        {
            IntentarConstruir();
        }
    }

    void InicializarInventario()
    {
        inventario = new int[materiales.Length];

        if (inventario.Length > 0) inventario[0] = cantidadInicialMadera;
        if (inventario.Length > 1) inventario[1] = cantidadInicialPiedra;
        if (inventario.Length > 2) inventario[2] = cantidadInicialMetal;
    }

    void ConfigurarAudio()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    // 🆕 Método público para que WeaponManager asigne el SpriteRenderer
    public void AsignarSpriteEnMano(SpriteRenderer sprite)
    {
        spriteEnMano = sprite;
        ActualizarVisualMano();
    }

    void ActualizarVisualMano()
    {
        if (spriteEnMano != null && MaterialActual.tileToBuild != null)
        {
            Sprite spriteDelTile = ObtenerSpriteDelTile(MaterialActual.tileToBuild);
            spriteEnMano.sprite = spriteDelTile;

            // Más transparente si no hay material
            Color color = spriteEnMano.color;
            color.a = TieneMaterial() ? 1f : 0.3f;
            spriteEnMano.color = color;
        }
    }

    Sprite ObtenerSpriteDelTile(TileBase tile)
    {
        if (tile is Tile)
        {
            return (tile as Tile).sprite;
        }
        return null;
    }

    void ActualizarPosicionUI()
    {
        if (canvasWorldSpace != null)
        {
            canvasWorldSpace.transform.position = transform.position + offsetUI;
            // Ya no rotamos el canvas, se queda fijo
        }
    }

    // 🆕 Mostrar/ocultar la UI
    void MostrarUI(bool mostrar)
    {
        if (canvasWorldSpace != null)
        {
            canvasWorldSpace.gameObject.SetActive(mostrar);
        }
    }

    void ActualizarUI()
    {
        if (textoInventario != null)
        {
            int cantidad = inventario[materialActualIndex];
            string nombreMaterial = MaterialActual.nombre;

            // Formato: Nombre del material y cantidad grande
            textoInventario.text = $"{cantidad}";

            // Color según cantidad
            if (cantidad == 0)
                textoInventario.color = Color.red;
            else if (cantidad < 5)
                textoInventario.color = Color.yellow;
            else
                textoInventario.color = Color.white;
        }
    }

    void ActualizarPreview()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0;
        Vector3Int cellPos = previewTilemap.WorldToCell(mouseWorldPos);

        if (cellPos != lastCellPos)
        {
            previewTilemap.SetTile(lastCellPos, null);
            lastCellPos = cellPos;
        }

        bool canBuild = PuedeConstruir(cellPos);
        bool enAlcance = EstaEnAlcance(cellPos);

        Color colorPreview;
        if (!enAlcance)
            colorPreview = colorFueraDeAlcance;
        else if (canBuild && TieneMaterial())
            colorPreview = colorValido;
        else
            colorPreview = colorInvalido;

        if (MaterialActual.tilePreview != null)
        {
            previewTilemap.SetTile(cellPos, MaterialActual.tilePreview);
            previewTilemap.SetTileFlags(cellPos, TileFlags.None);
            previewTilemap.SetColor(cellPos, colorPreview);
        }
    }

    bool EstaEnAlcance(Vector3Int cellPos)
    {
        Vector3 worldPos = buildTilemap.GetCellCenterWorld(cellPos);
        float distancia = Vector3.Distance(transform.position, worldPos);
        return distancia <= radioAlcance;
    }

    bool TieneMaterial()
    {
        return inventario[materialActualIndex] > 0;
    }

    void IntentarConstruir()
    {
        if (!EstaEnAlcance(lastCellPos))
        {
            Debug.Log($"⚠️ Demasiado lejos para construir");
            ReproducirSonido(sonidoSinMaterial);
            return;
        }

        if (!TieneMaterial())
        {
            Debug.Log($"❌ No tienes {MaterialActual.nombre}");
            ReproducirSonido(sonidoSinMaterial);
            return;
        }

        if (PuedeConstruir(lastCellPos))
        {
            buildTilemap.SetTile(lastCellPos, MaterialActual.tileToBuild);
            CrearObjetoConVida(lastCellPos);

            inventario[materialActualIndex]--;
            ActualizarUI();
            ActualizarVisualMano();

            ReproducirSonido(sonidoConstruir);
            Debug.Log($"✅ {MaterialActual.nombre} construido (Quedan: {inventario[materialActualIndex]})");
        }
        else
        {
            Debug.Log($"❌ No se puede construir en {lastCellPos}");
            ReproducirSonido(sonidoSinMaterial);
        }
    }

    void CrearObjetoConVida(Vector3Int cellPos)
    {
        Vector3 worldPos = buildTilemap.GetCellCenterWorld(cellPos);

        GameObject obj = new GameObject($"BuildedTile_{MaterialActual.nombre}_{cellPos}");
        obj.transform.position = worldPos;
        obj.layer = LayerMask.NameToLayer("Default");

        BuildedTile buildedTile = obj.AddComponent<BuildedTile>();
        buildedTile.Inicializar(MaterialActual.vidaMaxima, cellPos, buildTilemap, MaterialActual.nombre);

        BoxCollider2D col = obj.AddComponent<BoxCollider2D>();
        col.size = Vector2.one * 0.9f;
        col.isTrigger = false;
    }

    bool PuedeConstruir(Vector3Int cellPos)
    {
        if (obstacleTilemap.HasTile(cellPos))
            return false;

        if (buildTilemap.HasTile(cellPos))
            return false;

        return true;
    }

    void CambiarMaterial(int direccion)
    {
        materialActualIndex += direccion;

        if (materialActualIndex >= materiales.Length)
            materialActualIndex = 0;
        else if (materialActualIndex < 0)
            materialActualIndex = materiales.Length - 1;

        ActualizarVisualMano();
        ActualizarUI();
        ReproducirSonido(sonidoCambiarMaterial);

        Debug.Log($"🔨 {MaterialActual.nombre} (Vida: {MaterialActual.vidaMaxima}) x{inventario[materialActualIndex]}");
    }

    void ReproducirSonido(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    // ==================== MÉTODOS PÚBLICOS ====================

    public void AgregarMaterial(int indice, int cantidad)
    {
        if (indice >= 0 && indice < inventario.Length)
        {
            inventario[indice] += cantidad;
            ActualizarUI();
            ActualizarVisualMano();
            Debug.Log($"➕ +{cantidad} {materiales[indice].nombre}");
        }
    }

    public void AgregarMaterial(string nombreMaterial, int cantidad)
    {
        for (int i = 0; i < materiales.Length; i++)
        {
            if (materiales[i].nombre == nombreMaterial)
            {
                inventario[i] += cantidad;
                ActualizarUI();
                ActualizarVisualMano();
                Debug.Log($"➕ +{cantidad} {nombreMaterial}");
                return;
            }
        }
    }

    public int ObtenerCantidad(int indice)
    {
        if (indice >= 0 && indice < inventario.Length)
            return inventario[indice];
        return 0;
    }

    public int ObtenerCantidad(string nombreMaterial)
    {
        for (int i = 0; i < materiales.Length; i++)
        {
            if (materiales[i].nombre == nombreMaterial)
                return inventario[i];
        }
        return 0;
    }

    void ValidarReferencias()
    {
        if (previewTilemap == null) Debug.LogError("❌ previewTilemap NO asignado!");
        if (obstacleTilemap == null) Debug.LogError("❌ obstacleTilemap NO asignado!");
        if (buildTilemap == null) Debug.LogError("❌ buildTilemap NO asignado!");
        if (materiales == null || materiales.Length == 0)
            Debug.LogError("❌ No hay materiales asignados!");
    }

  

    void OnDrawGizmosSelected()
    {
        if (!mostrarRadioAlcance) return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, radioAlcance);

        if (Application.isPlaying)
        {
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorldPos.z = 0;
            Vector3Int cellPos = previewTilemap.WorldToCell(mouseWorldPos);
            Vector3 worldPos = buildTilemap.GetCellCenterWorld(cellPos);

            bool enAlcance = Vector3.Distance(transform.position, worldPos) <= radioAlcance;
            Gizmos.color = enAlcance ? Color.green : Color.red;
            Gizmos.DrawWireCube(worldPos, Vector3.one);
        }
    }
}

[System.Serializable]
public class BuildingMaterial
{
    public string nombre = "Material";
    public TileBase tilePreview;
    public TileBase tileToBuild;
    [Range(0, 1000)]
    public float vidaMaxima = 100f;
}