using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class Player : AvatarBattleUnit
{
    public float moveSpeed = 5f;
    public GameObject skill3Prefab;

    private int comboCount = 0;          // 当前连击数
    private float comboTimer = 0f;       // 连击计时器
    private float comboDuration = 1.5f;
    private const float rotationSpeed = 50f;
    private ParticleSystem bigFireParticleSystem;
    private float defenseCdTime = 1.5f;
    private float defenseTimer = 0f;

    private float heavyAttackCdTime = 1.5f;   //蓄力最大时间
    private float heavyAttackTimer = 0f;
    private bool canDoubleJump = false;


    public const float ATTACK_CHARGE_NEED_TIME = 0.3f;

    private float attackChargeTime = 0f;

    protected override void Start()
    {
        base.Start();
        base.enemyLayer = LayerMask.GetMask(new string[] { "Enemy" });

        GameObject bigFire = PrefabManager.Instance.CreateBigFire();
        bigFire.transform.parent = transform;
        bigFire.transform.localPosition = new Vector3(0, 0, 0);
        bigFire.transform.localScale = new Vector3(1, 1, 1);

        bigFireParticleSystem = bigFire.GetComponent<ParticleSystem>();
        bigFireParticleSystem.Stop();
        bigFireParticleSystem.gameObject.SetActive(false);


        // 在控制台执行
        Debug.Log("Shadow Distance: " + QualitySettings.shadowDistance);
        Debug.Log("Shadows Enabled: " + (QualitySettings.shadows != ShadowQuality.Disable));
        Debug.Log("URP Asset: " + GraphicsSettings.renderPipelineAsset.name);

    }

    protected override void Update()
    {
        base.Update();
        UpdateAttack();
        UpdateMove();
        UpdateDodge();
        UpdateGm();
    }

    private void UpdateGm()
    {
        // 替换为InputManager调用
        if (InputManager.IsF1Down())
        {
            SceneManager.LoadScene("Stage2");
        }
        else if (InputManager.IsF2Down())
        {
            SceneManager.LoadScene("Stage3");
        }
        else if (Input.GetKeyDown(KeyCode.F3))
        {
            SceneManager.LoadScene("LoginScene");
        }
        if (InputManager.IsPDown())
        {
            TipManager.instance.AddTips("长老:宗门有难速归");
        }
    }

    protected void UpdateDodge()
    {
        // 替换为InputManager调用
        if (InputManager.IsLeftShiftDown())
        {
            UseDodge();
        }
    }


    public void UseDodge() 
    {
        if (animator.GetCurrentAnimatorStateInfo(0).IsName(AnimStateUtil.STATE_NAME_JUMP))
        {
            return;
        }
        if (animator.GetCurrentAnimatorStateInfo(0).IsName(AnimStateUtil.STATE_NAME_DOUBLEJUMP))
        {
            return;
        }
        if (animator.GetCurrentAnimatorStateInfo(0).IsName(AnimStateUtil.STATE_NAME_DROP))
        {
            return;
        }


        ResetMatrail();
        animator.SetTrigger("dodge");

        float dodgeDir = 0.25f;
        // 替换为InputManager调用
        if (InputManager.IsAnyMoveKeyPressed())
        {
            dodgeDir = 1.0f;
        }
        animator.SetFloat("dodgeDir", dodgeDir);

    }

    protected void UpdateMove()
    {
        if (isGround)
        {
            canDoubleJump = true;
        }

        bool isJump = animator.GetCurrentAnimatorStateInfo(0).IsName("jump");
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("doubleJump"))
        {
            isJump = true;
        }
        bool isDrop = animator.GetCurrentAnimatorStateInfo(0).IsName("drop");

        if (!isDrop && !animator.GetCurrentAnimatorStateInfo(0).IsName("move") && !isJump)
        {
            return;
        }

        // 替换为InputManager调用
        float horizontalInput = InputManager.GetHorizontalInput();
        float verticalInput = InputManager.GetVerticalInput();


        if (CrossPlatformInputManager.Instance.MoveDirection != Vector2.zero) {
            horizontalInput = CrossPlatformInputManager.Instance.MoveDirection.x;
            verticalInput = CrossPlatformInputManager.Instance.MoveDirection.y;
        }

        // 替换为InputManager调用
        if (InputManager.IsSpaceDown())
        {
            if (isGround)
            {
                Jump();
            }
            else if (canDoubleJump)
            {
                canDoubleJump = false;
                DoubleJump();
            }
        }

        if (horizontalInput != 0f || verticalInput != 0f)
        {
            float hAdd = Time.deltaTime * moveSpeed * horizontalInput;
            float vAdd = Time.deltaTime * moveSpeed * verticalInput;
            float x = transform.position.x + hAdd;
            float z = transform.position.z + vAdd;
            AddMoveOffset(new Vector3(hAdd, 0, vAdd));
        }

        animator.SetFloat("InputH", horizontalInput);
        animator.SetFloat("InputV", verticalInput);

        Vector3 movement = new Vector3(horizontalInput, 0f, verticalInput);
        if (movement.magnitude > 0.1f)
        {
            movement.Normalize();
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }


    public void UseJump() {

        if (isGround)
        {
            Jump();
        }
        else if (canDoubleJump)
        {
            canDoubleJump = false;
            DoubleJump();
        }
    }

    protected void UpdateAttack()
    {
        if (comboTimer > 0f)
        {
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0f)
            {
                comboCount = 0;
                Debug.Log("连击中断");
            }
        }

        if (heavyAttackTimer > 0)
        {
            heavyAttackTimer -= Time.deltaTime;
            if (heavyAttackTimer <= 0)
            {
                // 替换为InputManager调用
                if (animator.GetCurrentAnimatorStateInfo(0).IsName("skill1"))
                {
                    heavyAttackTimer = 0;
                    FaceToNearestEnemy();
                    animator.SetTrigger("skill1Attack");
                    Debug.Log("time out , skill1Attack");
                }
            }
        }

        if (defenseTimer > 0)
        {
            defenseTimer -= Time.deltaTime;
        }

        // 替换为InputManager调用
        if (InputManager.IsVDown())
        {
            
            if (animator.GetCurrentAnimatorStateInfo(0).IsName("move"))
            {
                if (bigFireParticleSystem.IsAlive())
                {
                    moveSpeed = moveSpeed / 3;
                    bigFireParticleSystem.Stop();
                    animator.speed = 1;
                }
                else
                {
                    animator.SetTrigger("skill3");
                }
            }
        }

        //// 替换为InputManager调用
        //if (InputManager.IsKDown())
        //{
        //    UseHeavyAttack();
        //}


        if (InputManager.IsJHeld())
        {

            attackChargeTime += Time.deltaTime;
            if (attackChargeTime >= ATTACK_CHARGE_NEED_TIME) 
            {
                UseHeavyAttackStart();
            }
        }


        // 替换为InputManager调用
        if (InputManager.IsFDown())
        {
            if (animator.GetCurrentAnimatorStateInfo(0).IsName("move") || animator.GetCurrentAnimatorStateInfo(0).IsName("drop") ||
                animator.GetCurrentAnimatorStateInfo(0).IsName("jump") || animator.GetCurrentAnimatorStateInfo(0).IsName("doubleJump"))
            {
                TriggerSkill2();
            }
        }
        // 替换为InputManager调用
        else if (InputManager.IsLDown())
        {
            UseDefense();
        }
        
        else  if (InputManager.IsJDown())
        {

            attackChargeTime = 0;
            //UseAttackStart();
        }
        // 替换为InputManager调用
        else if (InputManager.IsJUp())
        {
            UseAttack();
        }

        animator.SetInteger("comboCount", comboCount);

        // 替换为InputManager调用
        if (!isGround && InputManager.IsODown())
        {
            CreatePlant();
        }
    }
    public void UseDefense()
    {
        if (defenseTimer <= 0)
        {
            Defense();
            animator.SetTrigger("defense");
            defenseTimer = defenseCdTime;
        }
    }

    public void UseAttack() 
    {

        bool isGrounded = Physics.Raycast(transform.position, Vector3.down, 0.1f);

        if (!isGrounded || animator.GetCurrentAnimatorStateInfo(0).IsName("jump"))
        {
            animator.SetTrigger(AnimStateUtil.STATE_NAME_JUMP_ATTACK);
        }


        if (attackChargeTime < ATTACK_CHARGE_NEED_TIME)
        {

            UseSimpleAttack();
        }
        else
        {
            UseHeavyAttack();
        }
    }


    public void UseSimpleAttack()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("move") || (animator.GetCurrentAnimatorStateInfo(0).IsName("skill1_attack")))
        {
            ResetMatrail();
            FaceToNearestEnemy();
            comboCount = 1;
            comboTimer = comboDuration;
        }
        else if (comboCount == 1 && animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.5f && animator.GetCurrentAnimatorStateInfo(0).IsName("attack1"))
        {
            FaceToNearestEnemy();
            comboCount = 2;
            comboTimer = comboDuration;
        }
        else if (comboCount == 2 && animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.5f && animator.GetCurrentAnimatorStateInfo(0).IsName("attack2"))
        {
            FaceToNearestEnemy();
            comboCount = 3;
            comboTimer = comboDuration;
            ChangeAttackMaterial();
            DelayResetMatrail(1.0f);
        }


    }



    /**
     * 蓄力攻击
     */
    public void UseHeavyAttack()
    {
        if (heavyAttackTimer > 0)
        {
            heavyAttackTimer = 0;
            FaceToNearestEnemy();
            animator.SetTrigger("skill1Attack");
            Debug.Log("k key up , skill1Attack");
        }
    }

    /**
     * 开始蓄力
     */
    public void UseHeavyAttackStart() {

        bool canSkill = false;
        bool isGrounded = Physics.Raycast(transform.position, Vector3.down, 0.1f);

        if (!isGrounded || animator.GetCurrentAnimatorStateInfo(0).IsName("jump"))
        {
            //animator.SetTrigger("jumpAttack");
            canSkill = false;
        }
        else if (heavyAttackTimer > 0)
        {
            canSkill = false;
        }
        else if (animator.GetCurrentAnimatorStateInfo(0).IsName("move"))
        {
            canSkill = true;
        }
        else if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.7f && animator.GetCurrentAnimatorStateInfo(0).IsName("attack1"))
        {
            canSkill = true;
        }
        else if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.7f && animator.GetCurrentAnimatorStateInfo(0).IsName("attack2"))
        {
            canSkill = true;
        }

        if (canSkill)
        {
            FaceToNearestEnemy();
            animator.ResetTrigger("skill1Attack");
            animator.SetTrigger("skill1");
            heavyAttackTimer = heavyAttackCdTime;
            ChangeAttackMaterial();
            Debug.Log("start  skill1 , heavyAttackTimer : " + heavyAttackTimer);
        }


    }

    private void CreatePlant()
    {
        float distance = -1.0f;
        Vector3 spawnPosition = transform.position + transform.up * distance;
        Instantiate(Resources.Load<GameObject>("Prefabs/Plant"), spawnPosition, Quaternion.identity);
    }

    public void FaceToNearestEnemy()
    {
        GameObject target = DetectRangeClosestEnemy();
        if (target != null)
        {
            Vector3 direction = (target.transform.position - transform.position).normalized;
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = targetRotation;
        }
    }

    protected override void Attack()
    {
        comboCount = 0;
        comboTimer = 0f;
        base.Attack();
    }

    protected IEnumerator ClearComboForFixedTime(float delay)
    {
        yield return new WaitForSeconds(delay);
        comboCount = 0;
        comboTimer = 0f;
    }

    protected IEnumerator PlayBigFireForFixedTime(float delay)
    {
        yield return new WaitForSeconds(delay);
        bigFireParticleSystem.Play();
    }

    protected override void Skill3()
    {
        if (skill3Prefab == null)
        {
            return;
        }

        GameObject target = DetectRangeClosestEnemy(enemyLayer, attackRange * 3, attackAngle);
        if (target == null)
        {
            return;
        }

        for (int i = 0; i < 100; i++)
        {
            GameObject skillObj = GameObject.Instantiate(skill3Prefab);
            TrackBullet trackBullet = skillObj.GetComponent<TrackBullet>();
            if (trackBullet != null)
            {
                trackBullet = skillObj.AddComponent<TrackBullet>();
                trackBullet.SetTarget(target.transform);
                trackBullet.speed = 30f;
                trackBullet.owner = gameObject;
                trackBullet.damge = 1;
                trackBullet.delayTimer = i * 0.05f;

                float x = Random.Range(target.transform.position.x - 20, target.transform.position.x + 20);
                float y = Random.Range(target.transform.position.y + 15, target.transform.position.y + 20);
                float z = Random.Range(target.transform.position.z - 20, target.transform.position.z + 20);

                trackBullet.transform.position = new Vector3(x, y, z);
            }
        }
    }


    public void ResetAttackChargeTime() {
        attackChargeTime = 0f;
    }

    public void AddAttackChargeTime(float addValue)
    {
        attackChargeTime += addValue;
    }

    public bool AttackChargeEnough()
    {
        if (attackChargeTime >= ATTACK_CHARGE_NEED_TIME) { 
            return true;
        }
        return false;
    }

}