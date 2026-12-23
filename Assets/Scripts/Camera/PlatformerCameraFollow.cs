using UnityEngine;

[RequireComponent(typeof(Camera))]
public class PlatformerCameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector2 offset = new Vector2(0, 2);
    public float smoothSpeed = 00.125f;
    public float minX, maxX; // 场景左右边界
    public float minY, maxY; // 可选：上下边界（适用于某些关卡）

    private Camera cam;
    private float targetX, targetY;

    void Start()
    {
        cam = GetComponent<Camera>();
        targetX = target.position.x;
        targetY = target.position.y;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // 更新目标位置（带延迟）
        targetX = Mathf.Lerp(targetX, target.position.x, Time.deltaTime * 5f);
        targetY = Mathf.Lerp(targetY, target.position.y, Time.deltaTime * 3f);

        // 计算期望位置
        Vector3 desiredPosition = new Vector3(targetX, targetY, transform.position.z) +
                                 new Vector3(offset.x, offset.y, 0);

        // 限制边界
        desiredPosition.x = Mathf.Clamp(desiredPosition.x, minX, maxX);
        desiredPosition.y = Mathf.Clamp(desiredPosition.y, minY, maxY);


        Vector3 velocity = Vector3.zero;

        // 平滑跟随
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition,
                                               ref velocity, smoothSpeed);
    }
}