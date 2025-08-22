 using UnityEngine;
 using System.Collections;
 
 public class CameraFollow2 : MonoBehaviour
 {
     [SerializeField]
     private Transform target;
 
     [SerializeField]
     private Vector3 offsetPosition;
 
     [SerializeField]
     private Space offsetPositionSpace = Space.Self;
 
     [SerializeField]
     private bool lookAt = true;

    public Transform Obstruction;

    private void Start()
    {
        Obstruction = target;
    }

    private void Update()
     {
         Refresh();
         ViewObstructed();
     }

    private void ViewObstructed()
    {
        RaycastHit hit;

        if(Physics.Raycast(transform.position, target.position - transform.position, out hit, 5.5f))
        {
            if(hit.collider.gameObject.tag != "Player" && hit.collider.gameObject.tag == "Wall")
            {
                Obstruction = hit.transform;
                if (Vector3.Distance(Obstruction.position, transform.position) >= 3f && Vector3.Distance(transform.position, target.position) >= 1.5f)
                {
                    if (Obstruction.gameObject.GetComponent<MeshRenderer>() != null)
                    {
                        Color color = Obstruction.gameObject.GetComponent<MeshRenderer>().material.color;
                        color.a = 0;
                        Obstruction.gameObject.GetComponent<MeshRenderer>().material.color = color;
                    }
                }
            }
        }
        else
        {
            if (Obstruction.gameObject.GetComponent<MeshRenderer>() != null)
            {
                Color color = Obstruction.gameObject.GetComponent<MeshRenderer>().material.color;
                color.a = 1;
                Obstruction.gameObject.GetComponent<MeshRenderer>().material.color = color;
            }
        }
    }

    public void Refresh()
     {
         if(target == null)
         {
             Debug.LogWarning("Missing target ref !", this);
 
             return;
         }
 
         // compute position
         if(offsetPositionSpace == Space.Self)
         {
             transform.position = target.TransformPoint(offsetPosition);
         }
         else
         {
             transform.position = target.position + offsetPosition;
         }
 
         // compute rotation
         if(lookAt)
         {
             transform.LookAt(target);
         }
         else
         {
             transform.rotation = target.rotation;
         }
     }
 }