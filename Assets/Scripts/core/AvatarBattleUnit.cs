using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/**
 * 人形战斗单位
 */
public abstract class AvatarBattleUnit : BattleUnit
{
    //public const float speed = 0.2f;




    private ParticleSystem attackParticleSystem;





    public float attackRange = 30f;    // 攻击距离
    public float attackAngle = 120f;   // 扇形角度（半角）
    public LayerMask enemyLayer;



    private Transform rightHandTransform;


    public Material heavyAttackMaterial;

    public Material defenseMaterial;


    public SkinnedMeshRenderer skinnedMeshRenderer;



    public int subMeshIndex = 2;

    private Material oldMat;



    public GameObject weaponPrefab;

    public Vector3 weaponOffset = Vector3.zero;

    //public float fallThreshold = -0.2f; // 速度阈值，小于此值视为下落
    //private bool isFalling;
    //protected bool isOnCollision = false;



    //private LayerMask envLayer;
    //public float groundCheckDistance = 1.1f; // 角色高度 + 缓冲

    //private CapsuleCollider capsuleCollider;

    private float dropStateCheckInterval = 0.2f;
    protected float dropStateDelayTimer = 0.2f;


    protected CharacterController characterController;
    public float jumpHeight = 4f;    // 跳跃高度
    private const float gravity = -9.81f;   // 重力加速度

    protected Vector3 velocity;

    private const float groundCheckDistance = 0.2f;

    protected bool isGround;

    public bool useGravity = true;


    public GameObject skill2Prefab;


    // Start is called before the first frame update
    protected override void Start()
    {
        //transform.position = new Vector3(transform.position.x , 5, transform.position.z);

        base.Start();

        characterController = GetComponent<CharacterController>();
        if (characterController == null)
        {
            characterController = gameObject.AddComponent<CharacterController>();
        }

        dropStateDelayTimer = dropStateCheckInterval;

        //envLayer = LayerMask.GetMask(new string[] { "Env" });
        //CheckInitIsCollisio();


        {

            GameObject explosion = PrefabManager.Instance.CreateExplosion();

            explosion.transform.parent = transform;

            explosion.transform.localPosition = new Vector3(0, 1, 2);
            explosion.transform.localScale = new Vector3(2, 2, 2);

            attackParticleSystem = explosion.GetComponent<ParticleSystem>();
        }


        //获取右手
        rightHandTransform = GetComponent<Animator>().GetBoneTransform(HumanBodyBones.RightHand);
        if (rightHandTransform != null)
        {
            Vector3 rightHandPosition = rightHandTransform.position;
            Quaternion rightHandRotation = rightHandTransform.rotation;


            GameObject weapon = null;
            if (weaponPrefab != null)
            {
                weapon = GameObject.Instantiate(weaponPrefab);
            }
            else
            {
                weapon = GameObject.Instantiate(GameObject.Find("SM_Katana01"));
            }
            if (weapon == null)
            {
                Debug.LogError("battleUnit " + gameObject.name + " weapon is null");
            }
            else
            {

                weapon.transform.parent = rightHandTransform;
                weapon.transform.localPosition = weaponOffset;
                
                //weapon.transform.localScale = new Vector3(1f, 1f, 1f);
            }


        }

        skinnedMeshRenderer = GetComponentInChildren<SkinnedMeshRenderer>();

        //Debug.Log("rightHandTransform ====== " + rightHandTransform);
        if (heavyAttackMaterial == null)
        {

            heavyAttackMaterial = GameObject.Instantiate(Resources.Load<Material>("Materials/borderLightMaterial"));
        }

        if (heavyAttackMaterial == null)
        {
            Debug.LogError("未找到材质！路径: Materials/borderLightMaterial");
        }

        //ridenDefenseMaterial
        if (defenseMaterial == null)
        {
            defenseMaterial = GameObject.Instantiate(Resources.Load<Material>("Materials/ridenDefenseMaterial"));
        }
        if (defenseMaterial == null)
        {
            Debug.LogError("未找到材质！路径: Materials/ridenDefenseMaterial");
        }

        if (skinnedMeshRenderer != null && skinnedMeshRenderer.materials != null && skinnedMeshRenderer.materials.Length > subMeshIndex)
        {
            oldMat = skinnedMeshRenderer.materials[subMeshIndex];

            if (oldMat != null)
            {

                Texture oldTexture = oldMat.GetTexture("_MainTex");
                if (oldTexture is Texture2D oldTexture2D)
                {
                    if (heavyAttackMaterial != null)
                    {
                        heavyAttackMaterial.SetTexture("_MainTex", oldTexture2D);
                    }

                    if (defenseMaterial != null)
                    {
                        defenseMaterial.SetTexture("_MainTex", oldTexture2D);
                    }
                }
                else
                {
                    Debug.LogWarning("贴图类型不兼容！");
                }


            }

        }


    }

