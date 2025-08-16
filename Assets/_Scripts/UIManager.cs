using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] public GameObject btnRestart;
    public static UIManager instance;

    void Awake ()
    {
        instance = this;
        HideRestartBtn();
    }

    void HideRestartBtn()
    {
        btnRestart.SetActive(false);
    }

    void Update()
    {
        
    }
}
