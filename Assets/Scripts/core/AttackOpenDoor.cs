using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/**
 * 攻击打开的门
 * 
 */
public class AttackOpenDoor : BattleUnit
{


	public override void BeAttack(BattleUnit battleUnit, int attackType)
	{
		Debug.Log("door beAttack");
		base.animator.SetTrigger("open");
		GetComponent<BoxCollider>().enabled = false;
	}

	// Start is called before the first frame update
	protected override void Start()
	{
		base.Start();

        base.healthBar.gameObject.SetActive(false);


    }

	





}
