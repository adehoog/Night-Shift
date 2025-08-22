using System.Diagnostics;
using System.Net.Mime;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Update_Tasks : MonoBehaviour
{
    private Text message;
    [SerializeField] List<string> messages;

    void Start() {
        message = GameObject.Find("Tasks").GetComponent<Text>();
        message.text = "";

        StartCoroutine(displayText());
    }

    void Update() {
        StartCoroutine(displayText());
    }

    IEnumerator displayText() {
        message.text = "Task List:";

        int count = 1;
        for (int i = 0; i < messages.Count; i++)
        {
            if (TasksCompleted.get(i) == 0){
                message.text += "\n" + count + ". " + messages[i];
                count++;
            }
            yield return null;
        }
    }
}
