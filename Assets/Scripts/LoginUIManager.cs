using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

/// <summary>
/// 登录界面管理器（TMP全组件适配）
/// </summary>
public class LoginUIManager : MonoBehaviour
{
    [Header("核心组件引用")]
    public TMP_InputField accountInput;    // 账号输入框
    public TMP_InputField passwordInput;    // 密码输入框
    public Button loginBtn;             // 登录按钮
    //public Button pwdToggleBtn;         // 密码显隐按钮
    //public Image pwdToggleIcon;             // 密码显隐图标
    //public TextMeshProUGUI tipText;         // 提示文本

    [Header("资源配置")]
    public Sprite eyeOpenSprite;            // 眼睛打开（显示密码）
    public Sprite eyeCloseSprite;           // 眼睛关闭（隐藏密码）
    public Color inputNormalColor;          // 输入框正常背景色
    public Color inputFocusColor;           // 输入框聚焦背景色
    public Color tipErrorColor = Color.red; // 错误提示色
    public Color tipSuccessColor = Color.green;// 成功提示色

    [Header("辅助按钮（可选）")]
    //public Button registerBtn;          // 注册按钮
    //public Button forgetPwdBtn;         // 忘记密码按钮
    //public Button guestLoginBtn;        // 游客登录按钮

    // 私有状态
    private bool isPwdShow = false;         // 密码是否显示
    //private bool isLogining = false;        // 是否正在登录（防重复点击）

    public static LoginUIManager instance;

    void Start()
    {
        // 初始化组件状态
        InitUI();
        // 绑定所有事件
        BindEvents();

        instance = this;

    }






    /// <summary>
    /// 初始化UI状态
    /// </summary>
    private void InitUI()
    {
        // 清空输入框和提示
        accountInput.text = "";
        passwordInput.text = "";
        //tipText.text = "";
        // 密码默认隐藏，图标设为闭眼
        passwordInput.contentType = TMP_InputField.ContentType.Password;
        //pwdToggleIcon.sprite = eyeCloseSprite;
        // 初始化输入框背景色
        //SetInputBgColor(accountInput, inputNormalColor);
        //SetInputBgColor(passwordInput, inputNormalColor);

        // 初始化登录按钮为可用状态
        loginBtn.interactable = true;
    }

    /// <summary>
    /// 绑定所有UI事件
    /// </summary>
    private void BindEvents()
    {
        // 输入框聚焦/失焦事件
        //accountInput.onSelect.AddListener((_) => SetInputBgColor(accountInput, inputFocusColor));
        //accountInput.onDeselect.AddListener((_) => SetInputBgColor(accountInput, inputNormalColor));
        //passwordInput.onSelect.AddListener((_) => SetInputBgColor(passwordInput, inputFocusColor));
        //passwordInput.onDeselect.AddListener((_) => SetInputBgColor(passwordInput, inputNormalColor));

        // 密码显隐切换事件
        //pwdToggleBtn.onClick.AddListener(TogglePasswordShow);

        // 核心按钮事件
        loginBtn.onClick.AddListener(OnLoginClick);

        // 辅助按钮事件（预留接口，可自行实现）
        //if (registerBtn != null) registerBtn.onClick.AddListener(OnRegisterClick);
        //if (forgetPwdBtn != null) forgetPwdBtn.onClick.AddListener(OnForgetPwdClick);
        //if (guestLoginBtn != null) guestLoginBtn.onClick.AddListener(OnGuestLoginClick);
    }

    /// <summary>
    /// 设置输入框背景色
    /// </summary>
    private void SetInputBgColor(TMP_InputField input, Color color)
    {
        Image bgImg = input.GetComponent<Image>();
        if (bgImg != null) bgImg.color = color;
    }

    /// <summary>
    /// 密码显隐切换核心逻辑
    /// </summary>
    private void TogglePasswordShow()
    {
        isPwdShow = !isPwdShow;
        // 切换输入框类型（密码/普通文本）
        passwordInput.contentType = isPwdShow
            ? TMP_InputField.ContentType.Standard
            : TMP_InputField.ContentType.Password;
        // 切换图标
        //pwdToggleIcon.sprite = isPwdShow ? eyeOpenSprite : eyeCloseSprite;
        // 刷新输入框显示（避免切换后文字消失）
        passwordInput.ForceLabelUpdate();
    }

