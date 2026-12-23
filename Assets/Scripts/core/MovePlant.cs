using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/**
 * 移动的平台
 */
public class MovePlant : MoveObject
{



    private GameObject flowObj;




    protected override void Update()
    {
       base.Update();

        if (flowObj != null)
        {
            Vector3 newPosi = Vector3.MoveTowards(
                flowObj.transform.position,
                currentTarget,
                speed * Time.deltaTime
            );
            if (flowObj.TryGetComponent<BattleUnit>(out BattleUnit battleUnit)) {

                battleUnit.AddMoveOffset(newPosi - flowObj.transform.position);

            }
        }

     
    }


    void OnCollisionEnter(Collision collision)
    {
        // 当碰撞发生时，调用此方法
        if (collision.gameObject.GetComponent<Player>() != null) {
            Debug.Log("move plant collided with: " + collision.gameObject.name);

            flowObj = collision.gameObject;
        }
        
    }


    void OnCollisionExit(Collision collision)
    {
        //跟随结束
        if (collision.gameObject == flowObj) { 
            flowObj = null;
        }
    }



    void OnTriggerEnter(Collider other)
    {
        // 当碰撞发生时，调用此方法
        if (other.gameObject.GetComponent<Player>() != null)
        {
            Debug.Log("move plant collided with: " + other.gameObject.name);

            flowObj = other.gameObject;
        }

    }


    void OnTriggerExit(Collider other)
    {

        //跟随结束
        if (other.gameObject == flowObj)
        {
            flowObj = null;
        }

    }

}
