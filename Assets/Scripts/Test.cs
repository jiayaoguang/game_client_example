using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.HableCurve;

public class Test : MonoBehaviour
{

    public float Radius = 6;          //外半径  
    public float innerRadius = 1;     //内半径
    public float angleDegree = 120;   //扇形或扇面的角度
    public int Segments = 60;         //分割数  

    private Material heavyAttackMaterial;
    void Start()
    {
       

        heavyAttackMaterial = Resources.Load<Material>("Materials/borderLightMaterial");

        
    }



    public float moveSpeed = 5f; // 移动速度

    void Update()
    {
        // 获取WASD输入
        float horizontalInput = Input.GetAxis("Horizontal"); // A/D或左右箭头键
        float verticalInput = Input.GetAxis("Vertical");     // W/S或上下箭头键

        // 计算移动方向
        Vector3 movement = new Vector3(horizontalInput, 0f, verticalInput) * moveSpeed * Time.deltaTime;

        // 应用移动
        transform.Translate(movement);


        if (Input.GetKeyDown(KeyCode.J)) {
            ChangeRedBorder();
        }

    }


    protected virtual void ChangeRedBorder()
    {
        Material newMaterial = heavyAttackMaterial;

        // 获取SkinnedMeshRenderer组件
        SkinnedMeshRenderer skinnedMeshRenderer = GetComponentInChildren<SkinnedMeshRenderer>();

        if (skinnedMeshRenderer != null && newMaterial != null)
        {
            // 假设需要修改第2个子网格（索引1）
            int subMeshIndex = 2;

            // 确保材质数组长度足够
            if (skinnedMeshRenderer.materials.Length > subMeshIndex)
            {
                // 创建材质实例（避免影响其他对象）
                Material newMaterialInstance = new Material(newMaterial);

                // 复制当前材质数组
                Material[] materials = new Material[skinnedMeshRenderer.materials.Length];
                for (int i = 0; i < skinnedMeshRenderer.materials.Length; i++)
                {
                    materials[i] = skinnedMeshRenderer.materials[i];
                }

                // 修改指定子网格的材质
                materials[subMeshIndex] = newMaterialInstance;

                // 赋值回SkinnedMeshRenderer
                skinnedMeshRenderer.materials = materials;

                // 验证修改
                Debug.Log($"第{subMeshIndex + 1}个子网格的材质名称: " + skinnedMeshRenderer.materials[subMeshIndex].name);
            }
            else
            {
                Debug.LogWarning("材质槽数量不足！");
            }
        }
        else
        {
            Debug.LogError("SkinnedMeshRenderer或材质未赋值！");
        }
    }



    Mesh CreateMesh(float radius, float innerradius, float angledegree, int segments)
    {
        //vertices(顶点):
        int vertices_count = segments * 2 + 2;              //因为vertices(顶点)的个数与triangles（索引三角形顶点数）必须匹配
        Vector3[] vertices = new Vector3[vertices_count];
        float angleRad = Mathf.Deg2Rad * angledegree;
        float angleCur = angleRad;
        float angledelta = angleRad / segments;
        for (int i = 0; i < vertices_count; i += 2)
        {
            float cosA = Mathf.Cos(angleCur);
            float sinA = Mathf.Sin(angleCur);

            vertices[i] = new Vector3(radius * cosA, 0, radius * sinA);
            vertices[i + 1] = new Vector3(innerradius * cosA, 0, innerradius * sinA);
            angleCur -= angledelta;
        }

        //triangles:
        int triangle_count = segments * 6;
        int[] triangles = new int[triangle_count];
        for (int i = 0, vi = 0; i < triangle_count; i += 6, vi += 2)
        {
            triangles[i] = vi;
            triangles[i + 1] = vi + 3;
            triangles[i + 2] = vi + 1;
            triangles[i + 3] = vi + 2;
            triangles[i + 4] = vi + 3;
            triangles[i + 5] = vi;
        }

        //uv:
        Vector2[] uvs = new Vector2[vertices_count];
        for (int i = 0; i < vertices_count; i++)
        {
            uvs[i] = new Vector2(vertices[i].x / radius / 2 + 0.5f, vertices[i].z / radius / 2 + 0.5f);
        }

        //负载属性与mesh
        Mesh mesh = new Mesh();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        return mesh;
    }

}
