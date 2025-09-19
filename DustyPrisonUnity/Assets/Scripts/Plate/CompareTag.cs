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
        if (other.CompareTag("Player") && canProgress)
        {
  
          progressBar.SetActive(true);
        }
        else if (other.CompareTag("Player") && canProgress == false)
        {
          wetIcon.SetActive(true);
        }    
        if (other.CompareTag("Sun"))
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
