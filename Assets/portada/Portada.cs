using UnityEngine;
using UnityEngine.SceneManagement;

public class Portada : MonoBehaviour
{
    // Allibera el ratolí per poder clicar el botó
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Carrega l'escena del joc
    public void Play()
    {
        SceneManager.LoadScene("mainscene");
    }
}