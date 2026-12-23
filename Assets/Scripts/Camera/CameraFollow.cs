using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CameraFollow : MonoBehaviour
{
    [Header("目标设置")]
    public Transform target;          // 需要跟随的物体
    [Header("偏移参数")]
    public Vector3 offset = new Vector3(0, 5, -20); // XYZ轴偏移量
    [Header("平滑控制")]
    [Range(0.01f, 5f)] public float smoothSpeed = 0.125f; // 平滑速度（值越大跟随越紧）
    [Range(3f, 15f)] public float minDistance = 5f;       // 最小跟随距离
    [Range(5f, 20f)] public float maxDistance = 10f;      // 最大跟随距离

    private Vector3 targetPosition;
    private float currentDistance;

    void Start()
    {
        // 初始化摄像机位置（可选）
        transform.position = target.position + offset;
        currentDistance = offset.z;
    }

    void LateUpdate()
    {
        if (!target) return;

        // 基础跟随逻辑
        targetPosition = target.position + offset;

        // 平滑移动（使用Lerp插值）
        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );

        //鼠标滚轮控制距离（按住右键拖动）
        //if (Input.GetAxis("Mouse ScrollWheel") != 0f)
        //{
        //    currentDistance -= Input.GetAxis("Mouse ScrollWheel") * 10f;
        //    currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
        //    offset.z = currentDistance;
        //}

        // 自动调整高度（可选：保持Y轴固定偏移）
        // transform.position = new Vector3(
        //     transform.position.x,
        //     target.position.y + offset.y,
        //     transform.position.z
        // );
    }
}