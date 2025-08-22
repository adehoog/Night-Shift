using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Diagnostics;
using System.Net.Mime;
using System;
using UnityEngine.SceneManagement;

public class HideShowButton : MonoBehaviour
{
    public GameObject tasklist;
    public GameObject hide;
    public GameObject show;
    // bool hidden = false;

    // Start is called before the first frame update
    void Start()
    {
        // tasklist = GameObject.Find("Typewriter");
        // hide = GameObject.Find("Hide_Tasks");
        // show = GameObject.Find("Show_Tasks");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q) && tasklist.activeInHierarchy){
            //hide stuff
            tasklist.SetActive(false);
            hide.SetActive(false);
            show.SetActive(true);
            // hidden = true;
        }
        else if (Input.GetKeyDown(KeyCode.Q) && !tasklist.activeInHierarchy){
            //show stuff
            tasklist.SetActive(true);
            hide.SetActive(true);
            show.SetActive(false);
            // hidden = false;
        }
    }

    // void onGUI(){
    //     Event e = Event.current;
    //     if (e.isKey){
    //         if
    //     }
    // }
}
