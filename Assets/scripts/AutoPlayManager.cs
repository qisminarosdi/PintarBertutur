using UnityEngine;

public class AutoPlayManager : MonoBehaviour
{
    public static AutoPlayManager Instance;
    public bool isAutoPlayOn = false;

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
