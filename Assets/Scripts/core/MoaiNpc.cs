using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/**
 * 复活节石人
 * 
 */
public class MoaiNpc : BattleUnit
{
    public LayerMask enemyLayer;


    public int attackRange = 20;

    private GameObject enemy;


    public float moveSpeed = 10;


    public float attackCDTime = 2;


    private float attackTimer = 2;

    public override void BeAttack(BattleUnit attackUnit, int attackType)
    {
        //base.animator.SetTrigger("damage");
    }

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        
        enemyLayer = LayerMask.GetMask(new string[] { "Player" });


        base.healthBar.gameObject.SetActive(false);


    }

    // Update is called once per frame
     protected override void Update()
    {

        if (attackTimer > 0) { 
            attackTimer -= Time.deltaTime;
        }

        base.Update();

        if (enemy == null) {
            DetectNearEnemy();
        }


        if (enemy == null) { 
            return;
        }

        MoveToPlayer();

    }


    void MoveToPlayer()
    {

        // 检测玩家是否在范围内
        float distanceToPlayer = Vector3.Distance(transform.position, enemy.transform.position);

        // 可选：在攻击范围内触发攻击逻辑
        if (distanceToPlayer <= 50)
        {

            if (attackTimer <= 0) {
                attackTimer = attackCDTime;

                animator.SetTrigger("attack");
            }


        }
        else
        {


            //// 计算移动方向
            //Vector3 direction = (enemy.transform.position - transform.position).normalized;

            //// 移动NPC
            //transform.position += direction * moveSpeed * Time.deltaTime;

            //transform.LookAt(enemy.transform);


        }
    }

    private void DetectNearEnemy() {
        GameObject findClosestEnemy = DetectRangeClosestEnemy(enemyLayer, 50, 180);


        if (findClosestEnemy != null)
        {
            enemy = findClosestEnemy;
        }
    }



    protected virtual void Attack()
    {
        //攻击特效
        //attackParticleSystem.Play();

        // 检测攻击范围内的所有敌人
        Collider[] hitEnemies = Physics.OverlapSphere(
            transform.position,
            attackRange,
            enemyLayer
        );


        // 计算半角
        float halfAngle = 45;

        // 获取自身朝向
        Vector3 forward = transform.forward;

        foreach (Collider hitCollider in hitEnemies)
        {
            // 排除自身
            if (hitCollider.gameObject == gameObject)
            {
                continue;
            }

            Vector3 targetDirection = (hitCollider.transform.position - transform.position).normalized;

            // 计算目标方向与自身朝向的夹角
            float targetAngle = Vector3.Angle(forward, targetDirection);

            // 检查是否在扇形角度范围内
            if (targetAngle <= halfAngle)
            {
                AttackTarget(hitCollider.gameObject);
            }


        }

    }


    protected void AttackTarget(GameObject target)
    {
        if (target.TryGetComponent<Animator>(out var targetAnimator))
        {
            if (targetAnimator.GetCurrentAnimatorStateInfo(0).IsName("defense"))
            {

                HpManager.Instance.SubHp(gameObject, 15);
                int hp = HpManager.Instance.GetHp(gameObject);
                healthBar.UpdateHealthBar(hp);
                if (hp <= 0)
                {
                    animator.SetTrigger("die");
                }
                else
                {
                    animator.SetTrigger("damage");
                }
                Debug.Log("moai攻击被防御");
                return;
            }
            if (targetAnimator.GetCurrentAnimatorStateInfo(0).IsName("dodge"))
            {
                Debug.Log("moai攻击被闪避");
                return;
            }
        }



        BattleUnit targetBattleUnit = target.GetComponent<BattleUnit>();

        if (targetBattleUnit != null)
        {
            targetBattleUnit.BeAttack(this,0);
        }
    }




}
