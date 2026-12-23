using System.Collections;
using UnityEngine;


public class MatchRoomReplyProcessor : JsonProcessor<SCMatchRoomMsg>
{
    public override void Process(SCMatchRoomMsg msgObj)
    {


        MatchButton.Instance.StateChangeToMatching();

        Debug.Log(" match reply success");


    }





}

