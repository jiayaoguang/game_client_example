using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
/**
 * 闪避按钮
 */
public class JumpButton : MonoBehaviour
{

     private Button btn ;

    void Start()
    {
        Player player = MainPlayerHolder.Instance.player;

        btn = gameObject.GetComponent<Button>();
        // 按下
        AddEvent(btn.gameObject, EventTriggerType.PointerDown, (data) =>
        {
            //Debug.Log("按下");
            player.UseJump();
        });

        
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