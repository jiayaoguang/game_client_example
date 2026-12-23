using UnityEngine;

public class RotateObject : MonoBehaviour
{
    public float rotationSpeed = 30f; // 旋转速度（度/秒）


    public Vector3 rotateDir = Vector3.up;

    void Update()
    {
        // 绕Y轴旋转
        transform.Rotate(rotateDir * rotationSpeed * Time.deltaTime);

        // 或者绕多个轴旋转
        // transform.Rotate(new Vector3(0, rotationSpeed, 0) * Time.deltaTime);
    }
}