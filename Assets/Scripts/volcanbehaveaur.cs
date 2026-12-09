using UnityEngine;

public class VolcanoEffects : MonoBehaviour
{
    public ParticleSystem humo;
    public ParticleSystem piedras;
    public ParticleSystem confeti;

    public staff jugador;

    private MyActions controls;

    void Awake()
    {
        controls = new MyActions();
    }

    void OnEnable()
    {
        controls.CharacterController.Enable();
    }

    void OnDisable()
    {
        controls.CharacterController.Disable();
    }

    void Update()
    {
        if (controls.CharacterController.Cast.WasPerformedThisFrame())
        {
            if (jugador.staffType == StaffType.Demon)
            {
                confeti.Stop();
                humo.Play();
                piedras.Play();
            }
            else if (jugador.staffType == StaffType.Angel)
            {
                humo.Stop();
                piedras.Stop();
                confeti.Play();
            }
        }
    }
}