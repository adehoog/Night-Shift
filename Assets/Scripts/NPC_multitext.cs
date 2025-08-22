using System.Diagnostics;
using System.Net.Mime;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NPC_multitext : MonoBehaviour
{
    private Text message;
    private Image box;
    private bool notHit;
    private Text continueB;
    [SerializeField] string character;
    [SerializeField] List<string> messages;
    [SerializeField] string done_message;

    void Start()
    {
        message = GameObject.Find("Message").GetComponent<Text>();
        message.text = "";
        notHit=true;

        box = GameObject.Find("Dialogue_Box").GetComponent<Image>();
        box.enabled = false;

        continueB = GameObject.Find("Continue").GetComponent<Text>();
        continueB.text = ""; 
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && notHit)
        {
            StartCoroutine(displayText(other));
        }
        
        else if(other.gameObject.tag == "Player" && !notHit)
        {
            box.enabled = true;
            continueB.text = "Press \"enter\" to continue...";
            if (character != ""){
                message.text = character + ":\n" + done_message;
            }
            else{
                message.text = "\n" + done_message;
            }
            continueB.text = "";
        }
    }

    IEnumerator displayText(Collider other)
    {
        box.enabled = true;
        continueB.text = "Press \"enter\" to continue...";
        if (character != ""){
            message.text = character + ":\n" + messages[0];
        }
        else{
            message.text = "\n" + messages[0];
        }
        // other.gameObject.GetComponent<PlayerController>().isControllable = false;

        for (int i = 1; i < messages.Count; i++)
        {   
            while (!Input.GetKeyDown(KeyCode.Return))
            {
                yield return null;
            }
            if (character != ""){
                message.text = character + ":\n" + messages[i];
            }
            else{
                message.text = "\n" + messages[i];
            }

            yield return null;
        }

        message.text = "";
        box.enabled = false;
        continueB.text = "";
        // other.gameObject.GetComponent<PlayerController>().isControllable = true;
        notHit = false;
    }
    
    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            message.text = "";
        }

        continueB.text = "";
        box.enabled = false;
    }
}
