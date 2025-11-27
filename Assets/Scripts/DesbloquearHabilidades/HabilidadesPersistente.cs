using UnityEngine;

public class HabilidadesPersistente : MonoBehaviour
{
    public static HabilidadesPersistente Instance;

    public bool lazoDesbloqueado = false;
    public bool glideDesbloqueado = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}