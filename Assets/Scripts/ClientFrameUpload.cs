using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

/**
 * 定时上传角色信息
 */
public class ClientFrameUpload : MonoBehaviour
{


    private Animator anim;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();

        if (anim == null)
        {
            Debug.Log("animation == null");
        }


        StartCoroutine(ExecuteEvery20ms());

        

    }

    IEnumerator ExecuteEvery20ms()
    {
        while (true)
        {
            UploadFrameMsg(); // 执行指定方法
            yield return new WaitForSecondsRealtime(0.02f); // 等待20毫秒（不受Time.timeScale影响）
        }
    }

    void UploadFrameMsg()
    {

        

        CSClientFrameMsg clientFrameMsg = new CSClientFrameMsg();
        clientFrameMsg.frameMsg = new RoomPlayerFrameMsg();

        Vector3Msg posiMsg = new Vector3Msg();
        posiMsg.x = this.transform.position.x;
        posiMsg.y = this.transform.position.y;
        posiMsg.z = this.transform.position.z;

        clientFrameMsg.frameMsg.posi = posiMsg;

        QuaternionMsg rotationMsg = new QuaternionMsg();
        rotationMsg.x = this.transform.rotation.x;
        rotationMsg.y = this.transform.rotation.y;
        rotationMsg.z = this.transform.rotation.z;
        rotationMsg.w = this.transform.rotation.w;

        clientFrameMsg.frameMsg.rotation = rotationMsg;

        clientFrameMsg.frameMsg.playerId = DataManager.instance.GetPlayerData().id;

        int layerIndex = 0; // 通常使用0，除非你有多个动画层
        //string currentAnimationName = anim.GetCurrentAnimatorStateInfo(layerIndex).IsName("");

        AnimatorStateInfo animatorStateInfo = anim.GetCurrentAnimatorStateInfo(layerIndex);

        int stateNum = AnimStateUtil.GetStateNum(anim);


        if (stateNum == AnimStateUtil.STATE_NUM_DODGE) {
           
            float dodgeDir = anim.GetFloat("dodgeDir");
            if (dodgeDir > 0.1f) {
                stateNum = AnimStateUtil.STATE_NUM_DODGE_SHIFT;
            }
        }

        clientFrameMsg.frameMsg.stateNum = stateNum;
        clientFrameMsg.frameMsg.inputH = anim.GetFloat("InputH");
        clientFrameMsg.frameMsg.inputV = anim.GetFloat("InputV");

        NetManager.Instance.netClient.Send(clientFrameMsg);

        //Debug.Log("执行时间：" + Time.realtimeSinceStartup);
    }

    // Update is called once per frame
    void Update()
    {


        
    }





    /// <summary>
    /// 直接切换到指定动画状态（强制切换）
    /// </summary>
    /// <param name="stateName">状态名（Animator控制器中设置的状态名）</param>
    public void SwitchToSpecifiedState(string stateName)
    {
        if (anim == null) return;

        // 参数1：状态名；参数2：层索引（默认0）；参数3：归一化时间（0=从头播放）
        anim.Play(stateName, 0, 0f);
        Debug.Log("已切换到动画状态：" + stateName);
    }

    /// <summary>
    /// 通过Trigger参数切换状态（符合Animator逻辑，推荐）
    /// </summary>
    /// <param name="triggerName">Trigger参数名</param>
    public void SwitchStateByTrigger(string triggerName)
    {
        if (anim == null) return;

        // 先重置所有Trigger（避免重复触发）
        anim.ResetTrigger("Idle");
        anim.ResetTrigger("Run");
        anim.ResetTrigger("Jump");

        // 触发指定Trigger
        anim.SetTrigger(triggerName);
        Debug.Log("已触发Trigger：" + triggerName);
    }

}
