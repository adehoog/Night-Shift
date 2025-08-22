using System.Diagnostics;
using System.Net.Mime;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class BossMonologue : MonoBehaviour
{
    private Text message;
    private Image box;
    [SerializeField] List<string> messages;
    [SerializeField] int returnLevel;
    [SerializeField] int secondsToWait;

    void Start()
    {
        message = GameObject.Find("Message").GetComponent<Text>();
        message.text = "";

        box = GameObject.Find("Dialogue_Box").GetComponent<Image>();
        box.enabled = false;

        StartCoroutine(displayText());
        //SceneManager.LoadScene(return_level);
    }

    IEnumerator displayText()
    {
        box.enabled = true;
        message.text = "\n" + messages[0];

        for (int i = 1; i < messages.Count; i++)
        {   
            while (!Input.GetKeyDown(KeyCode.Return))
            {
                yield return null;
            }
            message.text = "\n" + messages[i];

            yield return null;
        }

        message.text = "";
        GameObject.Find("Continue").GetComponent<Text>().text = "";
        box.enabled = false;

        yield return new WaitForSecondsRealtime(secondsToWait);
        SceneManager.LoadScene(returnLevel);
    }
}
