using UnityEngine;

 
/**
 * 有方向的子弹
 */
public abstract class BaseBullet : MonoBehaviour
{
    public float speed = 100.0f; // 子弹的移动速度

    public GameObject owner;

    public int damge = 1;



    protected bool endMove = false;


    public float delayTimer = 0f;

    public float maxAliveTime = 8.0f;


    public BulletBeDefenseType beDefenseType = BulletBeDefenseType.DestroyAndDamageOwner;

    //击中后子弹存活时间
    public float afterHitAliveTime = 0.1f;

    protected virtual void Start()
    {
        Destroy(gameObject, maxAliveTime);

    }

    protected virtual void Update()
    {

        if (delayTimer > 0f) {
            delayTimer -= Time.deltaTime;
            return;
        }

        if (endMove) {

            //碰到了就停止移动,等待超时销毁

        }
        else
        {

            UpdateMove();
        }
    }

    protected abstract void UpdateMove();

    protected virtual void OnTriggerEnter(Collider other)
    {
        OnHitTarget(other.gameObject);
    }


    protected virtual void OnHitTarget(GameObject targetObject)
    {

        if (targetObject == owner) {
            return;
        }

        if (targetObject.CompareTag(owner.tag))
        {
            return;
        }


        // 如果子弹与目标碰撞，销毁子弹
        Debug.Log("bullet hit target");

        

       
        

        BattleUnit battleUnit = targetObject.GetComponent<BattleUnit>();
        if (battleUnit != null)
        {
            Animator targetAnimator = battleUnit.GetComponent<Animator>();



            if (targetAnimator != null && targetAnimator.GetCurrentAnimatorStateInfo(0).IsName("defense"))
            {
                BulletBeDefense(battleUnit);
            }
            else
            {

                battleUnit.TakeDamage(damge);
                //battleUnit.BeAttack();
                gameObject.GetComponent<Collider>().enabled = false;
                endMove = true;
                Destroy(gameObject, afterHitAliveTime);
            }

        }
        else {
            endMove = true;
            Destroy(gameObject);
        }

        //Invoke("OnTimeoutDestory", 0.5f);

    }


    private void BulletBeDefense(BattleUnit targetBattleUnit) 
    {

        switch (beDefenseType) {
            case BulletBeDefenseType.Destroy:
                endMove = true;
                Destroy(gameObject);
                break;
            case BulletBeDefenseType.DelayDestroy:
                endMove = true;
                Destroy(gameObject, 0.1f);
                break;
                
            case BulletBeDefenseType.DestroyAndDamageOwner:
                endMove = true;
                HurtOwner();
                Destroy(gameObject);
                break;
            case BulletBeDefenseType.rebound:
                Rebound(targetBattleUnit);
                break;
            case BulletBeDefenseType.reboundToOwner:
                ReboundToOwner(targetBattleUnit);
                break;
            default:
                Destroy(gameObject);
                break;
        }

       
    }

    protected virtual void Rebound(BattleUnit targetBattleUnit) { 
        
    }

    protected virtual void ReboundToOwner(BattleUnit targetBattleUnit)
    {
        //direction = ((owner.transform.position + new Vector3(0, 2, 0)) - gameObject.transform.position).normalized;
        //owner = targetBattleUnit.gameObject;
        //transform.LookAt(direction);
    }

    private void HurtOwner() {
        if (owner == null) {
            return;
        }
        BattleUnit battleUnit = owner.gameObject.GetComponent<BattleUnit>();
        if (battleUnit != null)
        {
            battleUnit.TakeDamage(damge);
        }

    }


    private void OnTimeoutDestory() { 
        Destroy(gameObject);
    }


    public void SetSpeed(float speed)
    {
        this.speed = speed;
    }
}