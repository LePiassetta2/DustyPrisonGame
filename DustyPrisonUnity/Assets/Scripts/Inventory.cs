using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static List<string> inventoryItems = new List<string>();
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    void inventoryCheck()
    {
        if(Input.GetKeyUp(KeyCode.E))
        {
            foreach (string nome in inventoryItems)
            {
                Debug.Log(nome);
}
        }
    }
}