    /// <summary>
    /// 登录按钮点击事件（核心：输入验证+登录逻辑）
    /// </summary>
    private void OnLoginClick()
    {
        // 防重复点击（双重保障：状态位+按钮禁用）
        if ( !loginBtn.interactable) return;

        // 1. 输入框非空验证
        string account = accountInput.text.Trim();
        string password = passwordInput.text.Trim();
        if (string.IsNullOrEmpty(account))
        {
            ShowTip("请输入账号！", false);
            return;
        }
        if (string.IsNullOrEmpty(password))
        {
            ShowTip("请输入密码！", false);
            return;
        }

        // 2. 可选：账号/密码格式验证（如账号为手机号、密码长度≥6）
        //if (account.Length != 11) // 示例：手机号验证
        //{
        //    ShowTip("请输入正确的11位手机号！", false);
        //    return;
        //}
        if (password.Length < 3)
        {
            ShowTip("密码长度不能少于3位！", false);
            return;
        }

        if (password.Length > 10)
        {
            ShowTip("密码长度不能多于10位！", false);
            return;
        }

        // 3. 执行登录逻辑：禁用按钮+标记登录中
        //isLogining = true;
        loginBtn.interactable = false; // 禁用按钮，1秒内不可点击
        ShowTip("正在登录...", true);

        // 延迟1秒恢复按钮可用状态（无论登录成功/失败，都恢复）
        CancelInvoke(nameof(RecoverLoginBtn)); // 取消原有延时，避免重复调用
        Invoke(nameof(RecoverLoginBtn), 1f);

        SendLoginRequest();
    }

    /// <summary>
    /// 恢复登录按钮可用状态（延迟1秒执行）
    /// </summary>
    private void RecoverLoginBtn()
    {
        loginBtn.interactable = true;
        //// 仅在登录失败时重置isLogining（成功则保留状态，避免重复操作）
        //if (isLogining)
        //{
        //    isLogining = false;
        //}
    }

    private void SendLoginRequest()
    {
        string name = accountInput.text;
        string password = passwordInput.text;

        CSLoginMsg loginRequestMsg = new CSLoginMsg();
        loginRequestMsg.name = name;
        loginRequestMsg.password = password;

        NetManager.Instance.netClient.Send(loginRequestMsg);
        Debug.Log("发送登录请求");
    }

    /// <summary>
    /// 显示提示文本
    /// </summary>
    /// <param name="tip">提示内容</param>
    /// <param name="isNeutral">是否为中性提示（true：黑色，false：错误红，成功绿单独设置）</param>
    private void ShowTip(string tip, bool isNeutral)
    {
        //tipText.text = tip;
        //if (isNeutral)
        //{
        //    tipText.color = Color.black;
        //}
        //else
        //{
        //    tipText.color = tipErrorColor;
        //}
        //// 3秒后自动清空提示（可选）
        //CancelInvoke(nameof(ClearTip));
        //Invoke(nameof(ClearTip), 3f);

        TipManager.instance.AddTips(tip);
    }

    /// <summary>
    /// 登录失败回调（外部调用，比如网络返回失败）
    /// </summary>
    public void OnLoginFail()
    {
        //isLogining = false;
        loginBtn.interactable = true; // 立即恢复按钮（可选：也可等1秒自动恢复）
        ShowTip("登录失败，请检查账号密码！", false);
    }

    /// <summary>
    /// 登录成功回调（外部调用）
    /// </summary>
    public void OnLoginSuccess()
    {
        //isLogining = false;
        ShowTip("登录成功，正在进入游戏...", true);
        JumpToGameScene();
    }

    #region 场景跳转（结合之前的需求，直接复用）
    /// <summary>
    /// 跳转到游戏主场景
    /// </summary>
    public void JumpToGameScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("LobbyScene");
        // 大场景推荐异步加载：SceneManager.LoadSceneAsync("GameScene");
    }
    #endregion

    #region 辅助按钮点击事件（预留接口，自行实现）
    private void OnForgetPwdClick()
    {
        ShowTip("跳转到找回密码界面...", true);
        // 实现找回密码逻辑
    }

    private void OnGuestLoginClick()
    {
        ShowTip("游客登录中...", true);
        Invoke(nameof(JumpToGameScene), 1f);
        // 实现游客登录逻辑
    }
    #endregion

    /// <summary>
    /// 销毁时取消所有延时调用
    /// </summary>
    private void OnDestroy()
    {
        CancelInvoke();
    }
}