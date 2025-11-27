using UnityEngine;

public class ResetDesbloqueo : MonoBehaviour
{
    private void Start()
    {
        if (HabilidadesPersistente.Instance != null)
        {
            HabilidadesPersistente.Instance.lazoDesbloqueado = false;
            HabilidadesPersistente.Instance.glideDesbloqueado = false;
        }
    }
}
