using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CompareTag : MonoBehaviour
{
    public GameObject wetIcon;
    public GameObject progressBar;
    public bool canProgress = false;
    private bool isWet;


    void Start()
    {
       canProgress = true;
        
    }
    void wetCheck()
    {


    }

    // Update is called once per frame
    void Update()
    {
        
    }
    

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && canProgress == true)
        {
          wetIcon.SetActive(true);
          progressBar.SetActive(true);
        }
        if (other.CompareTag("Plate"))
        {
          wetIcon.SetActive(false);
          canProgress = true;
        }

    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
          wetIcon.SetActive(false);
          progressBar.SetActive(false);

        }
        
    }
    
   
    
}
