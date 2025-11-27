using UnityEngine;

public class DesbloquearHabilidades : MonoBehaviour
{
    [SerializeField] private Jefe jefe;

    private DisparoLazo disparoLazo;
    private PlayerGlide playerGlide;

    private void Start()
    {
        // Buscar scripts en la escena
        disparoLazo = FindObjectOfType<DisparoLazo>();
        playerGlide = FindObjectOfType<PlayerGlide>();

        // Suscribirse al evento de muerte del jefe
        if (jefe != null)
            jefe.OnMorir += ActivarHabilidades;

        // Si ya estaba desbloqueado antes, activarlos
        if (HabilidadesPersistente.Instance != null && HabilidadesPersistente.Instance.lazoDesactivado)
        {
            ActivarHabilidades();
        }
        else
        {
            if (disparoLazo != null) disparoLazo.enabled = false;
            if (playerGlide != null) playerGlide.enabled = false;
        }
    }

    private void OnDestroy()
    {
        if (jefe != null)
            jefe.OnMorir -= ActivarHabilidades;
    }

    private void ActivarHabilidades()
    {
        if (disparoLazo != null) disparoLazo.enabled = true;
        if (playerGlide != null) playerGlide.enabled = true;

        // Guardar estado desbloqueado
        if (HabilidadesPersistente.Instance != null)
            HabilidadesPersistente.Instance.lazoDesactivado = true;
    }
}