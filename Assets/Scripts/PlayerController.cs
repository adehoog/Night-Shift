using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{

    private Rigidbody rb;
    private Animator m_Animator;
    public bool isControllable = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        m_Animator = gameObject.GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        if (isControllable){
            var x = Input.GetAxis("Horizontal") * Time.deltaTime * 150.0f;
            var z = Input.GetAxis("Vertical") * Time.deltaTime * 4.0f;

            transform.Rotate(0, x, 0);
            transform.Translate(0, 0, z);

            if (rb.velocity.magnitude > 0)
            {
                GetComponent<Animator>().SetBool("IsRunning", true);
            }
            else
            {
                GetComponent<Animator>().SetBool("IsRunning", false);
            }
        }
    }
}