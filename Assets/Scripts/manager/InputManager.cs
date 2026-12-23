using UnityEngine;

/// <summary>
/// 输入管理静态类（非MonoBehaviour版本）：统一管理所有玩家输入检测
/// 无需挂载到游戏对象，直接通过类名调用
/// </summary>
public static class InputManager
{
	#region 通用方向输入
	/// <summary>
	/// 获取水平方向输入值（A/D 或 左右方向键，范围 [-1,1]）
	/// </summary>
	public static float GetHorizontalInput()
	{
		return Input.GetAxis("Horizontal");
	}

	/// <summary>
	/// 获取垂直方向输入值（W/S 或 上下方向键，范围 [-1,1]）
	/// </summary>
	public static float GetVerticalInput()
	{
		return Input.GetAxis("Vertical");
	}
	#endregion

	#region 场景控制输入
	/// <summary>
	/// F1键按下（切换到Stage2场景）
	/// </summary>
	public static bool IsF1Down()
	{
		return Input.GetKeyDown(KeyCode.F1);
	}

	/// <summary>
	/// F2键按下（切换到Stage3场景）
	/// </summary>
	public static bool IsF2Down()
	{
		return Input.GetKeyDown(KeyCode.F2);
	}

	/// <summary>
	/// P键按下（触发提示文本）
	/// </summary>
	public static bool IsPDown()
	{
		return Input.GetKeyDown(KeyCode.P);
	}
	#endregion

	#region 移动/闪避/跳跃输入
	/// <summary>
	/// 左Shift键按下（触发闪避）
	/// </summary>
	public static bool IsLeftShiftDown()
	{
		return Input.GetKeyDown(KeyCode.LeftShift);
	}

	/// <summary>
	/// 空格键按下（触发跳跃/二段跳）
	/// </summary>
	public static bool IsSpaceDown()
	{
		return Input.GetKeyDown(KeyCode.Space);
	}

	/// <summary>
	/// 检测是否按住任意移动方向键（W/A/S/D）
	/// </summary>
	public static bool IsAnyMoveKeyPressed()
	{
		return Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) ||
			   Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D);
	}

	/// <summary>
	/// 检测是否按住Shift键（原加速移动逻辑备用）
	/// </summary>
	public static bool IsShiftHeld()
	{
		return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
	}
	#endregion

	#region 攻击/技能/防御输入
	/// <summary>
	/// K键按下（技能1开始蓄力）
	/// </summary>
	public static bool IsKDown()
	{
		return Input.GetKeyDown(KeyCode.K);
	}

	/// <summary>
	/// K键抬起（技能1立即释放）
	/// </summary>
	public static bool IsKUp()
	{
		return Input.GetKeyUp(KeyCode.K);
	}

	/// <summary>
	/// K键持续按住（检测蓄力超时逻辑）
	/// </summary>
	public static bool IsKHeld()
	{
		return Input.GetKey(KeyCode.K);
	}

	/// <summary>
	/// F键按下（触发技能2）
	/// </summary>
	public static bool IsFDown()
	{
		return Input.GetKeyDown(KeyCode.F);
	}

	/// <summary>
	/// L键按下（触发防御）
	/// </summary>
	public static bool IsLDown()
	{
		return Input.GetKeyDown(KeyCode.L);
	}

	/// <summary>
	/// J键按下（普通攻击/连击）
	/// </summary>
	public static bool IsJDown()
	{
		return Input.GetKeyDown(KeyCode.J);
	}

    public static bool IsJHeld()
    {
        return Input.GetKey(KeyCode.J);
    }

    /// <summary>
    /// J键按下（普通攻击/连击）
    /// </summary>
    public static bool IsJUp()
    {
        return Input.GetKeyUp(KeyCode.J);
    }

    /// <summary>
    /// O键按下（空中创建Plant）
    /// </summary>
    public static bool IsODown()
	{
		return Input.GetKeyDown(KeyCode.O);
	}

	/// <summary>
	/// V键按下（触发技能3）
	/// </summary>
	public static bool IsVDown()
	{
		return Input.GetKeyDown(KeyCode.V);
	}
	#endregion
}