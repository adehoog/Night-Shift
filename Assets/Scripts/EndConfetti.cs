using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Diagnostics;
using System.Net.Mime;
using System;
using UnityEngine.SceneManagement;

public class EndConfetti : MonoBehaviour
{

    public GameObject confetti;
    int count = 0;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return)){
            count++;
        }
        if (count == 4){
            confetti.SetActive(false);
            count++;
        }
    }
}
