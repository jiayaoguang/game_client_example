using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/**
 * 陷阱
 */
public class Trap : MonoBehaviour
{

    //private LayerMask enemyLayer;

    // Start is called before the first frame update
    void Start()
    {
        //enemyLayer = LayerMask.GetMask(new string[] { "Player" });
    }

    // Update is called once per frame
    void Update()
    {

    }

    //void OnCollisionStay(Collision collision)
    //{
    //    // 当碰撞持续时，调用此方法
    //    Debug.Log("Cube still colliding with: " + collision.gameObject.name);
    //}

    void OnCollisionEnter(Collision collision)
    {

        //Debug.Log("OnCollisionEnter : " + collision.gameObject.name + " : " + collision.gameObject.layer + " enemyLayer : " + enemyLayer.value);
        //if (collision.gameObject != enemyLayer.value)
        //{
        //    return;
        //}

        Player battleUnit = collision.gameObject.GetComponent<Player>();
        if (battleUnit == null) { 
            return;
        }

        battleUnit.BeAttack(null, 0);

    }
}
