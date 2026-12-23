using System.Collections;
using UnityEngine;


public class TipProcessor : JsonProcessor<SCTipMsg>
{
    public override void Process(SCTipMsg msgObj)
    {


        TipManager.instance.AddTips(msgObj.content);



    }




}

