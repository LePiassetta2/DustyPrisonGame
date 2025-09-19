using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PhoneManager : MonoBehaviour
{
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

    [Header("Screens")]
    [SerializeField] private GameObject telephoneScreen;
    [SerializeField] private GameObject mainScreen;
    [SerializeField] private GameObject cellphone;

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
        Debug.Log("cellphone action performed");
        cellphone.SetActive(!cellphone.activeSelf); // alterna entre ligado/desligado
    }
}
