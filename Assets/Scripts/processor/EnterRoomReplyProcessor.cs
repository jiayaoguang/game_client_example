using System.Collections;
using UnityEngine;

/**
 * 服务器推送
 * 可以进入房间
 */
public class EnterRoomReplyProcessor : JsonProcessor<SCEnterRoomMsg>
{
    public override void Process(SCEnterRoomMsg msgObj)
    {



        DataManager.instance.roomMsg = msgObj;

        string sceneName = msgObj.sceneName;
        if (sceneName == null || sceneName.Length == 0) {
            sceneName = "Stage1";
        }

        JumpToRoomScene(sceneName);


        Debug.Log(" will junp to battle room");


    }


    /// <summary>
    /// 跳转到游戏主场景
    /// </summary>
    private void JumpToRoomScene(string sceneName)
    {
        UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);
        // 大场景推荐异步加载：SceneManager.LoadSceneAsync("GameScene");
    }


}

