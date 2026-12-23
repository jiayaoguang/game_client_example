using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

/// <summary>
/// 游戏设置UI管理类（集成显示/音频/控制设置 + 保存/重置 + 退出游戏）
/// 适配Unity 2022 + URP，使用TextMeshPro
/// </summary>
public class SettingsUIManager : MonoBehaviour
{

    public static SettingsUIManager Instance;

    [Header("核心设置数据")]
    public GameSettings gameSettings; // 绑定ScriptableObject设置资产

    [Header("显示设置UI")]
    public TMP_Dropdown resolutionDropdown;
    public Toggle fullScreenToggle;
    public TMP_Dropdown qualityDropdown;

    [Header("音频设置UI")]
    public Slider masterVolumeSlider;
    public Slider bgmVolumeSlider;
    public Slider sfxVolumeSlider;

    [Header("控制设置UI")]
    public TextMeshProUGUI jumpKeyText;
    public TextMeshProUGUI attackKeyText;

    [Header("操作按钮UI")]
    public Button saveButton;
    public Button resetButton;
    public Button closeButton;
    public Button quitButton; // 退出游戏按钮

    public Button settingsButton;

    [Header("退出确认弹窗UI")]
    public GameObject quitConfirmPanel;
    public Button confirmQuitButton;
    public Button cancelQuitButton;

    [Header("设置面板根物体")]
    public GameObject settingsPanel; // 整个设置面板，用于关闭

    // 私有变量
    private Resolution[] resolutions; // 分辨率缓存
    private bool isListeningForKey = false; // 是否监听按键绑定
    private KeyCode currentEditingKey; // 当前编辑的按键类型


