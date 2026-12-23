using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
/**
 * LobbyScene 场景 ,初始化玩家信息
 */
public class InitPlayerInfo : MonoBehaviour
{

    public TMP_Text nameText;

    // Start is called before the first frame update
    void Start()
    {
        nameText.text = DataManager.instance.GetPlayerData().username;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
