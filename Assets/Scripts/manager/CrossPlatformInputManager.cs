using UnityEngine;

/// <summary>
/// 跨平台输入管理器（全局单例）
/// </summary>
public class CrossPlatformInputManager : MonoBehaviour
{
    public static CrossPlatformInputManager Instance { get; private set; }

    [Tooltip("场景中的虚拟摇杆引用")]
    public Joystick moveJoystick;

    #region 公开输入属性
    /// <summary>
    /// 移动方向（归一化）
    /// </summary>
    public Vector2 MoveDirection => moveJoystick ? moveJoystick.MoveDirection : Vector2.zero;

    /// <summary>
    /// 3D移动方向（X/Z轴）
    /// </summary>
    public Vector3 MoveDirection3D => moveJoystick ? moveJoystick.Get3DMoveDirection() : Vector3.zero;

    /// <summary>
    /// 是否正在移动
    /// </summary>
    public bool IsMoving => MoveDirection.magnitude > 0.01f;
    #endregion

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}