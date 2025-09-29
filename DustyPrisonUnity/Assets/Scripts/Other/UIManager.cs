using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    public GameObject greenDot;
 

    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        //
    }

    void Update()
    {
        
    }

    public void SetGreenDot(bool state)
    {
        greenDot.SetActive(state);
    }

}
