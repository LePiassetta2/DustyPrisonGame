using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DentedPixel;

public class Bar : MonoBehaviour
{
    public GameObject bar;
    public GameObject dryIcon;
    public GameObject progressBar;
    public int time;
    int counterForRun = 1;
    int limit = 1;
    public static bool seco = false;
    void Start()
    {
      

    }

    // Update is called once per frame
    void Update()
    { 
        if(ColliderCheckForIcons.canProgress && counterForRun <= limit)
        {
            AnimateBar();
            counterForRun++;
        }
    }

    void AnimateBar()
    {
        LeanTween.scaleX(bar, 1, time).setOnComplete(() =>
        {
            ColliderCheckForIcons.canProgress = false;
            ColliderCheckForIcons.isWet = !ColliderCheckForIcons.isWet;
            progressBar.SetActive(false);
            dryIcon.SetActive(true);
            seco = true;
        });
    }


}
