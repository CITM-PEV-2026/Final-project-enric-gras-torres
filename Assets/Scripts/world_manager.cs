using System;
using UnityEngine;

public class world_manager : MonoBehaviour
{

    public static world_manager Instance;

    public float worldState = 0f;   

    public event Action<float> OnWorldStateChanged;

    private void Awake()
    {
        Instance = this;
    }

    public void AddModifier(float amount)
    {
        worldState += amount;
        worldState = Mathf.Clamp(worldState, -1f, 1f);

        Debug.Log("World state: " + worldState);

        OnWorldStateChanged?.Invoke(worldState);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
