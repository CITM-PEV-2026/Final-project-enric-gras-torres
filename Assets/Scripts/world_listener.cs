using UnityEngine;

public class worl_listener : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        world_manager.Instance.OnWorldStateChanged += OnChanged;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDestroy()
    {
        if (world_manager.Instance != null)
            world_manager.Instance.OnWorldStateChanged -= OnChanged;
    }

    private void OnChanged(float newState)
    {
        Debug.Log(name + " ha detectat el canvi: " + newState);
    }
}
