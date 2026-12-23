using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "GameSettings", menuName = "Game/Game Settings")]
public class GameSettings : ScriptableObject
{
    [Header("显示设置")]
    public int screenWidth = 1920;
    public int screenHeight = 1080;
    public bool isFullScreen = true;
    public int qualityLevel = 2; // 0=低,1=中,2=高

    [Header("音频设置")]
    [Range(0, 1)] public float masterVolume = 1f;
    [Range(0, 1)] public float bgmVolume = 1f;
    [Range(0, 1)] public float sfxVolume = 1f;

    [Header("控制设置")]
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode attackKey = KeyCode.Mouse0;

    [Header("音频混合器（可选）")]
    public AudioMixer audioMixer; // 绑定项目的AudioMixer

    // 保存设置到本地
    public void SaveSettings()
    {

        PlayerPrefs.SetInt("ScreenWidth", screenWidth);
        PlayerPrefs.SetInt("ScreenHeight", screenHeight);
        PlayerPrefs.SetInt("IsFullScreen", isFullScreen ? 1 : 0);
        PlayerPrefs.SetInt("QualityLevel", qualityLevel);
        PlayerPrefs.SetFloat("MasterVolume", masterVolume);
        PlayerPrefs.SetFloat("BgmVolume", bgmVolume);
        PlayerPrefs.SetFloat("SfxVolume", sfxVolume);
        PlayerPrefs.SetString("JumpKey", jumpKey.ToString());
        PlayerPrefs.SetString("AttackKey", attackKey.ToString());
        PlayerPrefs.Save();
    }

    // 加载本地设置
    public void LoadSettings()
    {
        screenWidth = PlayerPrefs.GetInt("ScreenWidth", 1920);
        screenHeight = PlayerPrefs.GetInt("ScreenHeight", 1080);
        isFullScreen = PlayerPrefs.GetInt("IsFullScreen", 1) == 1;
        qualityLevel = PlayerPrefs.GetInt("QualityLevel", 2);
        masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        bgmVolume = PlayerPrefs.GetFloat("BgmVolume", 1f);
        sfxVolume = PlayerPrefs.GetFloat("SfxVolume", 1f);

        // 按键绑定加载（容错处理）
        try
        {
            jumpKey = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("JumpKey", "Space"));
            attackKey = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("AttackKey", "Mouse0"));
        }
        catch
        {
            jumpKey = KeyCode.Space;
            attackKey = KeyCode.Mouse0;
        }

        ApplySettings();
    }

    // 应用设置到游戏
    public void ApplySettings()
    {
        // 显示设置
        Screen.SetResolution(screenWidth, screenHeight, isFullScreen);
        QualitySettings.SetQualityLevel(qualityLevel);

        // 音频设置（AudioMixer音量转换：0~1 → -80~0dB）
        if (audioMixer != null)
        {
            audioMixer.SetFloat("MasterVolume", Mathf.Lerp(-80f, 0f, masterVolume));
            audioMixer.SetFloat("BgmVolume", Mathf.Lerp(-80f, 0f, bgmVolume));
            audioMixer.SetFloat("SfxVolume", Mathf.Lerp(-80f, 0f, sfxVolume));
        }
    }

    // 重置为默认设置
    public void ResetToDefault()
    {
        screenWidth = 1920;
        screenHeight = 1080;
        isFullScreen = true;
        qualityLevel = 2;
        masterVolume = 1f;
        bgmVolume = 1f;
        sfxVolume = 1f;
        jumpKey = KeyCode.Space;
        attackKey = KeyCode.Mouse0;

        ApplySettings();
        SaveSettings();
    }
}