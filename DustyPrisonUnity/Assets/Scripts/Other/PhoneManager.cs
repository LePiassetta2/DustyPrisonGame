using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PhoneManager : MonoBehaviour
{
     public static List<string> haveCellPhone = new List<string>();


    [Header("Key Code Fields")]
    [SerializeField] private string phonePasscode;
    [SerializeField] private string wrongPasscodeMessage = "ERORR";
    

    [Header("Key Code Limits")]
    [SerializeField] private int characterLimit = 3;
    private int characterInputCount;

    [Header("UI Fields")]
    [SerializeField] TMP_InputField keyInputField;

    [Header("Event")]
    [SerializeField] private UnityEvent unlockEvent;
    [SerializeField] private UnityEvent mainScreenEvent;
    [SerializeField] private UnityEvent appEvent;

    [Header("Screens")]
    [SerializeField] private GameObject telephoneScreen;
    [SerializeField] private GameObject mainScreen;
    [SerializeField] private GameObject cellphone;

    private bool celularAtivo = false;
    [SerializeField] private Look look; 

    public static bool numCerto = false;

    void Start()
    {
        keyInputField.characterLimit = characterLimit;
    }


    public void KeyButton(string key)
    {
        if(characterInputCount < keyInputField.characterLimit)
        {
            keyInputField.text += key;
            characterInputCount++;
        }
    }

    public void EnterButton()
    {
        if(keyInputField.text == phonePasscode)
        {
            unlockEvent.Invoke();
            numCerto = true;
        }
        else
        {
            keyInputField.text = wrongPasscodeMessage;
        }
    }
    
    public void CancelButton()
    {
        ResetInputField();
    }

    public void CancelCall()
    {
        mainScreenEvent.Invoke();
    }

    void ResetInputField()
    {
        keyInputField.text = null;
        characterInputCount = 0;
    }

    public void TelephoneApp()
    {
        appEvent.Invoke();
    }

    
    public void OncCellphoneEvent(InputAction.CallbackContext context)
    {
        if(haveCellPhone.Contains("Celular") && context.performed)
        {
            celularAtivo = !celularAtivo;

            if (celularAtivo)
            {
                #if UNITY_STANDALONE || UNITY_EDITOR
                {
                    Look.UnLockCursor();
                }
                #endif
                cellphone.SetActive(true);
                look.enabled = false;
                
               
            }
            else
            {
                look.enabled = true;

                #if UNITY_STANDALONE || UNITY_EDITOR
                {
                    Cursor.lockState = CursorLockMode.Locked;
                }
                #endif
                cellphone.SetActive(false);
                
            }
        }
        
    }
}