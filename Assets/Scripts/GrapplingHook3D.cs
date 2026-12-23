using UnityEngine;

public class GrapplingHook3D : MonoBehaviour
{
    public LineRenderer lineRenderer;
    public Transform player; // 角色位置
    public Transform hookPoint; // 钩锁目标点
    public float pullForce = 5f; // 拉力大小
    public int segmentCount = 10; // 绳子分段数
    public float maxHookDistance = 10f; // 钩锁的最大距离
    private Rigidbody targetRb; // 目标物体的Rigidbody
    private bool isHooked = false; // 是否钩中目标

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = segmentCount + 2; // 起点 + 分段点 + 终点
    }

    void Update()
    {
        // 更新绳子位置
        UpdateRopePositions();

        // 检测鼠标点击发射钩锁
        if (Input.GetMouseButtonDown(0))
        {
            LaunchHook();
        }

        // 如果钩中目标，施加拉力
        if (isHooked && targetRb != null)
        {
            PullTarget();
        }
    }

    void LaunchHook()
    {
        Ray ray = new Ray(player.position, player.forward); // 正前方发射射线
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maxHookDistance))
        {
            if (hit.collider.CompareTag("Target")) // 假设目标物体有"Target"标签
            {
                hookPoint.position = hit.point; // 设置钩锁目标点
                targetRb = hit.collider.GetComponent<Rigidbody>(); // 获取目标物体的Rigidbody
                isHooked = true;
            }
        }
    }

    void PullTarget()
    {
        if (targetRb != null)
        {
            // 计算从目标到角色的方向
            Vector3 direction = (player.position - hookPoint.position).normalized;
            // 施加拉力
            targetRb.AddForce(direction * pullForce, ForceMode.Force);
        }
    }

    void UpdateRopePositions()
    {
        if (!isHooked)
        {
            lineRenderer.enabled = false; // 如果没有钩中目标，隐藏绳子
            return;
        }

        lineRenderer.enabled = true;

        // 更新起点（角色位置）
        lineRenderer.SetPosition(0, player.position);

        // 更新终点（钩锁目标点）
        lineRenderer.SetPosition(segmentCount + 1, hookPoint.position);

        // 更新中间点（平滑效果）
        for (int i = 0; i < segmentCount; i++)
        {
            float t = (float)i / segmentCount;
            Vector3 point = Vector3.Lerp(player.position, hookPoint.position, t);
            // 可以添加随机偏移或物理效果（如摆动）
            point += Random.insideUnitSphere * 0.05f; // 简单摆动效果（可选）
            lineRenderer.SetPosition(i + 1, point);
        }
    }
}