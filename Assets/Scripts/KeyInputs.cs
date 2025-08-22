using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class KeyInputs : MonoBehaviour
{
    // Gets start menu inputs
    void Update()
    {
        if (Input.GetKey("s"))
        {
            //start scene
            SceneManager.LoadScene(2);
        }
        if (Input.GetKey("c"))
        {
            //credits scene
            SceneManager.LoadScene(4);
        }
        if (Input.GetKey("q"))
        {
            //quit game
            Application.Quit();
        }
        if (Input.GetKey("h"))
        {
            //start screne
            SceneManager.LoadScene(0);
        }
    }
}
