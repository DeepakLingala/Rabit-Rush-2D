using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    private static BackgroundMusic instance;

    private void Awake()
    {
        // If there's already an instance and it's not this, destroy this one
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Make this the instance and don't destroy on scene load
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
