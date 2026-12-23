using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BalckHole : MonoBehaviour
{
    public LayerMask enemyLayer;

    public float attractRange = 100;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //LayerMask enemyLayer = LayerMask.GetMask(new string[] { "Enemy" });

        // 检测攻击范围内的所有敌人
        Collider[] hitEnemies = Physics.OverlapSphere(
            transform.position,
            attractRange,
            enemyLayer
        );
        if (hitEnemies == null || hitEnemies.Length == 0) {
            return;
        }


        foreach (Collider c in hitEnemies) {
            GameObject target = c.gameObject;
            BattleUnit battleUnit = target.GetComponent<BattleUnit>();
            if (battleUnit == null) {
                continue;
            }

            // 计算当前物体到目标的方向向量
            Vector3 direction = (transform.position - target.transform.position).normalized;
            direction.y = 0f;
            // 移动物体（每帧按方向和速度移动）
            float speed = 4;
            battleUnit.AddMoveOffset(direction * speed * Time.deltaTime);

        }

    }
}
