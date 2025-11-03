using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CompareTagBowl : MonoBehaviour
{
    [SerializeField]private GameObject trituredRice;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Metal") && Bar.seco == true)
        {
            Destroy(gameObject);

            Quaternion rotacaoFixa = Quaternion.Euler(-90f, 0f, 0f);
            Instantiate(trituredRice, transform.position, rotacaoFixa);
        }
    }
}
