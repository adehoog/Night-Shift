using System.Diagnostics;
using System.Net.Mime;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TaskController : MonoBehaviour
{
    public Animator anim;
    private bool taskIncomplete;
    private Text message;
    private Image box;

    void Start()
    {
        box = GameObject.Find("Dialogue_Box").GetComponent<Image>();
        box.enabled = false;

        taskIncomplete = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && taskIncomplete)
        {
            message = GameObject.Find("Message").GetComponent<Text>();
            message.text = "";

            box.enabled = true;
            message.text = "\nTask Completed!";

            anim.Play("Take 001", 0, 0.0f);
            taskIncomplete = false;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            box.enabled = false;
            message.text = "";
        }
    }

}
