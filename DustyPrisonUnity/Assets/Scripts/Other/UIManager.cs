using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static List<string> haveCellPhone = new List<string>();
    public static UIManager instance;
    public GameObject greenDot;
    [SerializeField] private GameObject pickButton;
    [SerializeField] private GameObject dropButton;
    [SerializeField] private GameObject equipButton;
    [SerializeField] private GameObject cellButton;
 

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
    
    public void ShowPickButton()
    {
        if (pickButton != null) pickButton.SetActive(true);
        if (dropButton != null) dropButton.SetActive(false);
    }

    public void ShowDropButton()
    {
        if (pickButton != null) pickButton.SetActive(false);
        if (dropButton != null) dropButton.SetActive(true);
    }
    public void ShowEquipButton(bool state)
    {
        if (equipButton != null) equipButton.SetActive(state);
    }

    public void ShowCellButton()
    {
        if (cellButton != null) cellButton.SetActive(true);
    }//NAO SEI AONDE CARALHOES JOGAR ESSA FUNÇÃO
    

}
