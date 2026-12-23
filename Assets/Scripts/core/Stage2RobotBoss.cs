using System.Collections;
using UnityEngine;

public class Stage2RobotBoss : AvatarBattleUnit
{
    public Transform player; // 玩家对象
    public GameObject bulletPrefab; // 子弹预制体
    public float attackDuration = 3f; // 攻击间隔时间

    //private GameObject bullet; // 当前子弹实例
    private float attackTimer = 0f; // 攻击计时器


    private int bulletSpeed = 30;


    public GameObject passLevelItem;


    //获取右手
    private Transform fireChildTransform;

    protected override void Start()
    {
        base.Start();
        if (enemyLayer == 0)
        {
            enemyLayer = LayerMask.GetMask(new string[] { "Player" });
        }
        animator.speed = 0.2f;
        animator.applyRootMotion = false;

        fireChildTransform = GetComponent<Animator>().GetBoneTransform(HumanBodyBones.LeftEye);

    }

    protected override void Update()
    {

        if (IsDie())
        {

            passLevelItem.SetActive(true);
            Debug.Log("die SetActive");

            return;
        }

        base.Update();

        
        if (attackTimer > 0)
        {
            attackTimer -= Time.deltaTime;
        }
        else
        {
            if (!animator.GetCurrentAnimatorStateInfo(0).IsName("move"))
            {
                return;
            }

            // 执行攻击
            animator.SetTrigger("skill3");
            
            attackTimer = attackDuration; // 重置攻击计时器
        }
    }


    protected override void Skill3() { 
        CreateBullet();
    }

    private void CreateBullet()
    {

        // 生成子弹并设置目标
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        if (fireChildTransform != null)
        {
            bullet.transform.position = fireChildTransform.position + new Vector3(0, 20, 0);
        }
        else 
        { 
            bullet.transform.position = transform.position + new Vector3(0,200,0);
        }
        bullet.transform.rotation = Quaternion.Euler(new Vector3(180,0,0));
        bullet.transform.localScale = new Vector3(10, 10, 10);
        
        TrackBullet trackBullet = bullet.GetComponent<TrackBullet>();

        if (trackBullet != null && player != null)
        {
            trackBullet.SetTarget(player);
            trackBullet.owner = this.gameObject;
            trackBullet.speed = bulletSpeed;
            trackBullet.damge = 10;
            bulletSpeed += 10;
        }
        else
        {
            Debug.LogWarning("TrackBullet component or player not found!");
        }
    }

    
}