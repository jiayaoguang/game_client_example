using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // 原生按钮则替换为using UnityEngine.UI;
using System.Collections;
using UnityEngine.UI; // 协程必备

public class SceneSwitcher : MonoBehaviour
{
    public string targetSceneName;
    public TMP_Text loadTips; // 可选：加载提示文本（如“加载中...50%”）


    public void Start()
    {
        Button button = GetComponent<Button>();
        if (button != null) {
            button.onClick.AddListener(() => {
                SwitchSceneAsync();
            });
        }
    }

    // 异步跳转方法（绑定按钮的方法）
    public void SwitchSceneAsync()
    {
        StartCoroutine(LoadSceneCoroutine(targetSceneName));
    }

    // 协程实现异步加载
    private IEnumerator LoadSceneCoroutine(string sceneName)
    {
        // 开始异步加载，设置为“加载完成后激活场景”
        AsyncOperation asyncOp = SceneManager.LoadSceneAsync(sceneName);
        asyncOp.allowSceneActivation = true; // 设为false可手动控制激活时机

        // 实时获取加载进度（0~0.9为加载中，1.0为加载完成）
        while (!asyncOp.isDone)
        {
            float progress = Mathf.Clamp01(asyncOp.progress / 0.9f); // 转换为0~1的进度
            if (loadTips != null)
            {
                loadTips.text = $"加载中...{(int)(progress * 100)}%";
            }
            yield return null; // 等待下一帧
        }
    }
}