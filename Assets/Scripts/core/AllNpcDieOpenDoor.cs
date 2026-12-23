using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/**
 * 所有关联的npc死亡后打开的门
 * 
 */
public class AllNpcDieOpenDoor : MonoBehaviour
{
	public List<BattleUnit> battleUnits = new List<BattleUnit>(4);

    private bool isOpen = false;

    private Animator animator;


    private const float checkIntervalTime = 0.5f;


    private float checkTimer = 0.5f;

    void Start() { 
        
        animator = GetComponent<Animator>();
        
    }

    // Start is called before the first frame update
    void Update()
	{
        if (isOpen)
        {
            return;
        }

        if (checkTimer > 0) {
            checkTimer -= Time.deltaTime;
            return;
        }

        checkTimer = checkIntervalTime;

        bool hasAliveNpc = false;

        foreach (BattleUnit battleUnit in battleUnits) {
            
            if (battleUnit == null) {
                continue;
            }
            if (isOpen) {
                continue ;
            }

            if (!battleUnit.isActiveAndEnabled) {
                continue;
            }

            int hp = HpManager.Instance.GetHp(battleUnit.gameObject);
            if (hp <= 0) {
                continue;
            }
            hasAliveNpc = true;
            break;
        }

        if (!hasAliveNpc) {
            OpenDoor();
            battleUnits.Clear();
        }

    }

    private void OpenDoor() {
        if (isOpen)
        {
            return;
        }
        isOpen = true;
        animator.SetTrigger("open");
        GetComponent<BoxCollider>().enabled = false;
    }

}