    private void Awake()
    {


        // 核心逻辑：标记根物体不销毁，且只保留一个实例
        if (Instance == null)
        {
            Instance = this;

            Debug.Log("GlobalUI 已标记为切场景不销毁");
        }
        else
        {
            // 避免重复创建（比如重新加载初始化场景）
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // ========== 第一步：全局空值校验（关键！） ==========
        CheckAllUIRefs();

        // 安全校验：必选参数不能为空
        if (gameSettings == null)
        {
            Debug.LogError("[SettingsUIManager] 请先绑定GameSettings资产！");
            enabled = false;
            return;
        }

        // 初始化设置数据
        gameSettings.LoadSettings();

        // 初始化UI控件
        InitResolutionDropdown();
        InitUIVlaues();

        // 绑定所有UI事件
        BindAllUIEvents();

        // 隐藏退出确认弹窗
        if (quitConfirmPanel != null)
        {
            quitConfirmPanel.SetActive(false);
            Debug.Log("[SettingsUIManager] 退出确认弹窗已默认隐藏");
        }
    }

    /// <summary>
    /// 校验所有UI引用是否为空（快速定位赋值问题）
    /// </summary>
    private void CheckAllUIRefs()
    {
        if (quitButton == null) Debug.LogError("[SettingsUIManager] quitButton 未赋值！");
        if (quitConfirmPanel == null) Debug.LogError("[SettingsUIManager] quitConfirmPanel 未赋值！");
        if (confirmQuitButton == null) Debug.LogError("[SettingsUIManager] confirmQuitButton 未赋值！");
        if (cancelQuitButton == null) Debug.LogError("[SettingsUIManager] cancelQuitButton 未赋值！");
        if (saveButton == null) Debug.LogWarning("[SettingsUIManager] saveButton 未赋值！");
        if (closeButton == null) Debug.LogWarning("[SettingsUIManager] closeButton 未赋值！");
        if (settingsPanel == null) Debug.LogWarning("[SettingsUIManager] settingsPanel 未赋值！");
    }

    /// <summary>
    /// 初始化分辨率下拉框
    /// </summary>
    private void InitResolutionDropdown()
    {
        // 👇 安卓平台直接隐藏分辨率选项
#if UNITY_ANDROID && !UNITY_EDITOR
        resolutionDropdown.gameObject.SetActive(false);
        Debug.Log("安卓平台不支持分辨率切换，已隐藏下拉框");
        return;
#endif

        // 以下只有 PC / Editor 执行
        if (resolutionDropdown == null)
        {
            Debug.LogError("[SettingsUIManager] resolutionDropdown 未赋值，跳过分辨率初始化");
            return;
        }

        resolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();

        TMP_Dropdown.OptionDataList options = new TMP_Dropdown.OptionDataList();
        int currentResIndex = 0;

        for (int i = 0; i < resolutions.Length; i++)
        {
            string optionText = $"{resolutions[i].width}×{resolutions[i].height}";
            options.options.Add(new TMP_Dropdown.OptionData(optionText));

            if (resolutions[i].width == gameSettings.screenWidth &&
                resolutions[i].height == gameSettings.screenHeight)
            {
                currentResIndex = i;
            }
        }

        resolutionDropdown.options = options.options;
        resolutionDropdown.value = currentResIndex;
        resolutionDropdown.RefreshShownValue();
    }

    /// <summary>
    /// 初始化UI控件值（同步设置数据）
    /// </summary>
    private void InitUIVlaues()
    {
        // 显示设置
        if (fullScreenToggle != null) fullScreenToggle.isOn = gameSettings.isFullScreen;
        if (qualityDropdown != null) qualityDropdown.value = gameSettings.qualityLevel;

        // 音频设置
        if (masterVolumeSlider != null) masterVolumeSlider.value = gameSettings.masterVolume;
        if (bgmVolumeSlider != null) bgmVolumeSlider.value = gameSettings.bgmVolume;
        if (sfxVolumeSlider != null) sfxVolumeSlider.value = gameSettings.sfxVolume;

        // 控制设置
        if (jumpKeyText != null) jumpKeyText.text = gameSettings.jumpKey.ToString();
        if (attackKeyText != null) attackKeyText.text = gameSettings.attackKey.ToString();
    }

    /// <summary>
    /// 绑定所有UI交互事件
    /// </summary>
    private void BindAllUIEvents()
    {
        Debug.Log("[SettingsUIManager] 开始绑定所有UI事件");

        // 显示设置事件
        if (resolutionDropdown != null)
            resolutionDropdown.onValueChanged.AddListener(OnResolutionChanged);
        if (fullScreenToggle != null)
            fullScreenToggle.onValueChanged.AddListener(OnFullScreenChanged);
        if (qualityDropdown != null)
            qualityDropdown.onValueChanged.AddListener(OnQualityChanged);

        // 音频设置事件
        if (masterVolumeSlider != null)
            masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
        if (bgmVolumeSlider != null)
            bgmVolumeSlider.onValueChanged.AddListener(OnBgmVolumeChanged);
        if (sfxVolumeSlider != null)
            sfxVolumeSlider.onValueChanged.AddListener(OnSfxVolumeChanged);

        // 控制设置事件（按键绑定）
        if (jumpKeyText != null)
            jumpKeyText.GetComponent<Button>()?.onClick.AddListener(() => StartListeningForKey("Jump"));
        if (attackKeyText != null)
            attackKeyText.GetComponent<Button>()?.onClick.AddListener(() => StartListeningForKey("Attack"));

        // 操作按钮事件
        if (saveButton != null)
            saveButton.onClick.AddListener(OnSaveSettings);
        if (resetButton != null)
            resetButton.onClick.AddListener(OnResetSettings);
        if (closeButton != null && settingsPanel != null)
            closeButton.onClick.AddListener(() =>
            {
                settingsPanel.SetActive(false);
                Debug.Log("[SettingsUIManager] 关闭设置面板");
            });

        // ========== 重点：退出按钮事件（单独绑定+详细日志） ==========
        if (quitButton != null)
        {
            // 先清空旧监听，避免重复绑定
            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(OnQuitButtonClick);
            //Debug.Log("[SettingsUIManager] quitButton 事件绑定成功！");
        }
        else
        {
            Debug.LogError("[SettingsUIManager] quitButton 为空，无法绑定事件！");
        }

        // 退出确认弹窗事件
        if (confirmQuitButton != null)
        {
            confirmQuitButton.onClick.RemoveAllListeners();
            confirmQuitButton.onClick.AddListener(OnConfirmQuit);
        }
        if (cancelQuitButton != null && quitConfirmPanel != null)
        {
            cancelQuitButton.onClick.RemoveAllListeners();
            cancelQuitButton.onClick.AddListener(() =>
            {
                quitConfirmPanel.SetActive(false);
                Debug.Log("[SettingsUIManager] 取消退出，隐藏确认弹窗");
            });
        }
    }

    #region 新增：退出按钮独立回调（便于调试）
    /// <summary>
    /// 退出按钮点击回调（单独抽离，日志更清晰）
    /// </summary>
    private void OnQuitButtonClick()
    {
        Debug.Log("[SettingsUIManager] ========== quitButton 被点击！==========");
        if (quitConfirmPanel != null)
        {
            quitConfirmPanel.SetActive(true);
            Debug.Log("[SettingsUIManager] 显示退出确认弹窗");
        }
        else
        {
            Debug.LogError("[SettingsUIManager] quitConfirmPanel 为空，无法显示弹窗！");
        }
    }
    #endregion

    #region UI事件回调
    /// <summary>
    /// 分辨率切换
    /// </summary>
    private void OnResolutionChanged(int index)
    {
        Resolution res = resolutions[index];
        gameSettings.screenWidth = res.width;
        gameSettings.screenHeight = res.height;
        gameSettings.ApplySettings();
    }

    /// <summary>
    /// 全屏模式切换
    /// </summary>
    private void OnFullScreenChanged(bool isOn)
    {
        gameSettings.isFullScreen = isOn;
        gameSettings.ApplySettings();
    }

    /// <summary>
    /// 画质等级切换
    /// </summary>
    private void OnQualityChanged(int index)
    {
        gameSettings.qualityLevel = index;
        gameSettings.ApplySettings();
    }

    /// <summary>
    /// 主音量调整
    /// </summary>
    private void OnMasterVolumeChanged(float value)
    {
        gameSettings.masterVolume = value;
        gameSettings.ApplySettings();
    }

    /// <summary>
    /// BGM音量调整
    /// </summary>
    private void OnBgmVolumeChanged(float value)
    {
        gameSettings.bgmVolume = value;
        gameSettings.ApplySettings();
    }

    /// <summary>
    /// 音效音量调整
    /// </summary>
    private void OnSfxVolumeChanged(float value)
    {
        gameSettings.sfxVolume = value;
        gameSettings.ApplySettings();
    }

    /// <summary>
    /// 保存设置
    /// </summary>
    private void OnSaveSettings()
    {
        gameSettings.SaveSettings();
        Debug.Log("[SettingsUIManager] 游戏设置已保存到本地！");
    }

    /// <summary>
    /// 重置为默认设置
    /// </summary>
    private void OnResetSettings()
    {
        gameSettings.ResetToDefault();
        InitUIVlaues(); // 刷新UI显示
        Debug.Log("[SettingsUIManager] 游戏设置已恢复默认！");
    }

    /// <summary>
    /// 确认退出游戏（真正的退出逻辑）
    /// </summary>
    private void OnConfirmQuit()
    {
        Debug.Log("[SettingsUIManager] 确认退出游戏！");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // 编辑器停止播放
#else
        Application.Quit(); // 打包后退出程序
#endif
    }
    #endregion

    #region 按键绑定逻辑
    /// <summary>
    /// 开始监听按键输入（用于自定义按键绑定）
    /// </summary>
    private void StartListeningForKey(string keyType)
    {
        isListeningForKey = true;
        currentEditingKey = keyType == "Jump" ? KeyCode.Space : KeyCode.Mouse0;

        // 提示用户按下新按键
        if (keyType == "Jump" && jumpKeyText != null)
        {
            jumpKeyText.text = "请按下按键...";
        }
        else if (keyType == "Attack" && attackKeyText != null)
        {
            attackKeyText.text = "请按下按键...";
        }
    }

    private void Update()
    {
        // 监听按键绑定输入
        if (isListeningForKey)
        {
            foreach (KeyCode key in Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKeyDown(key))
                {
                    // 保存新按键
                    if (currentEditingKey == KeyCode.Space) // 跳跃键
                    {
                        gameSettings.jumpKey = key;
                        if (jumpKeyText != null) jumpKeyText.text = key.ToString();
                    }
                    else if (currentEditingKey == KeyCode.Mouse0) // 攻击键
                    {
                        gameSettings.attackKey = key;
                        if (attackKeyText != null) attackKeyText.text = key.ToString();
                    }

                    isListeningForKey = false;
                    gameSettings.SaveSettings();
                    break;
                }
            }
        }

        // ESC键关闭设置面板/退出确认弹窗
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (quitConfirmPanel != null && quitConfirmPanel.activeSelf)
            {
                quitConfirmPanel.SetActive(false);
            }
            else if (settingsPanel != null && settingsPanel.activeSelf)
            {
                settingsPanel.SetActive(false);
            }
        }
    }
    #endregion


    public void OpenSettingsPanel() 
    {
        settingsPanel.SetActive(true);
    }

    /// <summary>
    /// 防止内存泄漏（可选）
    /// </summary>
    private void OnDestroy()
    {
        // 移除所有事件监听（避免重复绑定）
        if (resolutionDropdown != null) resolutionDropdown.onValueChanged.RemoveAllListeners();
        if (fullScreenToggle != null) fullScreenToggle.onValueChanged.RemoveAllListeners();
        if (qualityDropdown != null) qualityDropdown.onValueChanged.RemoveAllListeners();
        if (masterVolumeSlider != null) masterVolumeSlider.onValueChanged.RemoveAllListeners();
        if (bgmVolumeSlider != null) bgmVolumeSlider.onValueChanged.RemoveAllListeners();
        if (sfxVolumeSlider != null) sfxVolumeSlider.onValueChanged.RemoveAllListeners();

        if (saveButton != null) saveButton.onClick.RemoveAllListeners();
        if (resetButton != null) resetButton.onClick.RemoveAllListeners();
        if (closeButton != null) closeButton.onClick.RemoveAllListeners();
        if (quitButton != null) quitButton.onClick.RemoveAllListeners();
        if (confirmQuitButton != null) confirmQuitButton.onClick.RemoveAllListeners();
        if (cancelQuitButton != null) cancelQuitButton.onClick.RemoveAllListeners();
    }
}