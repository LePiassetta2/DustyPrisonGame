using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlataformVerify : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject mobileBinds;
    void Start()
    {
    #if UNITY_STANDALONE || UNITY_EDITOR
            if (mobileBinds != null)
            mobileBinds.SetActive(false);
            Look.LockCursor();

            Debug.Log("PC detectado → Objeto desativado");
    #elif UNITY_ANDROID || UNITY_IOS
                mobileBinds.SetActive(true);
                Look.UnLockCursor();
            Debug.Log("Celular detectado");
    #endif
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
