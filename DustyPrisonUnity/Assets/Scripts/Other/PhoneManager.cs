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
    [SerializeField] private UnityEvent disconnectEvent;

    [Header("Screens")]
    [SerializeField] private GameObject telephoneScreen;
    [SerializeField] private GameObject mainScreen;
    [SerializeField] private GameObject cellphone;

    private bool celularAtivo = false;
    [SerializeField] private Look look; 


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
        disconnectEvent.Invoke();
    }

    void ResetInputField()
    {
        keyInputField.text = null;
        characterInputCount = 0;
    }

    public void TelephoneApp()
    {
        telephoneScreen.SetActive(true);
        mainScreen.SetActive(false);
    }

    
    public void OncCellphoneEvent(InputAction.CallbackContext context)
    {
        if(haveCellPhone.Contains("Celular") && context.performed)
        {
            celularAtivo = !celularAtivo;

            if (celularAtivo)
            {
                Cursor.lockState = CursorLockMode.None;
                cellphone.SetActive(true);
                look.enabled = false;
                
               
            }
            else
            {
                look.enabled = true;
                Cursor.lockState = CursorLockMode.Locked;
                cellphone.SetActive(false);
                
            }
        }
        
    }
}