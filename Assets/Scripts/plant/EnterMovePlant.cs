using System.Collections;
using UnityEngine;

/**
 * 碰到就移动的平台
 */
public class EnterMovePlant : MonoBehaviour
{


    public Vector3 targetPosition; // 目标位置
    public float moveSpeed = 5f; // 移动速度
    public float returnSpeed = 2f; // 返回速度

    private float originalYPosition; // 原始Y位置
    //private Rigidbody rb;
    private bool isMovingToTarget = false;
    private Vector3 originalPosition;


    private GameObject enterObject;

    void Start()
    {
        //rb = GetComponent<Rigidbody>();
        originalPosition = transform.position; // 记录初始位置
    }

    void OnCollisionEnter(Collision collision)
    {
        enterObject = collision.gameObject;
        //isMovingToTarget = true;
        //rb.isKinematic = true; // 禁用物理，以便我们手动控制位置
 
    }

    //void OnCollisionExit(Collision collision)
    //{
    //    Debug.Log("OnCollisionExit.......");
    //    isMovingToTarget = false;
        
    //}

    void Update()
    {
        if (enterObject != null && targetPosition != null)
        {

            // 计算与目标点的距离
            float distanceToTarget = Vector3.Distance(transform.position, targetPosition);

            // 如果距离大于停止距离，继续移动
            if (distanceToTarget > 0.1f)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            }
            else
            {
                // 到达目标点后停止移动
                isMovingToTarget = false;
            }

        }
        else
        {
            // 缓慢回到原来位置
            transform.position = Vector3.MoveTowards(transform.position, originalPosition, returnSpeed * Time.deltaTime);
            enterObject = null;
        }
    }

}