using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


/**
 * 匹配按钮
 */
public class MatchButton : MonoBehaviour
{


    public static MatchButton Instance;


    public TMP_Dropdown modeSelectDropDown;


    private bool IsMatching = false;

    // Start is called before the first frame update
    void Start()
    {
        GetComponent<Button>().onClick.AddListener(OnClick);
        Instance = this;
    }


    private void OnClick() {
        if (IsMatching)
        {

            //取消匹配
            return;
        }


        CSMatchRoomMsg requestMsg = new CSMatchRoomMsg();


        Debug.Log(" modeSelectDropDown.value :  " + modeSelectDropDown.value);

        requestMsg.gameModeType = modeSelectDropDown.value + 1;

        NetManager.Instance.netClient.Send(requestMsg);


    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void StateChangeToMatching() 
    {

        // TextMeshPro：获取按钮的TextMeshProUGUI子对象
        TextMeshProUGUI tmpText = GetComponent<Button>().GetComponentInChildren<TextMeshProUGUI>();
        if (tmpText != null)
        {
            tmpText.text = "取消匹配";
        }
        IsMatching = true;
    }


    public void StateChangeToNotMatch()
    {

        // TextMeshPro：获取按钮的TextMeshProUGUI子对象
        TextMeshProUGUI tmpText = GetComponent<Button>().GetComponentInChildren<TextMeshProUGUI>();
        if (tmpText != null)
        {
            tmpText.text = "开始匹配";
        }
        IsMatching = false;
    }


}
