using UnityEngine;

public class HabilidadesPersistente : MonoBehaviour
{
    public static HabilidadesPersistente Instance;
    public bool lazoDesactivado = false;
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