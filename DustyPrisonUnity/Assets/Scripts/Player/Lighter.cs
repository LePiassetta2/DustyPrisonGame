using UnityEngine;

public class Lighter : MonoBehaviour
{
    public Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) // só para testar
        {
            anim.SetTrigger("ActiveLighter");
        }
    }
}
