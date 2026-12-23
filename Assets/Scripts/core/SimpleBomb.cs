using System.Collections;
using UnityEngine;

/**
 * 炸弹
 */
public class SimpleBomb : MonoBehaviour
{


    public float bombRange = 3;


    public LayerMask bombLayer;
    public float delayBombTime = 1f;


    private LayerMask enemyLayer;


    //private MeshFilter childMeshFilter;


    public GameObject attackRangePrefab;
    private GameObject attackRangeObj;
    public float maxAliveTime = 5;

    private bool willBomb = false;

    void Start()
    {
        enemyLayer = LayerMask.GetMask(new string[] { "Player" });
        if (bombLayer == 0) { 
            bombLayer = LayerMask.GetMask(new string[] { "Env" });
        }

        //gameObject.AddComponent<MeshRenderer>();


        if (attackRangePrefab != null) {
            attackRangeObj = Instantiate(attackRangePrefab);
        }
        
        if (attackRangeObj != null) { 
            attackRangeObj.transform.parent = transform;
            attackRangeObj.transform.localScale = new Vector3(3, 0.001f, 3);
            attackRangeObj.SetActive(false);
        }


        Invoke("OnTimeoutBomb", maxAliveTime);
    }

    private void OnTimeoutBomb(){
        Bomb();
        Invoke("OnTimeoutDestroy", 0.2f);
    }

    void OnTimeoutDestroy()
    {

        Destroy(gameObject);
    }

    public void SetAttackRangeObj(GameObject attackRangeObj) { 
    
        this.attackRangeObj = attackRangeObj;
    }



    void OnCollisionEnter(Collision collision)
    {

        // 检查碰撞对象的层级是否为"Env"
        if ((bombLayer.value & (1 << collision.gameObject.layer)) == 0)
        {
            return;
        }
        willBomb = true;
        if (attackRangeObj !=   null) { 
            attackRangeObj.SetActive(true);


            attackRangeObj.GetComponent<MeshFilter>().mesh = MeshUtil.CreateMesh(bombRange , 0, 360,40);
        }

        // 延迟调用 DelayBomb
        StartCoroutine(DelayBomb());
    }


       
    public IEnumerator DelayBomb() {

        if (delayBombTime > 0) { 
            yield return new WaitForSeconds(delayBombTime);
        }
        Bomb();
        yield return new WaitForSeconds(0.2f);
        Destroy(gameObject);
    }

    private void Bomb() {
        //播放爆炸特效
        GameObject bombEffect = PrefabManager.Instance.CreateExplosion();
        if (bombEffect != null)
        {
            bombEffect.transform.parent = transform;
            ParticleSystem bombParticle = bombEffect.GetComponent<ParticleSystem>();
            if (bombParticle != null)
            {
                bombParticle.transform.position = this.transform.position;
                bombParticle.Play();

            }
        }

        //结算伤害
        // 检测攻击范围内的所有敌人
        Collider[] hitEnemies = Physics.OverlapSphere(
            transform.position,
            bombRange,
            enemyLayer
        );



        foreach (Collider hitCollider in hitEnemies)
        {
            // 排除自身
            if (hitCollider.gameObject == gameObject)
            {
                continue;
            }

            Vector3 targetDirection = (hitCollider.transform.position - transform.position).normalized;

            // 计算目标方向与自身朝向的夹角
            BattleUnit battleUnit = hitCollider.gameObject.GetComponent<BattleUnit>();
            if (battleUnit == null)
            {
                continue;
            }


            battleUnit.BeAttack(null, 0);

        }
    }










    public void Update()
    {
        if (willBomb && attackRangeObj != null) {
            attackRangeObj.SetActive(true);

            attackRangeObj.transform.position = transform.position;
            attackRangeObj.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));


        }
    }

}