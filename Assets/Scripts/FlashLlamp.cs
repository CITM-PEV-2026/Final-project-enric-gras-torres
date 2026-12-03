using UnityEngine;

public class FlashLlamp : MonoBehaviour
{
    void Start()
    {
        Light llum = GetComponent<Light>();
        if (llum != null)
        {
            Destroy(llum, 0.2f); // Apaga la llum als 0,2 segons
        }
    }
}