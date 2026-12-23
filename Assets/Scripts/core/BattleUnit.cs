using Unity.VisualScripting;
using UnityEngine;

//[RequireComponent(typeof(CharacterController))]
public abstract class BattleUnit : MonoBehaviour
{

    public const int ATTACK_TYPE_HEAVY = 0;
    public const int ATTACK_TYPE_SIMPLE_STEP_1 = 1;
    public const int ATTACK_TYPE_SIMPLE_STEP_2 = 2;
    public const int ATTACK_TYPE_SIMPLE_STEP_3 = 3;
    public const int ATTACK_TYPE_DEFENSE = 4;

    protected Animator animator;


    protected FloatingHealthBar healthBar;


    public Vector3 healthBarOffset = new Vector3(0, 2, 0);


    public Vector3 healthBarScale = new Vector3(0.2f, 0.2f, 0.2f);

    public int maxHp = 100;


    private Vector3 moveOffset = Vector3.zero;







    protected virtual void Start()
    {
        this.animator = GetComponent<Animator>();

        HpManager.Instance.SetHp(this.gameObject, maxHp);

        GameObject healthBarObj = HealthBarManager.Instance.CreateHealthBar(gameObject, maxHp);
        healthBar = healthBarObj.GetComponent<FloatingHealthBar>();
        healthBarObj.transform.position += healthBarOffset;
        healthBar.gameObject.transform.localScale = healthBarScale;
       
    }


    public abstract void BeAttack(BattleUnit attackUnit ,int attackType);



    public void TakeDamage(int damage)
    {


        HpManager.Instance.SubHp(gameObject, damage);
        int hp = HpManager.Instance.GetHp(gameObject);
        healthBar.UpdateHealthBar(hp);
        if (hp <= 0)
        {
            animator.SetTrigger("die");
        }
        else
        {
            animator.SetTrigger("simpleAttackDamage");
        }
    }



    protected virtual void OnEnable()
    {
        if (healthBar != null && !healthBar.IsDestroyed())
        {
            healthBar.gameObject.SetActive(true);
        }
    }
    protected virtual void OnDisable()
    {
        if (healthBar != null && !healthBar.IsDestroyed() && healthBar.isActiveAndEnabled)
        {
            healthBar.gameObject.SetActive(false);
        }
    }

    public void UpdateHealthBar(int hp) {
        healthBar.UpdateHealthBar(hp);
        if (hp <= 0)
        {
            animator.SetTrigger("die");
        }
        else
        {
            animator.SetTrigger("simpleAttackDamage");
        }
    }


    protected GameObject DetectRangeClosestEnemy(LayerMask enemyLayer,float range, float angle)
    {
        // 检测攻击范围内的所有敌人
        Collider[] hitEnemies = Physics.OverlapSphere(
            transform.position,
            range,
            enemyLayer
        );

        // 计算半角
        float halfAngle = angle;

        // 获取自身朝向
        Vector3 forward = transform.forward;

        GameObject closestEnemy = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider hitCollider in hitEnemies)
        {
            // 排除自身
            if (hitCollider.gameObject == gameObject)
            {
                continue;
            }

            BattleUnit battleUnit = hitCollider.gameObject.GetComponent<BattleUnit>();
            if (battleUnit != null) {
                if (battleUnit.IsDie()) {
                    continue;
                }
            }

            Vector3 targetDirection = (hitCollider.transform.position - transform.position).normalized;

            // 计算目标方向与自身朝向的夹角
            float targetAngle = Vector3.Angle(forward, targetDirection);

            // 检查是否在扇形角度范围内
            if (targetAngle <= halfAngle)
            {
                // 计算与目标的距离
                float distanceToTarget = Vector3.Distance(transform.position, hitCollider.transform.position);

                // 如果当前目标比之前记录的更近，则更新最近敌人
                if (distanceToTarget < closestDistance)
                {
                    closestDistance = distanceToTarget;
                    closestEnemy = hitCollider.gameObject;
                }
            }
        }

        return closestEnemy;
    }



    protected virtual void Update()
    {

        
        


    }


    


    protected virtual void LateUpdate()
    {
        
        
        if ( moveOffset != Vector3.zero) {

            MoveOffset(moveOffset);
            moveOffset = Vector3.zero;
        }

        healthBar.transform.position = transform.position + healthBarOffset;
    }

    protected virtual void MoveOffset(Vector3 moveOffset) {
        transform.position += moveOffset;
    }


    ///**
    // * 这个方法调用多次，最后一次会覆盖之前的
    // * TODO
    // */
    //public virtual void MovePosition(Vector3 targetPosition)
    //{
    //    rb.MovePosition(targetPosition);
    //}


    public virtual void AddMoveOffset(Vector3 moveOffset)
    {
        this.moveOffset += moveOffset;
    }

    //public virtual void AddForce(Vector3 force)
    //{
    //    //rb.AddForce(force);
    //}




    public bool IsDie() {
        int hp = HpManager.Instance.GetHp(gameObject);
        if (hp<=0) {
            return true;
        }
        return false;
    }

}