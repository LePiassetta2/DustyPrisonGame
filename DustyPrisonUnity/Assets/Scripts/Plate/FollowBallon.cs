using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowBallon : MonoBehaviour
{
    private Transform cam;

    void Start()
    {
        cam = Camera.main.transform;
    }

    void LateUpdate()
    {
        // Cria uma direção apenas no plano XZ (sem inclinação vertical)
        Vector3 targetPos = new Vector3(cam.position.x, transform.position.y, cam.position.z);
        Vector3 direction = targetPos - transform.position;

       
    }
}
