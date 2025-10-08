using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColliderCheckForIcons : MonoBehaviour
{
    public GameObject wetIcon;
    public GameObject progressBar;
    public static bool canProgress = false;
    public static bool isWet = true;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && canProgress && isWet == true)
        {
  
          progressBar.SetActive(true);
        }
        else if (other.CompareTag("Player") && canProgress == false && isWet == true)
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
        if (other.CompareTag("Sun"))
        {
          canProgress = false;
        }
    }
    
   
    
}
