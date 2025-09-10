using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IsWetBallon : MonoBehaviour
{
    // Start is called before the first frame update
    private Transform cam;

    void Start()
    {
        cam = Camera.main.transform;
    }

    void LateUpdate()
    {
        transform.LookAt(transform.position + cam.forward);
    }
}
    
