using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/**
 * 移动的平台
 */
public class MoveObject : MonoBehaviour
{
    public Vector3 pointA; // 起点
    public Vector3 pointB; // 终点
    public float speed = 2.0f; // 移动速度
    public float waitTime = 0.0f; // 在端点停留的时间



    protected Vector3 currentTarget;
    private float timer;
    private bool movingToB = true;


    public int moveTimes = -1;




    protected virtual void Start()
    {
        currentTarget = pointB;
    }

    protected virtual void Update()
    {

        if (moveTimes == 0) {
            return;
        }

        // 移动
        transform.position = Vector3.MoveTowards(
            transform.position,
            currentTarget,
            speed * Time.deltaTime
        );

        

        // 检查是否到达目标点
        if (Vector3.Distance(transform.position, currentTarget) < 0.01f)
        {
           

            if (waitTime > 0)
            {
                timer += Time.deltaTime;
                if (timer < waitTime) return;
                timer = 0;
            }

            // 切换目标点
            currentTarget = movingToB ? pointA : pointB;
            movingToB = !movingToB;


            if (moveTimes != -1) {
                moveTimes--;
            }
        }
    }



}
