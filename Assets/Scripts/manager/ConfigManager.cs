using Config;
using System;
using System.Collections.Generic;
using UnityEngine;

public class ConfigManager : MonoBehaviour
{
    public static ConfigManager Instance;

    // 配置缓存：类名 → sn → 配置对象
    private readonly Dictionary<string, Dictionary<int, object>> _configDict = new();

    private void Start()
    {
        // 单例安全初始化
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadAllConfig();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LoadAllConfig()
    {
        // 只需要在这里加泛型加载，全平台安全
        LoadConfig<ConfCard>();

        // 测试加载
        var card = GetConfig<ConfCard>(5);
    }

    /// <summary>
    /// 泛型加载配置（无反射、全平台兼容、安卓/WebGL不报错）
    /// </summary>
    public List<T> LoadConfig<T>()
    {
        Type configType = typeof(T);
        string fileName = configType.Name;

        // 加载配置文件
        TextAsset jsonAsset = Resources.Load<TextAsset>($"Configs/{fileName}");
        if (jsonAsset == null)
        {
            Debug.LogError($"配置文件不存在: Configs/{fileName}.json");
            return null;
        }

        try
        {
            // 直接反序列化（无反射、全平台最稳）
            List<T> configList = JsonManager.Instance.DeserializeList<T>(jsonAsset.text);

            // 存入字典
            SaveConfigToDict(configList);

            Debug.Log($"配置加载成功: {fileName} 共 {configList.Count} 条");
            return configList;
        }
        catch (Exception e)
        {
            Debug.LogError($"加载配置失败 {fileName}: {e.Message}\n{e.StackTrace}");
            return null;
        }
    }

    /// <summary>
    /// 泛型安全存储配置到字典
    /// </summary>
    private void SaveConfigToDict<T>(List<T> configList)
    {
        if (configList == null || configList.Count == 0)
            return;

        Type type = typeof(T);
        string className = type.Name;

        if (!_configDict.ContainsKey(className))
            _configDict[className] = new Dictionary<int, object>();

        // 获取sn字段（只获取一次，性能更高）
        var snField = type.GetField("sn");
        if (snField == null)
        {
            Debug.LogError($"❌ {className} 缺少 public int sn 字段");
            return;
        }

        // 批量存入字典
        foreach (T item in configList)
        {
            int sn = (int)snField.GetValue(item);
            _configDict[className][sn] = item;
        }
    }

    /// <summary>
    /// 泛型获取配置
    /// </summary>
    public T GetConfig<T>(int sn) where T : class
    {
        string className = typeof(T).Name;

        if (_configDict.TryGetValue(className, out var idDict) && idDict.TryGetValue(sn, out var config))
            return config as T;

        Debug.LogWarning($"⚠️ 未找到 {className} sn={sn}");
        return null;
    }
}