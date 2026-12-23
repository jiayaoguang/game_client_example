using UnityEngine;

public class TopDownCamera : MonoBehaviour
{
    [Header("目标设置")]
    public Transform target; // 角色（通常是脊柱或胸部骨骼）
    public Vector3 defaultOffset = new Vector3(0, 1.5f, -3f); // 默认偏移（背后视角）
    public Vector3 combatOffset = new Vector3(0, 1.2f, -1.5f); // 战斗/瞄准偏移

    [Header("旋转控制")]
    public float mouseSensitivity = 3f;
    public float minPitch = -60f;
    public float maxPitch = 80f;
    private float yaw = 0f;
    private float pitch = 0f;

    [Header("平滑参数")]
    public float rotationSmoothTime = 0.125f;
    public float moveSmoothTime = 0.2f;
    public float fovSmoothTime = 0.3f;
    private Vector3 rotationSmoothVelocity;
    private Vector3 moveSmoothVelocity;
    private float currentFOV;

    [Header("碰撞检测")]
    public LayerMask collisionLayer;
    public float collisionRadius = 0.3f;
    public float collisionOffset = 0.1f;

    [Header("战斗状态")]
    public bool isCombatMode = false;
    public float combatFOV = 50f; // 战斗时拉近视野
    private float defaultFOV = 60f;

    [Header("遮挡处理")]
    public float minCameraDistance = 0.5f; // 最近可拉近的距离
    private bool isObstructed = false;

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        currentFOV = defaultFOV;
        cam.fieldOfView = currentFOV;
        yaw = transform.eulerAngles.y;
        pitch = transform.eulerAngles.x;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // 1. 处理鼠标输入（旋转）
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // 2. 平滑旋转
        Vector3 targetRotation = new Vector3(pitch, yaw);
        transform.eulerAngles = Vector3.SmoothDamp(transform.eulerAngles, targetRotation, ref rotationSmoothVelocity, rotationSmoothTime);

        // 3. 选择偏移（战斗/默认）
        Vector3 currentOffset = isCombatMode ? combatOffset : defaultOffset;

        // 4. 计算目标位置
        Vector3 desiredPosition = target.position + transform.rotation * currentOffset;

        // 5. 碰撞检测
        if (Physics.SphereCast(target.position, collisionRadius, (desiredPosition - target.position).normalized, out RaycastHit hit,
                              Vector3.Distance(target.position, desiredPosition), collisionLayer))
        {
            float distance = Vector3.Distance(target.position, hit.point);
            desiredPosition = target.position + (desiredPosition - target.position).normalized * (distance - collisionOffset);
            isObstructed = true;
        }
        else
        {
            isObstructed = false;
        }

        // 6. 平滑移动摄像机
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref moveSmoothVelocity, moveSmoothTime);

        // 7. 战斗模式FOV变化
        float targetFOV = isCombatMode ? combatFOV : defaultFOV;
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFOV, fovSmoothTime * Time.deltaTime);

        // 8. 始终看向角色（可调整偏移避免遮挡头部）
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }

    // 外部调用：切换战斗模式（如按下右键瞄准）
    public void SetCombatMode(bool combat)
    {
        isCombatMode = combat;
    }
}