    //private void CheckInitIsCollisio() {
    //    // 获取当前物体上的所有碰撞器
    //    Collider[] colliders = GetComponentsInChildren<Collider>();

    //    foreach (Collider myCollider in colliders)
    //    {
    //        // 使用Physics.OverlapSphere或其他方法检查周围是否有其他碰撞器
    //        Collider[] overlappingColliders = Physics.OverlapBox(myCollider.bounds.center, myCollider.bounds.extents);

    //        foreach (Collider otherCollider in overlappingColliders)
    //        {
    //            if (otherCollider.gameObject != gameObject) // 确保不是自身
    //            {
    //                Debug.Log("初始碰撞物体: " + otherCollider.gameObject.name);
    //                isOnCollision = true;
    //            }
    //        }
    //    }
    //}

    protected virtual void ChangeAttackMaterial()
    {
        ChangeMaterial(subMeshIndex, heavyAttackMaterial);
    }

    protected virtual void ResetMatrail()
    {
        ChangeMaterial(subMeshIndex, oldMat);
    }

    protected void Defense()
    {
        ChangeDefenseMaterial();
        DelayResetMatrail(1f);
    }

    protected virtual void ChangeDefenseMaterial()
    {
        ChangeMaterial(subMeshIndex, defenseMaterial);
    }



    protected void DelayResetMatrail(float delay)
    {
        StartCoroutine(DelayResetMatrailMethod(delay));
    }

    IEnumerator DelayResetMatrailMethod(float delay)
    {
        yield return new WaitForSeconds(delay); // 等待
        ResetMatrail();
    }


    public override void BeAttack(BattleUnit attackUnit, int attackType)
    {
        if (IsDie())
        {
            return;
        }
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("dodge"))
        {
            Debug.Log("攻击被闪避");
            return;
        }

        Debug.Log("BeAttack type : " + attackType);


        //蓄力攻击被防御
        if (attackType == ATTACK_TYPE_SIMPLE_STEP_3 || attackType == ATTACK_TYPE_HEAVY)
        { 
        
            if ( animator.GetCurrentAnimatorStateInfo(0).IsName("defense"))
            {

                attackUnit.BeAttack(this, ATTACK_TYPE_DEFENSE);
                Debug.Log("蓄力攻击被防御");
                return;
            }
        }


        int damage = 3;
        switch (attackType)
        {

            case ATTACK_TYPE_HEAVY:
            case ATTACK_TYPE_SIMPLE_STEP_3:
                damage = 10;
                break;
            case ATTACK_TYPE_SIMPLE_STEP_1:
            case ATTACK_TYPE_SIMPLE_STEP_2:
                damage = 3;
                break;
            case ATTACK_TYPE_DEFENSE:
                damage = 10;
                break;
            default:
                break;

        }


