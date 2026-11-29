using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Start is called before the first frame update

    void Start(){
        Cursor.lockState = CursorLockMode.None;
    }
    void Play() {
        SceneManager.LoadScene(1);
    }

    void OpenSettings(){
        Cursor.lockState = CursorLockMode.None;
    }

    void Quit(){
        Application.Quit();
    }
}
