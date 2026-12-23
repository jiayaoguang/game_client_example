using System.Collections;
using UnityEngine;

/**
 * 服务器推送
 * 可以进入房间
 */
public class BattleAttackReplyProcessor : JsonProcessor<SCBattleAttackMsg>
{
    public override void Process(SCBattleAttackMsg msgObj)
    {

        if (RoomPlayerManager.instance == null)
        {
            Debug.LogError("RoomPlayerManager.instance is null");
            return;
        }

        if (msgObj == null) {
            Debug.LogError("SCBattleAttackMsg is null");
            return;
        }



        GameObject targetObj = RoomPlayerManager.instance.GetPlayer(msgObj.beAttackPlayerId);

        if (targetObj == null) { 
            return;
        }
        GameObject attackObj = RoomPlayerManager.instance.GetPlayer(msgObj.attackPlayerId);
        if (attackObj == null)
        {
            return;
        }


        AvatarBattleUnit targetPlayer = targetObj.GetComponentInParent<AvatarBattleUnit>();
        if (targetPlayer == null) {
            Debug.Log("targetPlayer == null");
            return;
        }

        targetPlayer.BeAttackDamage(msgObj.attackType , msgObj.damage);



    }



}

