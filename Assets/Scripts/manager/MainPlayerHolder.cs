using UnityEngine;

// 用来持有主角的单例类
public class MainPlayerHolder : MonoBehaviour
{
    // 1. 单例实例（全局唯一）
    public static MainPlayerHolder Instance;

    // 2. 公开的 Player 字段（你要的）
    public Player player;

    // 单例初始化 + 跨场景不销毁
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 切换场景不删除
        }
        else
        {
            Destroy(gameObject); // 重复则销毁
        }
    }
}

