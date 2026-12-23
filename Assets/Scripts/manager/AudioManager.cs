using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    // 单例实例（全局唯一）
    public static AudioManager Instance;

    [Header("音频混合器")]
    public AudioMixer audioMixer;

    private void Awake()
    {
        // 核心：保证全局唯一，切场景不销毁
        if (Instance == null)
        {
            Instance = this;
            // 标记物体切场景不销毁
            DontDestroyOnLoad(gameObject);
            Debug.Log("AudioManager 已设为全局不销毁");
        }
        else
        {
            // 如果已有实例，销毁重复的物体
            Destroy(gameObject);
        }
    }

    // 设置主音量（AudioMixer参数为0~1转换为-80~0dB）
    public void SetMasterVolume(float volume)
    {
        float db = Mathf.Lerp(-80f, 0f, volume);
        audioMixer.SetFloat("MasterVolume", db);
    }

    public void SetBgmVolume(float volume)
    {
        float db = Mathf.Lerp(-80f, 0f, volume);
        audioMixer.SetFloat("BgmVolume", db);
    }

    public void SetSfxVolume(float volume)
    {
        float db = Mathf.Lerp(-80f, 0f, volume);
        audioMixer.SetFloat("SfxVolume", db);
    }
}