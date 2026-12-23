using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;

/// <summary>
/// 通用倒计时组件（支持UI文本显示、暂停/重置、结束回调）
/// </summary>
[RequireComponent(typeof(TMP_Text))] // 自动挂载Text组件（若用TextMeshPro可替换为TMPro.TextMeshProUGUI）
public class CountdownTimer : MonoBehaviour
{

    //初始倒计时总时长（秒）
    private float totalTime = 59*60f;

    //是否自动开始倒计时
    private bool autoStart = true;
    [Tooltip("是否显示毫秒（true: 10.00s | false: 10s）")]
    public bool showMilliseconds = false;

    // 剩余倒计时时间
    private float remainingTime;
    // 是否正在倒计时
    private bool isCounting = false;
    // UI文本组件（用于显示倒计时）
    private TMP_Text countdownText;
    // 倒计时结束回调（可绑定自定义逻辑）
    public Action OnCountdownFinished;


    public CountdownTimer Instance;


    private void Awake()
    {
        // 获取UI文本组件（若用TextMeshPro，替换为GetComponent<TMPro.TextMeshProUGUI>()）
        countdownText = GetComponent<TMP_Text>();

        totalTime = ((DataManager.instance.roomMsg.endTimes - DataManager.instance.roomMsg.startTimes) / 1000L);

        // 初始化剩余时间
        remainingTime = totalTime;


        Instance = this;

    }

    private void Start()
    {
        // 自动开始倒计时
        if (autoStart)
        {
            StartCountdown();
        }
        else
        {
            // 显示初始时间
            UpdateCountdownText();
        }
    }

    private void Update()
    {
        // 非倒计时状态则跳过
        if (!isCounting || remainingTime <= 0)
        {
            return;
        }

        // 逐帧减少时间（Time.deltaTime：上一帧到当前帧的时间，保证帧率无关）
        remainingTime -= Time.deltaTime;

        // 限制最小时间为0
        if (remainingTime < 0)
        {
            remainingTime = 0;
        }

        // 更新UI显示
        UpdateCountdownText();

        // 倒计时结束逻辑
        if (remainingTime <= 0)
        {
            StopCountdown();
            // 触发结束回调
            OnCountdownFinished?.Invoke();
        }
    }

    /// <summary>
    /// 开始倒计时（可手动调用）
    /// </summary>
    public void StartCountdown()
    {
        // 初始化剩余时间
        remainingTime = totalTime;

        isCounting = true;
        UpdateCountdownText();
    }

    /// <summary>
    /// 暂停倒计时
    /// </summary>
    public void PauseCountdown()
    {
        isCounting = false;
    }

    /// <summary>
    /// 重置倒计时（恢复到初始总时长）
    /// </summary>
    /// <param name="newTotalTime">可选：传入新的总时长，不传则用原配置</param>
    public void ResetCountdown(float? newTotalTime = null)
    {
        // 若传入新时长则更新
        if (newTotalTime.HasValue)
        {
            totalTime = newTotalTime.Value;
        }
        remainingTime = totalTime;
        isCounting = false;
        UpdateCountdownText();
    }

    /// <summary>
    /// 停止倒计时（直接结束）
    /// </summary>
    public void StopCountdown()
    {
        isCounting = false;
        remainingTime = 0;
        UpdateCountdownText();
    }

    /// <summary>
    /// 更新倒计时UI文本显示
    /// </summary>
    private void UpdateCountdownText()
    {
        if (countdownText == null)
        {
            return;
        }

        // 格式化时间显示
        if (showMilliseconds)
        {
            // 显示秒.毫秒（如：10.50s）
            countdownText.text = $"{remainingTime:0.00}s";
        }
        else
        {
            // 只显示秒（如：10s），若时间超过60秒可扩展为 分:秒 格式
            int seconds = Mathf.FloorToInt(remainingTime);
            if (totalTime > 60)
            {
                int minutes = seconds / 60;
                seconds = seconds % 60;
                countdownText.text = $"{minutes:D2}:{seconds:D2}"; // 01:20 格式
            }
            else
            {
                countdownText.text = $"{seconds}s";
            }
        }
    }

    // 编辑器下实时预览（可选）
    private void OnValidate()
    {
        if (countdownText == null)
        {
            countdownText = GetComponent<TMPro.TMP_Text>();
        }
        UpdateCountdownText();
    }
}