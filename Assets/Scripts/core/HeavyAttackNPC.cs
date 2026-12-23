using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class HeavyAttackNPC : AvatarBattleUnit
{
    public float moveSpeed = 10f;          // NPC移动速度
    //public float detectionRange = 10f;   // 检测玩家的范围
    
    private Transform player;             // 玩家Transform（需在Inspector中赋值）

    private float minZ = 20f;            // Z轴最小位置
    private float maxZ = 300f;           // Z轴最大位置
    private bool movingForward = true;   // 移动方向标志




  



    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;

    private float attackCdTime = 0f;


    public float Radius = 10;          //外半径  以及寻找半径

    private float skill1AttackTimer = 0f;

    protected override void Start()
    {

        base.Start();

        if (enemyLayer == 0) { 
            enemyLayer = LayerMask.GetMask(new string[] { "Player" });
        }



        meshRenderer = this.GetComponent<MeshRenderer>();
        meshFilter = GetComponent<MeshFilter>();
        //meshFilter.mesh = CreateMesh(Radius, innerRadius, angleDegree, Segments);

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
        if (attackCdTime > 0) { 
            attackCdTime -= Time.deltaTime;
        }

        if (skill1AttackTimer > 0) { 
            skill1AttackTimer -= Time.deltaTime;
        }


        if (animator.GetCurrentAnimatorStateInfo(0).IsName("skill1")) {
            if (skill1AttackTimer <= 0) { 
                animator.SetTrigger("skill1Attack");
            }
            return;
        }

        
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName("move"))
        {
            return;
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
                else
                {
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
    }

    // NPC在Z轴上来回移动
    void MoveInZAxis()
    {

        animator.SetFloat("InputV", 0f);
        animator.SetFloat("InputH", 1f);

        float currentZ = transform.position.z;

        if (movingForward)
        {
            // 向Z轴正方向移动
            transform.position += (moveSpeed * Time.deltaTime * Vector3.forward);
            if (currentZ >= maxZ)
            {
                movingForward = false;
                transform.rotation *= Quaternion.Euler(0, 180f, 0);

            }
        }
        else
        {
            // 向Z轴负方向移动
            transform.position -= (moveSpeed * Time.deltaTime * Vector3.forward);
            if (currentZ <= minZ)
            {
                transform.rotation *= Quaternion.Euler(0, 180f, 0);

                movingForward = true;
            }
        }
    }

    // NPC移动到玩家位置
    void MoveToPlayer(float distanceToPlayer)
    {
        


        // 可选：在攻击范围内触发攻击逻辑
        if (distanceToPlayer <= attackRange)
        {
            if ( animator.GetCurrentAnimatorStateInfo(0).IsName("move") && attackCdTime <= 0) {
                AttackPlayer();
            }
                
        }
        else if (animator.GetCurrentAnimatorStateInfo(0).IsName("move"))
        {
           


            // 计算移动方向
            Vector3 direction = (player.position - transform.position).normalized;
            direction.y=0f;
            // 移动NPC
            //Vector3 newPosi = rb.position  + direction * moveSpeed * Time.deltaTime;

            AddMoveOffset(direction * moveSpeed * Time.deltaTime);

            //transform.LookAt(player.transform);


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


        attackCdTime = 1.0f;

        Debug.Log("Attacking player!");
        // 这里添加攻击逻辑（如造成伤害、播放动画等）
        animator.SetTrigger("skill1");

        skill1AttackTimer = Random.Range(0.0f, 2.0f);

        

        ChangeAttackMaterial();
    }





    //Mesh CreateMesh(float radius, float innerradius, float angledegree, int segments)
    //{
    //    //vertices(顶点):
    //    int vertices_count = segments * 2 + 2;              //因为vertices(顶点)的个数与triangles（索引三角形顶点数）必须匹配
    //    Vector3[] vertices = new Vector3[vertices_count];
    //    float angleRad = Mathf.Deg2Rad * angledegree;
    //    float angleCur = angleRad;
    //    float angledelta = angleRad / segments;
    //    for (int i = 0; i < vertices_count; i += 2)
    //    {
    //        float cosA = Mathf.Cos(angleCur);
    //        float sinA = Mathf.Sin(angleCur);

    //        vertices[i] = new Vector3(radius * cosA, 0, radius * sinA);
    //        vertices[i + 1] = new Vector3(innerradius * cosA, 0, innerradius * sinA);
    //        angleCur -= angledelta;
    //    }

    //    //triangles:
    //    int triangle_count = segments * 6;
    //    int[] triangles = new int[triangle_count];
    //    for (int i = 0, vi = 0; i < triangle_count; i += 6, vi += 2)
    //    {
    //        triangles[i] = vi;
    //        triangles[i + 1] = vi + 3;
    //        triangles[i + 2] = vi + 1;
    //        triangles[i + 3] = vi + 2;
    //        triangles[i + 4] = vi + 3;
    //        triangles[i + 5] = vi;
    //    }

    //    //uv:
    //    Vector2[] uvs = new Vector2[vertices_count];
    //    for (int i = 0; i < vertices_count; i++)
    //    {
    //        uvs[i] = new Vector2(vertices[i].x / radius / 2 + 0.5f, vertices[i].z / radius / 2 + 0.5f);
    //    }

    //    //负载属性与mesh
    //    Mesh mesh = new Mesh();
    //    mesh.vertices = vertices;
    //    mesh.triangles = triangles;
    //    mesh.uv = uvs;
    //    return mesh;
    //}


}
