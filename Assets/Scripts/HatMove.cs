using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HatMove : MonoBehaviour
{
    public GameObject hat;
    public float amplitude = 0.5f;
    public float frequency = 1f;

    public void Update()
    {
        float y = Mathf.Sin(Time.fixedTime * Mathf.PI * frequency) * amplitude;
        hat.transform.position = new Vector3(hat.transform.position.x, y + hat.transform.position.y, hat.transform.position.z);
    }
}
