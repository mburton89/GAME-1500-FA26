using UnityEngine;

public class MusicKeeper : MonoBehaviour
{
    public static MusicKeeper Instance;

    void Awake()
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
