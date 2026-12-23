using System.Xml.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal.Internal;

public abstract class BaseSkill {


    private float durationTime = 0f;
    public float DurationTime
    {
        get { return durationTime; }
    }

    //技能释放者
    protected GameObject originObject;

    public BaseSkill( float durationTime):this(null,durationTime)
    {
        
    }

    public BaseSkill(GameObject originObject, float durationTime)
    {
        this.durationTime = durationTime;
        this.originObject = originObject;
    }


    public abstract void Start();

    public void Update(float deltaTime) {
        if (durationTime > 0) 
        { 
            durationTime-=deltaTime;
            UpdateSkill(deltaTime);
        }

    }


    protected abstract void UpdateSkill(float deltaTime);


    public abstract void Stop();
}