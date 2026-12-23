using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public List<GameObject> prefabs; // 预制体列表
    public float spawnInterval = 2.0f; // 生成间隔时间
    public Vector3 spawnOffset = new Vector3(0,2,0); // 生成位置的偏移量

    void Start()
    {
        // 开始生成物体的协程
        StartCoroutine(SpawnRandomPrefab());
    }

    IEnumerator SpawnRandomPrefab()
    {
        while (true)
        {
            // 等待指定的间隔时间
            yield return new WaitForSeconds(spawnInterval);

            // 确保预制体列表不为空
            if (prefabs.Count > 0)
            {
                // 随机选择一个预制体
                int randomIndex = Random.Range(0, prefabs.Count);
                GameObject prefabToSpawn = prefabs[randomIndex];

                // 计算生成位置：脚本物体的位置 + 偏移量
                Vector3 spawnPosition = transform.position + spawnOffset;

                // 生成物体
                Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
            }
            else
            {
                Debug.LogWarning("No prefabs in the list to spawn!");
            }
        }
    }
}
