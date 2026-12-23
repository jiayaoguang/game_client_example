using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/**
 * ¥•∑¢Ã· æ
 */
public class TriggerTips : MonoBehaviour
{



    public string message;






    void OnCollisionEnter(Collision collision)
    {
        TipManager.instance.AddTips(message);
        
    }





    void OnTriggerEnter(Collider other)
    {

        TipManager.instance.AddTips(message);
    }

}
