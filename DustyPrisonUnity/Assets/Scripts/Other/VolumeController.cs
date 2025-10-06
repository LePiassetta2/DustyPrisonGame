using UnityEngine;
using UnityEngine.UI;
using FMODUnity;
using FMOD.Studio;

public class VolumeController : MonoBehaviour
{
    public Slider volumeSlider; // Arraste o slider do UI aqui
    private VCA masterVCA;

    void Start()
    {
        // Pega o VCA Master (caminho do FMOD)
        masterVCA = RuntimeManager.GetVCA("vca:/Master");

        // Carrega o valor salvo (ou 1 se não tiver)
        float volume = PlayerPrefs.GetFloat("VolumeFMOD", 1f);
        volumeSlider.value = volume;
        masterVCA.setVolume(volume);
    }

    // Chame este método no OnValueChanged do Slider
    public void MudarVolume()
    {
        float volume = volumeSlider.value;
        masterVCA.setVolume(volume);
        PlayerPrefs.SetFloat("VolumeFMOD", volume);
    }
    
}
    