using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/**
 * 移动陷阱
 */
public class MoveTrap : MoveObject
{

    public bool canMove = true;


    public float hurtCdTime = 2f;

    private float hurtTimer = 0;


    //private LayerMask enemyLayer;

    // Start is called before the first frame update

    //void OnCollisionStay(Collision collision)
    //{
    //    // 当碰撞持续时，调用此方法
    //    Debug.Log("Cube still colliding with: " + collision.gameObject.name);
    //}


    protected override void Update()
    {

        if (hurtTimer > 0) {
            hurtTimer -= Time.deltaTime;
        }

        if (canMove) { 
            base.Update();
        }
    }


     void OnCollisionEnter(Collision collision)
    {

        TryHurtTarget(collision.gameObject);

    }


    void OnTriggerEnter(Collider other) {
        TryHurtTarget(other.gameObject);
    }


    private void TryHurtTarget(GameObject target) {

        if (hurtTimer > 0)
        {
            return;
        }

        Player battleUnit = target.GetComponent<Player>();
        if (battleUnit == null)
        {
            return;
        }

        //Rigidbody rg = battleUnit.GetComponent<Rigidbody>();
        //if (rg != null)
        //{
        //    rg.AddForce(new Vector3(-500, 0, 0));
        //}
        battleUnit.BeAttack(null, 0);

        hurtTimer = hurtCdTime;
    }
    
}
