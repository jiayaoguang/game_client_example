using UnityEngine;
using UnityEngine.UI;

public class OpenSettingsButton : MonoBehaviour
{
    private void Start()
    {
        //DontDestroyOnLoad(gameObject);

        // 绑定按钮点击事件
        GetComponent<Button>().onClick.AddListener(() =>
        {
            // 调用全局单例的方法打开设置面板
            if (SettingsUIManager.Instance != null)
            {
                SettingsUIManager.Instance.OpenSettingsPanel();
            }
            else
            {
                Debug.LogError("SettingsUIManager 未初始化！请先加载包含GlobalManager的场景");
            }
        });
    }
}