        BeAttackDamage(attackType, damage);


    }

    public void BeAttackDamage(int attackType) 
    {
        int damage = 3;
        switch (attackType)
        {

            case ATTACK_TYPE_HEAVY:
            case ATTACK_TYPE_SIMPLE_STEP_3:
                damage = 10;
                break;
            case ATTACK_TYPE_SIMPLE_STEP_1:
            case ATTACK_TYPE_SIMPLE_STEP_2:
                damage = 3;
                break;
            case ATTACK_TYPE_DEFENSE:
                damage = 10;
                break;
            default:
                break;

        }
        BeAttackDamage(attackType, damage);
    }

    public void BeAttackDamage(int attackType,int damage)
    {
        ResetMatrail();


        string damageStateName = AnimStateUtil.STATE_NAME_SIMPLE_ATTACK_DAMAGE;

        switch (attackType)
        {
            case ATTACK_TYPE_HEAVY:
            case ATTACK_TYPE_SIMPLE_STEP_3:
                damageStateName = AnimStateUtil.STATE_NAME_DAMAGE;
                break;
            case ATTACK_TYPE_SIMPLE_STEP_1:
            case ATTACK_TYPE_SIMPLE_STEP_2:
                damageStateName = AnimStateUtil.STATE_NAME_SIMPLE_ATTACK_DAMAGE;
                break;
            case ATTACK_TYPE_DEFENSE:
                damageStateName = AnimStateUtil.STATE_NAME_DAMAGE;
                break;
            default:
                break;

        }
        

        animator.ResetTrigger("skill1Attack");



        //Debug.Log("obj : " + gameObject.name + " BeAttack ");

        HpManager.Instance.SubHp(gameObject, damage);
        int hp = HpManager.Instance.GetHp(gameObject);
        healthBar.UpdateHealthBar(hp);
        if (hp <= 0)
        {
            animator.SetTrigger("die");
        }
        else
        {
            bool beAttackState = true;
            if (attackType == ATTACK_TYPE_SIMPLE_STEP_1 || attackType == ATTACK_TYPE_SIMPLE_STEP_2)
            {
                if (animator.GetCurrentAnimatorStateInfo(0).IsName("skill1"))
                {
                    beAttackState = false;
                }
            }
            if (beAttackState) 
            { 
                animator.SetTrigger(damageStateName);
            }
        }
    }



    protected virtual void ChangeMaterial(int index, Material newMaterial)
    {


        // 获取SkinnedMeshRenderer组件
        SkinnedMeshRenderer skinnedMeshRenderer = GetComponentInChildren<SkinnedMeshRenderer>();

        if (skinnedMeshRenderer != null && newMaterial != null)
        {
            // 假设需要修改第2个子网格（索引1）


            // 确保材质数组长度足够
            if (skinnedMeshRenderer.materials.Length > subMeshIndex)
            {
                //// 创建材质实例（避免影响其他对象）
                //Material newMaterialInstance = new Material(newMaterial);

                // 复制当前材质数组
                Material[] materials = new Material[skinnedMeshRenderer.materials.Length];
                for (int i = 0; i < skinnedMeshRenderer.materials.Length; i++)
                {
                    materials[i] = skinnedMeshRenderer.materials[i];
                }

                // 修改指定子网格的材质
                materials[subMeshIndex] = newMaterial;

                // 赋值回SkinnedMeshRenderer
                skinnedMeshRenderer.materials = materials;

                // 验证修改
                //Debug.Log($"第{subMeshIndex + 1}个子网格的材质名称: " + skinnedMeshRenderer.materials[subMeshIndex].name);
            }
            else
            {
                Debug.LogWarning("材质槽数量不足！");
            }
        }
        else
        {
            Debug.LogError("SkinnedMeshRenderer或材质未赋值！");
        }
    }



    /**
     * 普攻 
     */
    protected void SimpleAttack()
    {
        // 检测攻击范围内的所有敌人
        Collider[] hitEnemies = Physics.OverlapSphere(
            transform.position,
            attackRange,
            enemyLayer
        );


        // 计算半角
        float halfAngle = attackAngle * 0.5f;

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
                SimpleAttackTarget(hitCollider.gameObject);
            }


        }
    }





    /**
     * 重攻击和第三击
     */
    protected virtual void Attack()
    {
        
        //攻击特效
        attackParticleSystem.Play();
        // 检测攻击范围内的所有敌人
        Collider[] hitEnemies = Physics.OverlapSphere(
            transform.position,
            attackRange,
            enemyLayer
        );


        Debug.Log("attack enemy start find enemy num :  " + hitEnemies.Length);



        // 计算半角
        float halfAngle = attackAngle * 0.5f;

        // 获取自身朝向
        Vector3 forward = transform.forward;

        foreach (Collider hitCollider in hitEnemies)
        {
            // 排除自身
            if (hitCollider.gameObject == gameObject)
            {
                continue;
            }


            Debug.Log("find enemy : " + hitCollider.gameObject.name);

            Vector3 targetDirection = (hitCollider.transform.position - transform.position).normalized;

            // 计算目标方向与自身朝向的夹角
            float targetAngle = Vector3.Angle(forward, targetDirection);

            // 检查是否在扇形角度范围内
            if (targetAngle <= halfAngle)
            {
                AttackTarget(hitCollider.gameObject);
            }


        }

        ResetMatrail();
    }

    protected void AttackTarget(GameObject target)
    {
        //if (target.TryGetComponent<Animator>(out var targetAnimator))
        //{
        //    if (targetAnimator.GetCurrentAnimatorStateInfo(0).IsName("defense"))
        //    {

        //        HpManager.Instance.SubHp(gameObject, 15);
        //        int hp = HpManager.Instance.GetHp(gameObject);
        //        healthBar.UpdateHealthBar(hp);
        //        if (hp <= 0)
        //        {
        //            animator.SetTrigger("die");
        //        }
        //        else
        //        {
        //            animator.SetTrigger("damage");
        //        }
        //        Debug.Log("蓄力攻击被防御");
        //        return;
        //    }

        //}


        Debug.Log("蓄力攻击目标 ： " + target.name);

        //target.SendMessage("BeAttack");
        BattleUnit targetBattleUnit = target.GetComponent<BattleUnit>();
        Debug.Log("AttackTarget :" + gameObject.name);
        if (targetBattleUnit != null)
        {
            targetBattleUnit.BeAttack(this,0);
        }
    }







    /**
     * 普攻目标
     */
    protected void SimpleAttackTarget(GameObject target)
    {

        BattleUnit targetBattleUnit = target.GetComponent<BattleUnit>();
        if (targetBattleUnit == null)
        {
            Debug.Log("target GameObject not null ,but not have BattleUnit : " + target.name);
            return;
        }
        if (targetBattleUnit.IsDie())
        {
            return;
        }
        Animator targetAnimator = target.GetComponent<Animator>();
        if (targetAnimator.GetCurrentAnimatorStateInfo(0).IsName("dodge"))
        {
            Debug.Log("普通攻击被闪避");
            return;
        }
         

        int attackType = ATTACK_TYPE_SIMPLE_STEP_1;
        int damage = 3;
        if (targetAnimator.GetCurrentAnimatorStateInfo(0).IsName("attack2"))
        {
            attackType = ATTACK_TYPE_SIMPLE_STEP_2;

        }
        else if (targetAnimator.GetCurrentAnimatorStateInfo(0).IsName("attack3"))
        {
            attackType = ATTACK_TYPE_SIMPLE_STEP_3;
        }


        Debug.Log(" targetBattleUnit.BeAttack ............................." + targetBattleUnit.name);
        targetBattleUnit.BeAttack(this , attackType);
            

        //HpManager.Instance.SubHp(target, damage);
        //int hp = HpManager.Instance.GetHp(gameObject);
        //healthBar.UpdateHealthBar(hp);
        //if (hp <= 0)
        //{
        //    targetAnimator.SetTrigger("die");
        //}
        //else
        //{
        //    targetAnimator.SetTrigger("simpleAttackDamage");
        //}



    }


    protected GameObject DetectRangeClosestEnemy()
    {
        return DetectRangeClosestEnemy(enemyLayer, attackRange * 3, attackAngle);
    }




    protected override void Update()
    {
        base.Update();



        isGround = Physics.Raycast(
            transform.position,
            Vector3.down,
            groundCheckDistance
        );
        if (useGravity) { 
            UpdateGravity();
        }


    }


    //private bool IsGrounded()
    //{
    //    // 方案1：射线检测（推荐）
    //    //float rayLength = 0.2f + characterController.height*2;
    //    //Vector3 origin = transform.position + characterController.center;
    //    //origin.y -= characterController.height * 0.5f - characterController.radius;
    //    //return Physics.Raycast(transform.position, Vector3.down, rayLength);

    //    // 或方案2：球形检测（适应复杂地形）
    //    return Physics.CheckSphere(
    //        transform.position - Vector3.up * (characterController.height * 0.5f - characterController.radius),
    //        characterController.radius * 0.9f 
    //    );
    //}

    protected override void LateUpdate()
    {
        base.LateUpdate();
        if (useGravity)
        { 
            UpdateFallingState();
        }


    }


    public void UpdateGravity()
    {


        // 跳跃逻辑
        if (isGround && velocity.y < 0)
        {
            velocity.y = 0f; // 落地时重置垂直速度
        }
        else
        {
            velocity.y += gravity * Time.deltaTime; // 应用重力
            AddMoveOffset(velocity * Time.deltaTime); // 最终移动
        }
    }



    /**
     * 检测下落状态
     */
    protected void UpdateFallingState()
    {

        //float verticalVelocity = rb.velocity.y;
        //isFalling = false;

        //if (verticalVelocity < fallThreshold)
        //{

        //    isFalling = true;

        //}
        ////animator.applyRootMotion = !isFalling;

        //animator.SetBool("drop", isFalling);





        if (!isGround)
        {

            if (dropStateDelayTimer > 0)
            {
                dropStateDelayTimer -= Time.deltaTime;
            }
            else
            {
                dropStateDelayTimer = dropStateCheckInterval;
                animator.SetBool("drop", true);
            }

        }
        else
        {
            dropStateDelayTimer = dropStateCheckInterval;
            animator.SetBool("drop", false);
        }

    }


    protected void Jump()
    {
        animator.SetTrigger("jump");
        velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity); // 计算跳跃初速度

    }

    /**
     * 二段跳
     */
    protected void DoubleJump()
    {
        animator.SetTrigger("doubleJump");
        velocity.y = Mathf.Sqrt(jumpHeight * 2f * -2f * gravity); // 计算跳跃初速度

    }


    public void HighJump()
    {
        animator.SetTrigger("jump");
        velocity.y = Mathf.Sqrt(jumpHeight * 2f * -2f * gravity); // 计算跳跃初速度

    }


    //public void AddGravity(int gravity)
    //{

    //    velocity.y -= gravity;
    //}

    protected override void MoveOffset(Vector3 moveOffset)
    {
        characterController.Move(moveOffset);
    }


    //OnCollisionExit OnCollisionStay
    //protected virtual void OnCollisionEnter(Collision collision)
    //{
    //    isOnCollision = true;
    //}

    //protected virtual void OnCollisionExit(Collision collision) {
    //    isOnCollision = false;
    //}

    //protected virtual void OnDestroy‌()
    //{
    //    HealthBarManager.Instance.RemoveHealthBar(gameObject);
    //}

    //// 可选：在场景中显示扇形区域
    //void OnDrawGizmosSelected()
    //{
    //    Gizmos.color = Color.red;
    //    Vector3 forward = transform.forward * attackRange;
    //    Vector3 right = Quaternion.Euler(0f, attackAngle, 0f) * forward;
    //    Vector3 left = Quaternion.Euler(0f, -attackAngle, 0f) * forward;

    //    Gizmos.DrawLine(transform.position, transform.position + forward);
    //    Gizmos.DrawLine(transform.position, transform.position + right);
    //    Gizmos.DrawLine(transform.position, transform.position + left);
    //}


    protected virtual void Skill2()
    {
        if (skill2Prefab == null)
        {
            return;
        }




        GameObject skillObj = GameObject.Instantiate(skill2Prefab);


        DirectionBullet directionBullet = skillObj.GetComponent<DirectionBullet>();
        if (directionBullet == null)
        {
            directionBullet = skillObj.AddComponent<DirectionBullet>();
        }


        //RotateObject rotateObject = skillObj.AddComponent<RotateObject>();
        //rotateObject.rotationSpeed = 500f;
        //rotateObject.rotateDir = Vector3.back;

        if (directionBullet != null)
        {

            directionBullet.direction = this.transform.forward;
            directionBullet.speed = 20f;
            directionBullet.owner = gameObject;
            directionBullet.damge = 10;


            float x = this.transform.position.x;
            float y = this.transform.position.y + 2;
            float z = this.transform.position.z;

            directionBullet.transform.position = new Vector3(x, y, z);
        }



    }


    protected void TriggerSkill2() {

        animator.SetTrigger("skill2");
    }


    protected virtual void Skill3()
    {

    }



    //protected virtual void OnControllerColliderHit(ControllerColliderHit hit)
    //{
    //    IPlayerCollisionAble playerCollisionAble = hit.gameObject.GetComponent<IPlayerCollisionAble>();
    //    if (playerCollisionAble != null) {
    //        playerCollisionAble.OnPlayerCollisionHit(gameObject , hit.normal);
    //    }
    //}
}
