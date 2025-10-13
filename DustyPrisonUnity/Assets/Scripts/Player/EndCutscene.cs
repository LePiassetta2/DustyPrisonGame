using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndCutscene : MonoBehaviour
{
   
    public UIManager ui;

    void Start()
    {
        ui = FindObjectOfType<UIManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider collision)
{
    Debug.Log("Colidiu com: " + collision.gameObject.name);

    if (collision.gameObject.CompareTag("Player"))
    {
        Look.UnLockCursor();
        if (ui == null)
        {
            ui = FindObjectOfType<UIManager>();
        }

        if (ui != null)
        {
            ui.CutsceneFinal();
        }
        else
        {
            Debug.LogError("UIManager não encontrado na cena!");
        }
    }
}

}
