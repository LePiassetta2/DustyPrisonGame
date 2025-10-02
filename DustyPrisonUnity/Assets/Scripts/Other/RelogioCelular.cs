using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RelogioCelular : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI relogioTexto;

    void Update()
    {
        System.DateTime agora = System.DateTime.Now;
        relogioTexto.text = agora.ToString("HH:mm"); // só hora e minuto
    }
}
