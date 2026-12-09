using UnityEngine;

public class sky_behaviour : MonoBehaviour
{
    private float worldModifier = 0.1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        world_manager.Instance.OnWorldStateChanged += OnChanged;
    }

    private void OnDisable()
    {
        world_manager.Instance.OnWorldStateChanged -= OnChanged;
    }

    private void OnChanged(float newState)
    {


    }//world_manager.Instance.AddModifier(worldModifier);
}
