//using System.Collections;
//using System.Collections.Generic;
//using TMPro;
//using UnityEngine;
//using UnityEngine.UI;

///**
// * 
// */
//public class EndRoundButton : MonoBehaviour
//{


//    public static EndRoundButton Instance;

//    private bool IsMatching = false;

//    // Start is called before the first frame update
//    void Start()
//    {
//        GetComponent<Button>().onClick.AddListener(OnClick);
//        Instance = this;
//    }


//    private void OnClick() {
//        if (PVPCardUIManager.Instance.IsSelfRound())
//        {

//            NetManager.Instance.netClient.Send(new CSBattleEndRoundMsg());
            
//        }
//        else {
//            TipManager.instance.AddTips("not my round");
//        }

//    }

//    // Update is called once per frame
//    void Update()
//    {
        
//    }


//    public void StateChangeToMatching() 
//    {

//        // TextMeshPro：获取按钮的TextMeshProUGUI子对象
//        TextMeshProUGUI tmpText = GetComponent<Button>().GetComponentInChildren<TextMeshProUGUI>();
//        if (tmpText != null)
//        {
//            tmpText.text = "取消匹配";
//        }
//        IsMatching = true;
//    }


//    public void StateChangeToNotMatch()
//    {

//        // TextMeshPro：获取按钮的TextMeshProUGUI子对象
//        TextMeshProUGUI tmpText = GetComponent<Button>().GetComponentInChildren<TextMeshProUGUI>();
//        if (tmpText != null)
//        {
//            tmpText.text = "开始匹配";
//        }
//        IsMatching = false;
//    }


//}
