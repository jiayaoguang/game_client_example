using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillManager : MonoBehaviour
{

    private static SkillManager instance;
    public static SkillManager Instance
    {
        get
        {
            return instance;
        }
    }


    void Awake()
    {
        instance = this;

    }


    private List<BaseSkill> skills = new List<BaseSkill>();

    public void UseSkill(BaseSkill skill) {

        skills.Add(skill);
        skill.Start();
    }

    void Start()
    {
        
    }

    void Update()
    {

        // 逆序遍历可以安全删除
        for (int i = skills.Count - 1; i >= 0; i--)
        {


            try
            {
                BaseSkill skill = skills[i];
                if (skill.DurationTime <= 0) // 删除偶数
                {
                    // TODO 删除优化，之后改为定时批量删除
                    skills.RemoveAt(i);
                    skill.Stop();
                }
                else
                {
                    skill.Update(Time.deltaTime);
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }

        }

    }
}
