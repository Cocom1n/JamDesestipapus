using UnityEngine;
using UnityEngine.Tilemaps;

public class BuildedTile : MonoBehaviour, IDaniable
{
    private float vidaActual;
    private float vidaMaxima;
    private Vector3Int posicionTile;
    private Tilemap tilemap;
    private string nombreMaterial;

    public void Inicializar(float vida, Vector3Int pos, Tilemap tm, string nombre)
    {
        vidaMaxima = vida;
        vidaActual = vida;
        posicionTile = pos;
        tilemap = tm;
        nombreMaterial = nombre;

        Debug.Log($"🏗️ Tile inicializado: {nombreMaterial} con {vidaMaxima} HP en {pos}");
    }

    public void RecibirDanio(float cantidad)
    {
        vidaActual -= cantidad;

        float porcentaje = (vidaActual / vidaMaxima) * 100f;
        Debug.Log($"💥 {nombreMaterial} dañado: {vidaActual:F0}/{vidaMaxima} HP ({porcentaje:F0}%)");

        if (vidaActual <= 0)
        {
            Destruir();
        }
    }

    void Destruir()
    {
        Debug.Log($"💀 {nombreMaterial} destruido en {posicionTile}");

        // Remover el tile del tilemap
        if (tilemap != null)
        {
            tilemap.SetTile(posicionTile, null);
        }

        // Destruir el GameObject
        Destroy(gameObject);
    }

    // Métodos opcionales para debug y UI
    public float ObtenerVidaPorcentaje()
    {
        return vidaActual / vidaMaxima;
    }

    public float ObtenerVidaActual()
    {
        return vidaActual;
    }

    // Para visualizar en Scene View
    void OnDrawGizmos()
    {
        if (vidaActual > 0)
        {
            // Color según la vida
            float porcentaje = vidaActual / vidaMaxima;
            Gizmos.color = Color.Lerp(Color.red, Color.green, porcentaje);
            Gizmos.DrawWireCube(transform.position, Vector3.one * 0.9f);
        }
    }
}