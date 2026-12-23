using UnityEngine;

 
/**
 * 有方向的子弹
 */
public class DirectionBullet : BaseBullet
{

    public Vector3 direction = Vector3.left; // 方向



    protected override void Start()
    {
        base.Start();
        //Invoke("OnTimeoutDestory",8);
        direction = direction.normalized;
        transform.LookAt(direction);
        //transform.eulerAngles = new Vector3(90, 0, -90);
    }

    protected override void UpdateMove()
    {

            
        // 计算朝向目标的方向
        //transform.LookAt(direction);
            
        // 移动子弹
        transform.Translate(direction * speed * Time.deltaTime, Space.World);

    }


    protected override void Rebound(BattleUnit targetBattleUnit)
    {
        owner = targetBattleUnit.gameObject;
        direction = -direction;
        transform.LookAt(direction);
    }

    protected override void ReboundToOwner(BattleUnit targetBattleUnit)
    {
        direction = ((owner.transform.position + new Vector3(0, 2, 0)) - gameObject.transform.position).normalized;
        owner = targetBattleUnit.gameObject;
        transform.LookAt(direction);
    }





}