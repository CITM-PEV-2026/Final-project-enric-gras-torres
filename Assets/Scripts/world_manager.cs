using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.XR;

public class world_manager : MonoBehaviour
{

    public static world_manager Instance;

    public float worldState = 0f;   

    public event Action<float> OnWorldStateChanged;

    public bool debugMode = false;
    private MyActions controls;
    public GameObject player;
    public Canvas canvas;

    private void Awake()
    {
        Instance = this;

        controls = new MyActions();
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

    private void OnEnable()
    {
        controls.DebugMode.Enable();
        controls.DebugMode.PlayerType.performed += OnPlayerTypeChange;
        Instance.OnWorldStateChanged += OnChanged;
    }

    private void OnDisable() {
        controls.DebugMode.PlayerType.performed -= OnPlayerTypeChange;
        Instance.OnWorldStateChanged -= OnChanged;
        controls.DebugMode.Disable();
    }

    private void OnPlayerTypeChange(InputAction.CallbackContext context)
    {

        if (!debugMode) return;

        StaffType staffType = player.GetComponent<staff>().staffType;

        switch (context.control)
        {
            case KeyControl key when key.keyCode == Key.Digit1:
                ChangeStaffType(StaffType.Human);
                ChangeDebugDisplay(GetStaffType().ToString(), Color.yellow);
                break;

            case KeyControl key when key.keyCode == Key.Digit2:
                ChangeStaffType(StaffType.Angel);
                ChangeDebugDisplay(GetStaffType().ToString(), Color.green);
                break;

            case KeyControl key when key.keyCode == Key.Digit3:
                ChangeStaffType(StaffType.Demon);
                ChangeDebugDisplay(GetStaffType().ToString(), Color.red);
                break;
        }              

        CancelInvoke(nameof(EmptyDebugDisplay));
        Invoke(nameof(EmptyDebugDisplay), 1.0f);

        Debug.Log(GetStaffType());
    }

    private void ChangeStaffType(StaffType staffType)
    {
        player.GetComponent<staff>().staffType = staffType;
    }

    private StaffType GetStaffType()
    {
        return player.GetComponent<staff>().staffType;
    }

    private void ChangeDebugDisplay(String text)
    {
        TextMeshProUGUI debugDisplay = canvas.transform.Find("DebugDisplay").GetComponent<TextMeshProUGUI>();
        debugDisplay.text = text;
    }

    private void ChangeDebugDisplay(String text, Color color)
    {
        TextMeshProUGUI debugDisplay = canvas.transform.Find("DebugDisplay").GetComponent<TextMeshProUGUI>();
        debugDisplay.text = text;
        debugDisplay.color = color;
    }

    private void EmptyDebugDisplay()
    {
        ChangeDebugDisplay("");
    }

    private void OnChanged(float newState)
    {
        TextMeshProUGUI worldStateDisplay = canvas.transform.Find("WorldStateDisplay").GetComponent<TextMeshProUGUI>();
        string stateString = newState > 0.01f ? "<color=#4FC3F7>Utopic</color>" : newState < -0.01f ? "<color=red>Dystopic</color>" : "Neutral";
        worldStateDisplay.text = "World State: " + newState.ToString("0.00") + " " + stateString;
    }
}
