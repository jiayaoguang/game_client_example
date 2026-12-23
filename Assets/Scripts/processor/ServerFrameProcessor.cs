using System.Collections;
using UnityEngine;

/**
 * 服务器推送
 * 可以进入房间
 */
public class ServerFrameProcessor : JsonProcessor<SCServerFrameMsg>
{
    public override void Process(SCServerFrameMsg msgObj)
    {

        if (RoomPlayerManager.instance == null)
        {
            Debug.LogError("RoomPlayerManager.instance is null");
            return;
        }

        if (msgObj == null) {
            Debug.LogError("SCServerFrameMsg is null");
            return;
        }

        if (msgObj.frameMsgs == null)
        {
            Debug.LogWarning("收到无效的服务器帧消息");
            return;
        }


        foreach (RoomPlayerFrameMsg playerFrameMsg in msgObj.frameMsgs ) {


            if (playerFrameMsg == null)
            {
                Debug.LogError("playerFrameMsg is null");
                return;
            }


            if (playerFrameMsg.playerId == DataManager.instance.GetPlayerData().id) {
                
                continue;
            }


            Vector3 vector3 = new Vector3(playerFrameMsg.posi.x, playerFrameMsg.posi.y, playerFrameMsg.posi.z);

            RoomPlayerManager.instance.UpdateNetPlayerPosi(playerFrameMsg.playerId, vector3);


            Quaternion rotation = new Quaternion(playerFrameMsg.rotation.x, playerFrameMsg.rotation.y, playerFrameMsg.rotation.z,playerFrameMsg.rotation.w);

            RoomPlayerManager.instance.UpdateNetPlayerRotation(playerFrameMsg.playerId, rotation);

            RoomPlayerManager.instance.UpdatePlayerAnimState(playerFrameMsg.playerId, playerFrameMsg.stateNum , playerFrameMsg);
            
        }




    }



}

