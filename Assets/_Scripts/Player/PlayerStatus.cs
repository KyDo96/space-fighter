using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    public string status;

    public void Dead()
    {
        status = "dead";
        PlayerCtrl.instance.uiManager.btnRestart.SetActive(true);
    }
}
