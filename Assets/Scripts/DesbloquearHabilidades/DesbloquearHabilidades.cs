using UnityEngine;

public class DesbloquearHabilidades : MonoBehaviour
{
    [SerializeField] Jefe jefe;
    DisparoLazo disparoLazo;
    PlayerGlide playerGlide;

    private void Start()
    {
        disparoLazo = FindObjectOfType<DisparoLazo>();
        playerGlide = FindObjectOfType<PlayerGlide>();
        if (disparoLazo != null && playerGlide != null)
        {
            disparoLazo.enabled = false;
            playerGlide.enabled = false;
        }
        if (jefe != null)
        {
            jefe.OnMorir += ActivarHabilidades; 
        }
    }
    private void OnDestroy()
    {
        if (jefe != null)
        {
            jefe.OnMorir -= ActivarHabilidades;
        }
    }
    private void ActivarHabilidades() 
    {
        if (disparoLazo != null && playerGlide != null)
        {
            disparoLazo.enabled = true;
            playerGlide.enabled = true;
        }
    }
}