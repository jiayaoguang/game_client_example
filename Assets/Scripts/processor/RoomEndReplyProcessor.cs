using System.Collections;
using UnityEngine;
using yg;

/**
 * 服务器推送
 * 房间结束
 */
public class RoomEndReplyProcessor : JsonProcessor<SCRoomEndMsg>
{
    public override void Process(SCRoomEndMsg msgObj)
    {



        //PVPCardUIManager.Instance.RoomEnd(msgObj.winPlayerId);
        if (GameManager.instance != null)
        {
            GameManager.instance.SwitchSceneAsync("LobbyScene");
        }
        else 
        {
            Debug.Log(" GameManager.instance == null ");
        }

        Debug.Log(" room end ");


    }




}

