using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class lake : MonoBehaviour
{
    List<MeshRenderer> llacs = new List<MeshRenderer>();

    void Start()
    {
        // Agafa tots els objectes que es diuen "Lake"
        foreach (var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            if (r.gameObject.name == "Lake")
                llacs.Add(r);

        Normal(); // comença en Human
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame) Normal();    
        if (Keyboard.current.digit2Key.wasPressedThisFrame) Utopic();    
        if (Keyboard.current.digit3Key.wasPressedThisFrame) Distopic();  
    }

    void Normal()
    {
        foreach (var r in llacs)
        {
            r.enabled = true;
            r.material.SetColor("_BaseColor", new Color(0.2f, 0.8f, 0.75f, 0.8f));
            r.material.SetFloat("_Smoothness", 0.6f);
        }
    }

    void Utopic()
    {
        foreach (var r in llacs)
        {
            r.enabled = true;
            r.material.SetColor("_BaseColor", new Color(0.6f, 1f, 1f, 0.3f));
            r.material.SetFloat("_Smoothness", 1f);
        }
    }

    void Distopic()
    {
        foreach (var r in llacs)
            r.enabled = false;
    }
    //hols
}