using System.Collections;
using UnityEngine;


public class Bomb : MonoBehaviour
{
    public float initialSpeed = 10f; // 初始速度
    public float angle = 45f; // 发射角度（度）

    public float bombRange = 3;


    private float detectionRadius = 100;

    private Transform target; // 当前目标


    private LayerMask enemyLayer;


    private LayerMask envLayer;

    //private MeshFilter childMeshFilter;


    private GameObject attackRangeObj;

    private bool willBomb = false;

    void Start()
    {
        enemyLayer = LayerMask.GetMask(new string[] { "Player" });
        envLayer = LayerMask.GetMask(new string[] { "Env" });
        DetectEnemy();
        Launch();
        //gameObject.AddComponent<MeshRenderer>();

        attackRangeObj = gameObject.transform.GetChild(0).gameObject;


        attackRangeObj.transform.parent = transform;
        attackRangeObj.transform.localScale = new Vector3(3, 0.001f, 3);
        attackRangeObj.SetActive(false);


        Invoke("OnTimeoutDestroy", 10);
    }

    void OnTimeoutDestroy(){
        Destroy(gameObject);
    }


    void DetectEnemy()
    {


        // 检测一定范围内的敌人
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, detectionRadius, enemyLayer);
        if (hitColliders.Length > 0)
        {
            foreach (Collider collider in hitColliders)
            {
  
                target = collider.transform;
                Debug.Log("find enemy :" + target.gameObject.name);

            }
        }
    }


    void Launch()
	{
		if (target == null) return;

		// 计算方向向量
		Vector3 direction = target.position - transform.position;
		float height = direction.y; // 目标高度差
		direction.y = 0; // 忽略高度差，只计算水平距离
		float distance = direction.magnitude; // 水平距离
		float a = angle * Mathf.Deg2Rad; // 转换为弧度
		direction.Normalize();

		// 计算初始速度分量
		float v0x = Mathf.Sqrt(distance * Physics.gravity.magnitude / Mathf.Sin(2 * a)) * Mathf.Cos(a);
		float v0y = Mathf.Sqrt(distance * Physics.gravity.magnitude / Mathf.Sin(2 * a)) * Mathf.Sin(a);

		// 设置初始速度
		GetComponent<Rigidbody>().velocity = direction * v0x + Vector3.up * v0y;
	}

    void OnCollisionEnter(Collision collision)
    {

        // 检查碰撞对象的层级是否为"Env"
        if ((envLayer.value & (1 << collision.gameObject.layer)) == 0)
        {
            return;
        }
        willBomb = true;
        attackRangeObj.SetActive(true);


        attackRangeObj.GetComponent<MeshFilter>().mesh = MeshUtil.CreateMesh(bombRange , 0, 360,40);

        // 延迟调用 DelayBomb
        StartCoroutine(DelayBomb());
    }


       
    public IEnumerator DelayBomb() {


        yield return new WaitForSeconds(2f);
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


            battleUnit.BeAttack(null,0);
           
        }
        yield return new WaitForSeconds(0.2f);
        Destroy(gameObject);
    }









    public void Update()
    {
        if (willBomb) {
            attackRangeObj.SetActive(true);

            attackRangeObj.transform.position = transform.position;
            attackRangeObj.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));


        }
    }

}