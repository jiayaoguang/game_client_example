using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/**
 * boss死亡后打开的门
 * 
 */
public class BossDieOpenDoor : MonoBehaviour
{
	public BattleUnit battleUnit;

    private bool isOpen = false;

    private Animator animator;

    void Start() { 
        
        animator = GetComponent<Animator>();
        
    }

    // Start is called before the first frame update
    void Update()
	{

        if (battleUnit == null) {
            return;
        }
        if (isOpen) {
            return ;
        }

        if (!battleUnit.isActiveAndEnabled) {
            OpenDoor();
            return ;
        }

        int hp = HpManager.Instance.GetHp(battleUnit.gameObject);
        if (hp <= 0) {
            OpenDoor();
            return ;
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
