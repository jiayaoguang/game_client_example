using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/**
 * 屏幕弹提示
 */
[ObsoleteAttribute]
public class ScreenPopup : MonoBehaviour
{
    public static ScreenPopup Instance; // 单例模式，方便全局调用

    public GameObject popupPanel;      // 提示框UI对象
    public TMPro.TextMeshProUGUI m_TextMeshPro;            // 文本组件
    public float displayTime = 2f;    // 显示时间（秒）


    private Queue<string> messageQueue = new Queue<string>();
    private bool isShowing = false;

    void Awake()
    {
        Instance = this;
        popupPanel.SetActive(false); // 初始隐藏
    }



    //IEnumerator DisplayPopup(string message)
    //{
    //    popupText.text = message;
    //    popupPanel.SetActive(true);

    //    yield return new WaitForSeconds(displayTime);

    //    popupPanel.SetActive(false);
    //}





    public static void Show(string message)
    {
        if (Instance != null)
        {
            Instance.messageQueue.Enqueue(message);
            if (!Instance.isShowing)
            {
                Instance.StartCoroutine(Instance.ProcessQueue());
            }
        }
    }

    IEnumerator ProcessQueue()
    {
        isShowing = true;
        while (messageQueue.Count > 0)
        {
            string message = messageQueue.Dequeue();
            m_TextMeshPro.text = message;
            popupPanel.SetActive(true);

            yield return new WaitForSeconds(displayTime);
            popupPanel.SetActive(false);
            yield return new WaitForSeconds(0.2f); // 间隔时间
        }
        isShowing = false;
    }

}