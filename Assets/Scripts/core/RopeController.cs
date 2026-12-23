using UnityEngine;

public class RopeController : MonoBehaviour
{
    public GameObject ropeSegmentPrefab; // 绳子分段预制体
    public int segmentCount = 10;
    public float segmentDistance = 0.5f;

    private GameObject[] segments;
    private HingeJoint[] joints;

    void Start()
    {
        segments = new GameObject[segmentCount];
        joints = new HingeJoint[segmentCount - 1];

        // 创建绳子分段
        for (int i = 0; i < segmentCount; i++)
        {
            segments[i] = Instantiate(ropeSegmentPrefab, transform.position + Vector3.down * i * segmentDistance, Quaternion.identity);
            segments[i].GetComponent<Rigidbody>().isKinematic = (i == 0); // 固定第一段


        }

        // 添加关节
        for (int i = 0; i < segmentCount - 1; i++)
        {
            joints[i] = segments[i].AddComponent<HingeJoint>();
            joints[i].connectedBody = segments[i + 1].GetComponent<Rigidbody>();
            joints[i].anchor = Vector3.zero;

            // 配置弹簧参数
            JointSpring spring = new JointSpring();
            spring.spring = 500f;
            spring.damper = 50f;
            joints[i].spring = spring;
        }
    }
}