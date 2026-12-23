using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class LoginReplyProcessor : JsonProcessor<SCLoginMsg>
{
    public override void Process(SCLoginMsg msgObj)
    {

        if (msgObj.errorCode == 0)
        {
            //登陆成功
            DataManager.instance.SetPlayerId(msgObj.id);
            DataManager.instance.SetPlayerName(msgObj.name);
            JumpToGameScene();
        }
        else {

            TipManager.instance.AddTips("登录失败 errorcode : " + msgObj.errorCode);
            LoginUIManager.instance.OnLoginFail();
        }


        Debug.Log("user : " + msgObj.name + "login success");


        //SCServerFrameMsg msg = new SCServerFrameMsg();
        //msg.frameMsgs = new List<RoomPlayerFrameMsg>();

        //RoomPlayerFrameMsg playerFrameMsg = new RoomPlayerFrameMsg();

        //playerFrameMsg.rotation = new QuaternionMsg();
        //playerFrameMsg.posi = new Vector3Msg();

        //msg.frameMsgs.Add(playerFrameMsg);

        string text = "{\"frameMsgs\":[{\"playerId\":1726477546553376,\"posi\":{\"x\":289.97037,\"y\":0.079999804,\"z\":9.144781},\"rotation\":{\"w\":1.0,\"x\":0.0,\"y\":0.0,\"z\":0.0}},{\"playerId\":1726512432676896,\"posi\":{\"x\":290.0228,\"y\":4.2784104,\"z\":9.978879},\"rotation\":{\"w\":1.0,\"x\":0.0,\"y\":0.0,\"z\":0.0}}]}";


        SCServerFrameMsg obj =  JsonManager.Instance.Deserialize<SCServerFrameMsg>(text);
        Debug.Log("Deserialize success :: =====" + obj);
    }



    /// <summary>
    /// 跳转到游戏主场景
    /// </summary>
    private void JumpToGameScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("LobbyScene");
        // 大场景推荐异步加载：SceneManager.LoadSceneAsync("GameScene");
    }

}

