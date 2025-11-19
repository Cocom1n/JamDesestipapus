using UnityEngine;
using TMPro;

/// <summary>
/// Script helper para configurar automáticamente la UI del BuildingSystem
/// Adjúntalo al mismo GameObject que tiene BuildingSystem
/// </summary>
[RequireComponent(typeof(BuildingSystem))]
public class BuildingUIHelper : MonoBehaviour
{
    [Header("⚙️ Configuración Automática")]
    [SerializeField] private bool crearUIAutomaticamente = true;

    [Header("Estilo del Texto")]
    [SerializeField] private int tamañoFuente = 24;
    [SerializeField] private Color colorTexto = Color.white;
    [SerializeField] private bool usarSombra = true;

    void Start()
    {
        if (crearUIAutomaticamente)
        {
            CrearUIInventario();
        }
    }

    void CrearUIInventario()
    {
        BuildingSystem buildingSystem = GetComponent<BuildingSystem>();

        // Buscar si ya existe un Canvas en la escena
        Canvas canvas = FindFirstObjectByType<Canvas>();

        if (canvas == null)
        {
            Debug.LogWarning("⚠️ No se encontró un Canvas en la escena. Por favor crea uno manualmente.");
            return;
        }

        // Crear GameObject para el texto
        GameObject textoObj = new GameObject("TextoInventario");
        textoObj.transform.SetParent(canvas.transform, false);

        // Agregar TextMeshProUGUI
        TextMeshProUGUI texto = textoObj.AddComponent<TextMeshProUGUI>();

        // Configurar el texto
        texto.fontSize = tamañoFuente;
        texto.color = colorTexto;
        texto.alignment = TextAlignmentOptions.Center;
        texto.enableAutoSizing = false;

        // Configurar RectTransform
        RectTransform rectTransform = textoObj.GetComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(200, 50);

        // Sombra opcional
        if (usarSombra)
        {
            var shadow = textoObj.AddComponent<UnityEngine.UI.Shadow>();
            shadow.effectColor = new Color(0, 0, 0, 0.5f);
            shadow.effectDistance = new Vector2(2, -2);
        }

        Debug.Log("✅ UI de inventario creada automáticamente");
    }
}