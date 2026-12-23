using UnityEngine;

 
public class TrackBullet : BaseBullet
{

    public Transform target; // 目标对象的 Transform


    public float endPosiY = 3;





    protected override void Start()
    {
        base.Start();
        endPosiY += Random.Range(-1f, 1f);
    }

    protected override void Update()
    {
        base.Update();
 

        if (endMove) {

            if (transform.position.y <= endPosiY) {
                return;
            }
            transform.Translate(transform.forward * speed * Time.deltaTime, Space.World);

        }

    }


    protected override void UpdateMove()
    {
        if (target == null)
        {
            return;

        }

        // 计算朝向目标的方向
        Vector3 direction = (target.position - transform.position).normalized;
        transform.LookAt(target);

        // 移动子弹
        transform.Translate(direction * speed * Time.deltaTime, Space.World);

    }


    protected override void Rebound(BattleUnit targetBattleUnit)
    {
        GameObject newTarget = owner;

        owner = target.gameObject;
        target = newTarget.transform;

        this.transform.LookAt(target);

    }

    protected override void ReboundToOwner(BattleUnit targetBattleUnit)
    {
        Rebound(targetBattleUnit);
    }




    public void SetTarget(Transform target) {
        this.target = target.transform;
    }


}