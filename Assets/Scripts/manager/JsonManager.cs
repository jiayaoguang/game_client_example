using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class JsonManager
{

    private static JsonManager instance = new JsonManager();

    private JsonManager() { }

    public static JsonManager Instance
    {
        get
        {
            //if (instance == null)
            //{
            //    instance = new JsonManager();
            //}
            return instance;
        }
    }


    public string Serialize(object obj)
    {
        return JsonConvert.SerializeObject(obj);
    }

    public T Deserialize<T>(string obj)
    {
        try
        {
            return JsonConvert.DeserializeObject<T>(obj);
        }
        catch (Exception e)
        {
            Debug.Log(" Deserialize exception  : " + obj + " type :" + typeof(T));
            throw e;
        }


    }



    public List<T> DeserializeList<T>(string text)
    {
        try
        {
            // 直接返回反序列化结果，修复语法错误
            return JsonConvert.DeserializeObject<List<T>>(text);
        }
        catch (Exception e)
        {
            // 优化日志：补充异常详情+JSON片段，便于问题排查
            string errorLog = $"Deserialize exception : JSON内容：{text.Substring(0, Mathf.Min(200, text.Length))}... | 目标类型：{typeof(List<T>)} | 错误信息：{e.Message}";
            Debug.LogError(errorLog);
            throw e; // 继续抛出异常，让上层调用者可捕获处理
        }
    }


}