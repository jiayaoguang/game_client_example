using UnityEngine;

/// <summary>
/// 全局UI管理器（保证UI切场景不销毁）
/// 挂载到GlobalUI根物体上
/// </summary>
public class GlobalUIManager : MonoBehaviour
{
    // 单例：保证全局唯一
    public static GlobalUIManager Instance;

    private void Awake()
    {
        // 核心逻辑：标记根物体不销毁，且只保留一个实例
        if (Instance == null)
        {
            Instance = this;
            // 关键：标记根物体（GlobalUI）不销毁，子物体自动保留
            DontDestroyOnLoad(gameObject);
            Debug.Log("GlobalUI 已标记为切场景不销毁");
        }
        else
        {
            // 避免重复创建（比如重新加载初始化场景）
            Destroy(gameObject);
        }
    }
}