using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class SimpleAttackNPC : AvatarBattleUnit
{
    public float moveSpeed = 10f;          // NPC移动速度
    //public float detectionRange = 10f;   // 检测玩家的范围
    
    private Transform player;             // 玩家Transform（需在Inspector中赋值）






    private float attackCdTime = 0f;


    public float Radius = 10;          //外半径  以及寻找半径
  


    private int comboCount = 0;



    private float comboDuration = 1.5f;
    private float comboTimer = 0f;       // 连击计时器


    protected override void Start()
    {

        base.Start();


        if (enemyLayer == 0)
        {
            enemyLayer = LayerMask.GetMask(new string[] { "Player" });
        }





        if (player == null) {
            GameObject findClosestEnemy = DetectRangeClosestEnemy(enemyLayer, 360,200);
            if (findClosestEnemy != null) { 
                player = findClosestEnemy.transform;
            }
        }
        


    }

    protected override void Update()
    {
        base.Update();

        int hp = HpManager.Instance.GetHp(gameObject);
        if (hp <= 0) { 
            return;
        }


        if(comboTimer > 0f)
        {
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0f)
            {
                // 超时，重置连击
                comboCount = 0;
                Debug.Log("连击中断");
            }
        }

        if (attackCdTime > 0) { 
            attackCdTime -= Time.deltaTime;
        }

       

        
        
        // 如果没有玩家，则按默认逻辑移动
        if (player == null)
        {
            GameObject findClosestEnemy = DetectRangeClosestEnemy(enemyLayer, 360, 200);
            if (findClosestEnemy != null)
            {
                player = findClosestEnemy.transform;
            }
            else 
            { 
                return; 
            }
            //MoveInZAxis();
        }
        BattleUnit battleUnit = player.GetComponent<BattleUnit>();
        if (battleUnit != null)
        {
            if (battleUnit.IsDie())
            {
                GameObject findClosestEnemy = DetectRangeClosestEnemy(enemyLayer, 360, 200);
                if (findClosestEnemy != null)
                {
                    player = findClosestEnemy.transform;
                }
                else {
                    return;
                }

            }
        }

        // 检测玩家是否在范围内
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        if (distanceToPlayer <= Radius)
        {
            // 玩家在范围内，移动到玩家位置并攻击
            MoveToPlayer(distanceToPlayer);
        }
        else
        {
            player = null;
            // 玩家不在范围内，按默认逻辑移动
            //MoveInZAxis();
        }



        animator.SetInteger("comboCount", comboCount);




    }



    // NPC移动到玩家位置
    void MoveToPlayer(float distanceToPlayer)
    {



        // 可选：在攻击范围内触发攻击逻辑
        if (distanceToPlayer <= attackRange && attackCdTime <= 0)
        {
             AttackPlayer();
                
        }
        else if (animator.GetCurrentAnimatorStateInfo(0).IsName("move"))
        {
           


            // 计算移动方向
            Vector3 direction = (player.position - transform.position).normalized;
            direction.y = 0f;
            // 移动NPC
            //Vector3 newPosi = rb.position  + direction * moveSpeed * Time.deltaTime;

            AddMoveOffset(direction * moveSpeed * Time.deltaTime);

            // 获取目标方向（忽略Y轴差异）
            Vector3 newDirection = new Vector3(player.position.x, 0, player.position.z) -
                               new Vector3(transform.position.x, 0, transform.position.z);

            // 计算旋转（仅水平方向）
            Quaternion targetRotation = Quaternion.LookRotation(newDirection);

            // 应用旋转（瞬时转向）
            transform.rotation = targetRotation;


            animator.SetFloat("InputV", direction.x);
            animator.SetFloat("InputH", direction.z);

        }
    }

    // 攻击玩家
    void AttackPlayer()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("damage"))
        {
            return;
        }

        if (animator.GetCurrentAnimatorStateInfo(0).IsName("simpleAttackDamage"))
        {
            return;
        }


        if (animator.GetCurrentAnimatorStateInfo(0).IsName("move"))
        {
            FaceToPlayer();
            comboCount = 1;
            comboTimer = comboDuration;



        }
        else if (comboCount == 1 && animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.5f && animator.GetCurrentAnimatorStateInfo(0).IsName("attack1"))
        {
            FaceToPlayer();

            comboCount = 2;
            comboTimer = comboDuration;


            
        }
        else if (comboCount == 2 && animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.5f && animator.GetCurrentAnimatorStateInfo(0).IsName("attack2"))
        {

            FaceToPlayer();

            comboCount = 3;
            comboTimer = comboDuration;
            ChangeAttackMaterial();
            DelayResetMatrail(1.0f);
            //StartCoroutine(ClearComboForFixedTime(0.5f));
        }
        else if (comboCount == 3 && animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.5f && animator.GetCurrentAnimatorStateInfo(0).IsName("attack3"))
        {

            attackCdTime = 1.0f;
        }

        

        

        Debug.Log("Attacking player! : " + comboCount);
      
    }



    public void FaceToPlayer()
    {

        if (player != null)
        {
            // 计算朝向目标的方向
            Vector3 direction = (player.position - transform.position).normalized;
            // 计算目标旋转
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            // 旋转对象
            transform.rotation = targetRotation;

        }
    }






}
