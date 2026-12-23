using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

public abstract class TopCollisionDetector : MonoBehaviour
{
    public float topAngle = 45;


    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("-OnCollisionEnter----------------------------------");

        // 遍历所有碰撞接触点
        foreach (ContactPoint contact in collision.contacts)
        {
            Debug.Log("Vector3.Dot(contact.normal, Vector3.up) : "+ (Vector3.Dot(contact.normal, Vector3.up)));
            // 检查法线方向是否为“向上”（即立方体的顶部）
            if (Vector3.Dot(Vector3.up,contact.normal) < -0.8f) // 接近1表示完全向上
            {
                Debug.Log("Touched the top of: " + collision.gameObject.name);
                // 触发你的逻辑（如播放音效、加分等）

                OnCollisionTop(collision.gameObject);
                break; // 只需触发一次
            }
        }
    }
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("OnTriggerEnter ==================");
       
        // 方法 1：简单高度判断
        if (other.transform.position.y > transform.position.y)
        {
            OnCollisionTop(other.gameObject);
        }

    }


    protected abstract void OnCollisionTop(GameObject gameObject);

}


