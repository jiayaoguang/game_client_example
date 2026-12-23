using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AttackButton : MonoBehaviour
{

     private Button btn ;
    // 是否正在按住
    private bool isHolding = false;

    void Start()
    {
        Player player = MainPlayerHolder.Instance.player;

        btn = gameObject.GetComponent<Button>();
        // 按下
        AddEvent(btn.gameObject, EventTriggerType.PointerDown, (data) =>
        {
            isHolding = true;
            //Debug.Log("按下");
            player.ResetAttackChargeTime();
        });

        // 松开（包括滑出按钮松开）
        AddEvent(btn.gameObject, EventTriggerType.PointerUp, (data) =>
        {
            isHolding = false;
            //Debug.Log("松开");
            player.UseAttack();
        });

        // 滑出取消按住
        AddEvent(btn.gameObject, EventTriggerType.PointerExit, (data) =>
        {
            isHolding = false;
            player.UseAttack();
        });
    }

    void Update()
    {
        if (isHolding)
        {
            // 按住每帧执行
            Debug.Log("正在按住不放");
            MainPlayerHolder.Instance.player.AddAttackChargeTime(Time.deltaTime);
            if (MainPlayerHolder.Instance.player.AttackChargeEnough())
            {
                MainPlayerHolder.Instance.player.UseHeavyAttackStart();
            }
        }
    }

    // 通用添加事件方法
    void AddEvent(GameObject go, EventTriggerType type, System.Action<BaseEventData> action)
    {
        EventTrigger trigger = go.GetComponent<EventTrigger>();
        if (trigger == null) trigger = go.AddComponent<EventTrigger>();

        var entry = new EventTrigger.Entry();
        entry.eventID = type;
        entry.callback.AddListener((data) => action(data));
        trigger.triggers.Add(entry);
    }




}