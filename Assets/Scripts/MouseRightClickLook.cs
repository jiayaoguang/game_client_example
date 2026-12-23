using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseRightClickLook : MonoBehaviour
{
    public float mouseSensitivity = 100f; // 鼠标灵敏度
    public Transform playerBody; // 角色或物体的Transform组件

    private float xRotation = 0f; // 用于限制垂直旋转
    private bool isRightMouseButtonPressed = false; // 用于检测鼠标右键是否按下

    void Update()
    {
        // 检测鼠标右键按下
        if (Input.GetMouseButtonDown(1)) // 1 是鼠标右键的代码
        {
            isRightMouseButtonPressed = true;
            Cursor.lockState = CursorLockMode.Locked; // 锁定光标
            Cursor.visible = false; // 隐藏光标
        }

        // 检测鼠标右键释放
        if (Input.GetMouseButtonUp(1))
        {
            isRightMouseButtonPressed = false;
            Cursor.lockState = CursorLockMode.None; // 解锁光标
           // Cursor.visible = true; // 显示光标
        }

        // 只有在鼠标右键按下时才进行旋转
        if (isRightMouseButtonPressed)
        {
            // 获取鼠标输入
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

            // 计算垂直旋转
            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f); // 限制垂直旋转角度

            // 应用旋转
            transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            playerBody.Rotate(Vector3.up * mouseX);
        }
    }
}