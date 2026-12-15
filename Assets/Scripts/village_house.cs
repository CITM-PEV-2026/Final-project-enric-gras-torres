using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class village_house : MonoBehaviour
{
    [Header("Utòpic: núvol")]
    [SerializeField] GameObject cloudPrefab;        // opcional: si és buit, es crea un núvol blanc senzill
    [SerializeField] float solapament = 0.3f;       // quant puja el núvol dins la casa (més = la subjecta més amunt)
    [SerializeField] float tempsAparicio = 1.5f;    // segons que triga el núvol a aparèixer
    [SerializeField] float altura = 5f;             // quant puja la casa
    [SerializeField] float velocitat = 2f;          // velocitat de pujada/baixada
    [SerializeField] float balanceig = 0.2f;        // moviment suau de flotar

    [Header("Distòpic: foc")]
    [SerializeField] GameObject firePrefab;
    [SerializeField] Color colorDanyat = new Color(0.15f, 0.1f, 0.08f);

    float yInicial;
    float yObjectiu;
    GameObject cloud;
    GameObject fire;
    Vector3 escalaNuvol;
    float tempsNuvol;
    bool flotant = false;

    List<Renderer> renderers = new List<Renderer>();
    List<Color> colorsOriginals = new List<Color>();

    void Start()
    {
        yInicial = transform.position.y;
        yObjectiu = yInicial;

        foreach (var r in GetComponentsInChildren<MeshRenderer>())
        {
            renderers.Add(r);
            colorsOriginals.Add(r.material.GetColor("_BaseColor"));
        }
    }

    void Update()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame) Normal();
            if (Keyboard.current.digit2Key.wasPressedThisFrame) Utopic();
            if (Keyboard.current.digit3Key.wasPressedThisFrame) Distopic();
        }

        // 1) El núvol apareix (creix des de zero) sota la casa
        if (cloud != null && tempsNuvol < tempsAparicio)
        {
            tempsNuvol += Time.deltaTime;
            float t = Mathf.Clamp01(tempsNuvol / tempsAparicio);
            cloud.transform.localScale = escalaNuvol * t;

            // 2) Quan ja ha aparegut, la casa comença a flotar
            if (t >= 1f) flotant = true;
        }

        // Moviment de flotar (amb una petita oscil·lació)
        if (flotant)
            yObjectiu = yInicial + altura + Mathf.Sin(Time.time * 2f) * balanceig;

        // Moviment vertical amb Translate (casa + núvol fill)
        float diferencia = yObjectiu - transform.position.y;
        if (Mathf.Abs(diferencia) > 0.01f)
        {
            float pas = Mathf.Sign(diferencia) * Mathf.Min(velocitat * Time.deltaTime, Mathf.Abs(diferencia));
            transform.Translate(0, pas, 0, Space.World);
        }
    }

    void Normal()
    {
        Neteja();
        yObjectiu = yInicial;
        Pintar(0f);
    }

    void Utopic()
    {
        Neteja();
        Pintar(0f);
        yObjectiu = transform.position.y;   // es queda quieta fins que surt el núvol

        // Calcula la mida i la part inferior de la casa
        Bounds caixa = renderers[0].bounds;
        foreach (var r in renderers) caixa.Encapsulate(r.bounds);

        // Crea el núvol
        if (cloudPrefab != null)
        {
            cloud = Instantiate(cloudPrefab);
        }
        else
        {
            cloud = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            cloud.transform.localScale = new Vector3(caixa.size.x * 1.3f, 1.2f, caixa.size.z * 1.3f);
            Destroy(cloud.GetComponent<Collider>());
        }

        // Mesura el núvol i el col·loca perquè la seva part de dalt toqui la part de baix de la casa
        var rendersNuvol = cloud.GetComponentsInChildren<Renderer>();
        if (rendersNuvol.Length > 0)
        {
            Bounds caixaNuvol = rendersNuvol[0].bounds;
            foreach (var r in rendersNuvol) caixaNuvol.Encapsulate(r.bounds);

            float yDesitjada = caixa.min.y + solapament;      // part de dalt del núvol
            Vector3 pos = cloud.transform.position;
            pos.x += caixa.center.x - caixaNuvol.center.x;    // centrat sota la casa
            pos.z += caixa.center.z - caixaNuvol.center.z;
            pos.y += yDesitjada - caixaNuvol.max.y;
            cloud.transform.position = pos;
        }

        cloud.transform.SetParent(transform);            // el núvol és fill de la casa
        escalaNuvol = cloud.transform.localScale;        // mida final
        cloud.transform.localScale = Vector3.zero;       // comença invisible
        tempsNuvol = 0f;
    }

    void Distopic()
    {
        Neteja();
        yObjectiu = yInicial;
        Pintar(1f);   // casa danyada (fosca)

        if (firePrefab != null)
        {
            fire = Instantiate(firePrefab, transform.position, Quaternion.identity);
            fire.transform.SetParent(transform);
        }
    }

    void Neteja()
    {
        flotant = false;
        if (cloud != null) Destroy(cloud);
        if (fire != null) Destroy(fire);
    }

    // 0 = color original, 1 = completament danyada
    void Pintar(float quant)
    {
        for (int i = 0; i < renderers.Count; i++)
            renderers[i].material.SetColor("_BaseColor",
                Color.Lerp(colorsOriginals[i], colorDanyat, quant));
    }
}