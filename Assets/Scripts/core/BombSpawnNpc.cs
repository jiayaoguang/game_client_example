using UnityEngine;
class BombSpawnNpc : BattleUnit
{
    public float spwanCdTime = 3f;


    public Vector3 spwanOffset = new Vector3(0, 3, 0);


    private float spwanTimer;

    public float detectionRadius = 10;

    private LayerMask enemyLayer;

    public Transform target; // 当前目标

    public GameObject bombPrefab;


    protected override void Start()
    {
        base.Start();

        
        enemyLayer = LayerMask.GetMask(new string[] { "Player" });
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

            }
        }
    }

    public override void BeAttack(BattleUnit attackUnit, int attackType)
    {
        HpManager.Instance.SubHp(gameObject, 10);
        int hp = HpManager.Instance.GetHp(gameObject);
        healthBar.UpdateHealthBar(hp);
        if (hp <= 0)
        {
            Die();
        }
        else
        {

        }
    }


    private void Die() { 
        Destroy(gameObject);
    }


    protected override void Update() {

        base.Update();
        int hp = HpManager.Instance.GetHp(gameObject);
        if (hp <= 0) {
            return;
        }

        if (target == null) {
            DetectEnemy();
            if (target == null) { 
                return;
            }
        }


        // 检测玩家是否在范围内
        float distanceToPlayer = Vector3.Distance(transform.position, target.transform.position);

        // 可选：在攻击范围内触发攻击逻辑
        if (distanceToPlayer >= detectionRadius)
        { 
            return;
        }


        if (spwanTimer > 0) { 
            spwanTimer -= Time.deltaTime;
            return;
        }
        spwanTimer = spwanCdTime;


        GameObject bomb;
        if (bombPrefab != null)
        {
            bomb = GameObject.Instantiate(bombPrefab);
        }
        else {
            bomb = PrefabManager.Instance.CreateBomb();
        }

        Vector3 spwanPoint = transform.position + spwanOffset;

        bomb.transform.position = spwanPoint;
    }


}