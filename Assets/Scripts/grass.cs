using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class grass : MonoBehaviour
{
    [Header("Velocitat del canvi")]
    [SerializeField] float passPerTret = 0.1f;        // quant canvia el nivell a cada tret

    [Header("Angel (utòpic)")]
    [SerializeField] float creixementMaxim = 2f;      // quant creix a nivell +1 (2 = el triple)

    [Header("Demon (distòpic)")]
    [SerializeField] float encongimentMaxim = 0.5f;   // quant s'encongeix a nivell -1 (0 = no s'encongeix)
    [SerializeField] Color colorMarro = new Color(0.45f, 0.3f, 0.1f);

    List<Transform> herbes = new List<Transform>();
    List<Vector3> escalesOriginals = new List<Vector3>();
    List<Renderer> renderers = new List<Renderer>();
    List<Color> colorsOriginals = new List<Color>();

    float nivell = 0f;   // -1 = distòpic, 0 = normal, +1 = utòpic
    int mode = 1;        // 1 = Human, 2 = Angel, 3 = Demon

    void Start()
    {
        // Agafa aquest objecte i tots els seus fills
        foreach (var r in GetComponentsInChildren<MeshRenderer>())
        {
            herbes.Add(r.transform);
            escalesOriginals.Add(r.transform.localScale);
            renderers.Add(r);
            colorsOriginals.Add(r.material.GetColor("_BaseColor"));
        }
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // Canvi de mode amb les tecles 1, 2 i 3
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            mode = 1;
            nivell = 0f;   // Human: tot torna a la normalitat
            Aplicar();
        }
        if (Keyboard.current.digit2Key.wasPressedThisFrame) mode = 2;
        if (Keyboard.current.digit3Key.wasPressedThisFrame) mode = 3;

        // Cada tret (clic esquerre) canvia el nivell progressivament
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (mode == 2) nivell = Mathf.Min(nivell + passPerTret, 1f);
            if (mode == 3) nivell = Mathf.Max(nivell - passPerTret, -1f);
            Aplicar();
        }
    }

    void Aplicar()
    {
        float creix = Mathf.Max(nivell, 0f);    // 0..1 (només si és utòpic)
        float marro = Mathf.Max(-nivell, 0f);   // 0..1 (només si és distòpic)

        for (int i = 0; i < herbes.Count; i++)
        {
            // Escala vertical: creix amb Angel, s'encongeix una mica amb Demon
            Vector3 s = escalesOriginals[i];
            s.y = escalesOriginals[i].y * (1f + creix * creixementMaxim - marro * encongimentMaxim);
            herbes[i].localScale = s;

            // Color: del verd original cap al marró segons el nivell distòpic
            renderers[i].material.SetColor("_BaseColor",
                Color.Lerp(colorsOriginals[i], colorMarro, marro));
        }
    }
}