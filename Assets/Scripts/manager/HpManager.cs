using System.Collections.Generic;
using UnityEngine;

public class HpManager
{
    private Dictionary<GameObject, int> characterHpMap = new Dictionary<GameObject, int>();

    private static HpManager instance;
    public static HpManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new HpManager();
            }
            return instance;
        }
    }

    // 私有构造函数防止外部实例化
    private HpManager() { }

    // 获取血量
    public int GetHp(GameObject target)
    {
        if (characterHpMap.TryGetValue(target, out int hp))
        {
            return hp;
        }
        return 0; // 默认返回0（未注册的角色）
    }

    // 增加血量
    public void AddHp(GameObject target, int addHp)
    {
        if (characterHpMap.ContainsKey(target))
        {
            characterHpMap[target] += addHp;
        }
        else
        {
            // 如果角色未注册，可以选择抛出异常或忽略操作
            Debug.LogWarning($"Character {target.name} is not registered in HpManager!");
        }
    }

    // 减少血量
    public void SubHp(GameObject target, int damage)
    {
        if (characterHpMap.ContainsKey(target))
        {
            characterHpMap[target] = Mathf.Max(characterHpMap[target] - damage, 0); // 确保血量不低于0
        }
        else
        {
            Debug.LogWarning($"Character {target.name} is not registered in HpManager!");
        }
    }

    // 设置血量
    public void SetHp(GameObject target, int hp)
    {
        if (characterHpMap.ContainsKey(target))
        {
            characterHpMap[target] = hp;
        }
        else
        {
            characterHpMap.Add(target, hp); // 新增角色到字典
        }
    }

    // 注册角色（可选）
    public void RegisterCharacter(GameObject target, int initialHp)
    {
        if (!characterHpMap.ContainsKey(target))
        {
            characterHpMap.Add(target, initialHp);
        }
        else
        {
            Debug.LogWarning($"Character {target.name} is already registered!");
        }
    }

    // 注销角色（可选）
    public void UnregisterCharacter(GameObject target)
    {
        if (characterHpMap.ContainsKey(target))
        {
            characterHpMap.Remove(target);
        }
    }
}