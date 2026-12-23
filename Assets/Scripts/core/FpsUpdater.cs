using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FpsUpdater : MonoBehaviour
{
    public TMPro.TextMeshProUGUI m_TextMeshPro;


    private int count;
    private float deltaTime;


    private void Start()
    {
        m_TextMeshPro = gameObject.GetComponent<TMPro.TextMeshProUGUI>();

        Debug.Log("m_TextMeshPro : " + m_TextMeshPro);
    }

    void Update()
    {
        count++;
        deltaTime += Time.deltaTime;

        if (deltaTime >= 0.5f)
        {
            var fps = count / deltaTime;
            count = 0;
            deltaTime = 0;
            m_TextMeshPro.text = $"FPS: {Mathf.Ceil(fps)}";
        }
    }
}
