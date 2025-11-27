using UnityEngine;

public class DesbloquearHabilidades : MonoBehaviour
{
    [SerializeField] private Jefe jefe;

    private DisparoLazo disparoLazo;
    private PlayerGlide playerGlide;

    private void Start()
    {
        // Buscar scripts
        disparoLazo = FindObjectOfType<DisparoLazo>();
        playerGlide = FindObjectOfType<PlayerGlide>();

        // Suscribirse a muerte del jefe
        if (jefe != null)
            jefe.OnMorir += ActivarHabilidades;

        // Si ya estaba desbloqueado (por venir de otra escena)
        if (HabilidadesPersistente.Instance != null && HabilidadesPersistente.Instance.lazoDesbloqueado)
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

        if (HabilidadesPersistente.Instance != null)
        {
            HabilidadesPersistente.Instance.lazoDesbloqueado = true;
            HabilidadesPersistente.Instance.glideDesbloqueado = true;
        }
    }
}