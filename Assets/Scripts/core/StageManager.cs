using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StageManager : MonoBehaviour
{
    private static StageManager instance;
    public static StageManager Instance => instance;

    [Header("Panel Settings")]
    public GameObject stagePanel;
    public float fadeDuration = 0.5f; // 淡入淡出动画持续时间（秒）
    private float displayDuration = 1f; // 面板显示持续时间（秒）

    [Header("Boss Settings")]
    public GameObject[] stageBosses; // 使用数组管理所有Boss（按阶段顺序）
    public Vector3 bossSpawnPosition = new Vector3(180, 5, 150);

    private Image panelImage; // 用于控制透明度的Image组件
    private TMP_Text stageText; // 用于显示文本的TMP_Text组件
    private int currentStage = 0;
    private GameObject currentBoss;

    private GameObject oldBoss;

    private bool isEnd = false;

    void Awake()
    {
        instance = this;
        
    }

    void Start()
    {
        panelImage = stagePanel.GetComponent<Image>();
        stageText = stagePanel.GetComponentInChildren<TMP_Text>();
        stagePanel.SetActive(false);


        StartCoroutine(DelayStartFirstStage());
    }

    IEnumerator DelayStartFirstStage() {
        yield return new WaitForSeconds(1f);


        StartNextStage();

    }

    private void Update()
    {
        if (isEnd || currentStage == 0) { 
        
            return;
        }
        int hp = HpManager.Instance.GetHp(currentBoss);

        if (hp <= 0)
        {

            
            StartNextStage();
            
        }
    }

    public void StartNextStage()
    {
        oldBoss = currentBoss;
        StartCoroutine(DelayDisactivateOldBoss());

        if (currentStage >= stageBosses.Length)
        {
            isEnd = true;
            // 更新UI文本
            stageText.text = "Congratulations on clearing the level";
        }
        else {

            currentStage++;
            // 更新UI文本
            stageText.text = $"Enter Stage: {currentStage}";
            // 激活Boss
            activateBoss();
        }

        

       

        // 启动面板动画
        StartCoroutine(FadeInPanel());
        StartCoroutine(FadeOutPanelAfterDelay());



        
    }

    // 淡入动画协程
    private IEnumerator FadeInPanel()
    {
        stagePanel.SetActive(true);
        float elapsedTime = 0f;
        Color panelColor = panelImage.color;

        while (elapsedTime < fadeDuration)
        {
            panelColor.a = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);
            panelImage.color = panelColor;
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        panelColor.a = 1f;
        panelImage.color = panelColor;
    }

    // 延迟激活Boss
    private void activateBoss()
    {
       

        // 激活当前阶段的Boss
        if (currentStage - 1 < stageBosses.Length && stageBosses[currentStage - 1] != null)
        {
            currentBoss = stageBosses[currentStage - 1];
            currentBoss.SetActive(true);
            currentBoss.transform.position = bossSpawnPosition;
        }
        else
        {
            isEnd = true;

            Debug.LogWarning($"No Boss assigned for Stage {currentStage}!");
        }
    }

    // 延迟隐藏旧Boss
    private IEnumerator DelayDisactivateOldBoss()
    {
        yield return new WaitForSeconds(3f);

        // 禁用上一个Boss（如果存在）
        if (oldBoss != null)
        {
            oldBoss.SetActive(false);
        }

        
    }


    // 淡出动画协程（延迟执行）
    private IEnumerator FadeOutPanelAfterDelay()
    {
        yield return new WaitForSeconds(displayDuration);
        StartCoroutine(FadeOutPanel());
    }

    // 淡出动画协程
    private IEnumerator FadeOutPanel()
    {
        float elapsedTime = 0f;
        Color panelColor = panelImage.color;

        while (elapsedTime < fadeDuration)
        {
            panelColor.a = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            panelImage.color = panelColor;
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        panelColor.a = 0f;
        panelImage.color = panelColor;
        stagePanel.SetActive(false);
    }
}