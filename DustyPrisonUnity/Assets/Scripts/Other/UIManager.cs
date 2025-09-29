using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    public GameObject greenDot;
    public GameObject mobileBinds;
 

    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
    #if UNITY_STANDALONE || UNITY_EDITOR
        if (mobileBinds != null)
            //mobileBinds.SetActive(false);
            //Cursor.lockState = CursorLockMode.Locked;
        Debug.Log("PC detectado → Objeto desativado");
    #elif UNITY_ANDROID || UNITY_IOS
        //Cursor.lockState = CursorLockMode.None;
        Debug.Log("Celular detectado");
    #endif
    }

    void Update()
    {
        
    }

    public void SetGreenDot(bool state)
    {
        greenDot.SetActive(state);
    }

}
