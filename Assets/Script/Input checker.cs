using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
public class Inputchecker : MonoBehaviour
{   
    void Update()
    {   
        if (Keyboard.current.anyKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("Game");
        }
    }
}
