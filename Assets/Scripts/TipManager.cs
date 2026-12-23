using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TipManager : MonoBehaviour
{

    public static TipManager instance;

    // 定义提示数据结构
    public class TipData
    {
        public string message;
        public Color color;

        public TipData(string msg, Color col)
        {
            message = msg;
            color = col;
        }
    }

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI tipsText;
    [SerializeField] private CanvasGroup tipsGroup;

    [Header("Settings")]
    [SerializeField] private float displayDuration = 0.5f;
    [SerializeField] private float fadeDuration = 0.3f;
    [SerializeField] private float verticalSpacing = 40f;
    [SerializeField] private Color defaultColor = Color.white; // 默认提示颜色

    private static Queue<TipData> tipsQueue = new Queue<TipData>();

    private bool isTipsActive = false;
    private Vector3 startPosition;
    private Vector3 targetPosition;

    void Awake()
    {
        
        instance = this;
    }


    private void Start()
    {
        // 初始化位置
        startPosition = tipsText.rectTransform.anchoredPosition;
        targetPosition = startPosition;

        // 确保初始状态隐藏
        tipsGroup.alpha = 0;
        tipsText.gameObject.SetActive(false);
        tipsText.color = defaultColor; // 设置默认颜色

    }

    void Update()
    {
        // 简单的位置动画（可选）
        if (isTipsActive)
        {
            tipsText.rectTransform.anchoredPosition =
                Vector3.Lerp(tipsText.rectTransform.anchoredPosition,
                targetPosition,
                Time.deltaTime * 15f);
        }
    }

    public void AddTips(string message) {
        AddTips(message,Color.black);
    }

    // 添加带颜色的提示
    public void AddTips(string message, Color tipColor)
    {
        // 如果未指定颜色，使用默认颜色
        Color finalColor = tipColor != default ? tipColor : defaultColor;

        tipsQueue.Enqueue(new TipData(message, finalColor));

        if (!isTipsActive)
        {
            ShowNextTips();
        }
    }

    private void ShowNextTips()
    {
        if (tipsQueue.Count == 0) return;

        // 更新目标位置（多行显示时向下移动）
        targetPosition = new Vector3(
            startPosition.x,
            startPosition.y - (tipsQueue.Count - 1) * verticalSpacing,
            startPosition.z
        );

        TipData nextTip = tipsQueue.Dequeue();
        tipsText.text = nextTip.message;
        tipsText.color = nextTip.color; // 应用颜色
        tipsText.gameObject.SetActive(true);

        isTipsActive = true;
        StartCoroutine(AnimateTips());
    }

    private IEnumerator AnimateTips()
    {
        // 淡入
        float fadeProgress = 0f;
        while (fadeProgress < fadeDuration)
        {
            fadeProgress += Time.deltaTime;
            tipsGroup.alpha = Mathf.Lerp(0, 1, fadeProgress / fadeDuration);
            yield return null;
        }

        // 等待显示时间
        yield return new WaitForSeconds(displayDuration);

        // 淡出
        fadeProgress = 0f;
        while (fadeProgress < fadeDuration)
        {
            fadeProgress += Time.deltaTime;
            tipsGroup.alpha = Mathf.Lerp(1, 0, fadeProgress / fadeDuration);
            yield return null;
        }

        // 隐藏并准备下一个
        isTipsActive = false;
        tipsText.gameObject.SetActive(false);

        // 显示队列中的下一个提示
        if (tipsQueue.Count > 0)
        {
            ShowNextTips();
        }
    }

    // 可选：添加清除所有提示的方法
    public void ClearAllTips()
    {
        tipsQueue.Clear();
        StopAllCoroutines();
        tipsText.gameObject.SetActive(false);
        isTipsActive = false;
        tipsText.color = defaultColor; // 重置为默认颜色
    }

    //// 添加默认颜色版本的AddTips（可选）
    //public void AddTips(string message)
    //{
    //    AddTips(message, default);
    //}
}