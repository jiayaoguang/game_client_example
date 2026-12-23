using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomPlayerManager : MonoBehaviour
{
    public static RoomPlayerManager instance { get; private set; }

    private readonly Dictionary<long, GameObject> playerMap = new();
    public Player mainPlayer;
    public GameObject otherPlayerPrefab;

    void Awake()
    {
        // 单例模式安全初始化
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            Debug.LogWarning("重复创建RoomPlayerManager，已销毁新实例");
            return;
        }
        instance = this;
        //DontDestroyOnLoad(gameObject); // 可选：跨场景保留

        // 预制体配置检查
        if (otherPlayerPrefab == null)
            Debug.LogError("OtherPlayerPrefab未配置！请在Inspector中设置");
    }

    // 统一玩家获取/创建方法
    private GameObject GetOrCreatePlayer(long playerId)
    {
        if (playerMap.TryGetValue(playerId, out var go) && go != null)
            return go;

        // 安全创建逻辑
        GameObject newGo = Instantiate(otherPlayerPrefab);
        playerMap[playerId] = newGo;

        // 组件初始化（带安全检查）

        EnsureComponent<RemotePlayer>(newGo);

        Debug.Log($"创建新玩家对象 ID: {playerId}");
        return newGo;
    }

    public GameObject GetPlayer(long playerId)
    {
        if (playerId == DataManager.instance.playerData.id) {
            return mainPlayer.gameObject;
        }


        playerMap.TryGetValue(playerId, out var go);
        return go;

    }


    private void EnsureComponent<T>(GameObject go) where T : Component
    {
        if (!go.GetComponent<T>())
        {
            Debug.Log($"添加缺失组件: {typeof(T).Name}");
            go.AddComponent<T>();
        }
    }


    // 位置更新接口
    public void UpdateNetPlayerPosi(long playerId, Vector3 posi)
    {
        try
        {
            if (posi.x > 0.001f && posi.x > 0.001f && posi.x > 0.001f) { 
               GameObject playerGo = GetOrCreatePlayer(playerId);
                if (playerGo != null) {

                    RemotePlayer otherPlayer = playerGo.GetComponent<RemotePlayer>();
                    if (otherPlayer != null) {
                        otherPlayer.UpdateTargetPos(posi);
                    }
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"位置更新失败 ID:{playerId} | Error:{e.Message}\n{e.StackTrace}");
        }
    }

    // 旋转更新接口
    public void UpdateNetPlayerRotation(long playerId, Quaternion rotation)
    {
        try
        {
            GameObject playerGo = GetOrCreatePlayer(playerId);
            if (playerGo != null)
            {

                RemotePlayer otherPlayer = playerGo.GetComponent<RemotePlayer>();
                if (otherPlayer != null)
                {
                    otherPlayer.UpdateTargetRot(rotation);
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"旋转更新失败 ID:{playerId} | Error:{e.Message}\n{e.StackTrace}");
        }
    }

    public void UpdatePlayerAnimState(long playerId, int stateNum , RoomPlayerFrameMsg frameMsg)
    {
        try
        {

            GameObject target = GetOrCreatePlayer(playerId);
            if (target == null) {
                return;
            }



            Animator targetAnimator = target.GetComponent<Animator>();

            if (targetAnimator == null) {
                return;
            }

            

            if (stateNum == AnimStateUtil.STATE_NUM_MOVE) {
                targetAnimator.SetFloat("InputH", frameMsg.inputH);
                targetAnimator.SetFloat("InputV", frameMsg.inputV);
            }

            else if (stateNum == AnimStateUtil.STATE_NUM_DODGE) 
            {
                targetAnimator.SetFloat("dodgeDir",0);
            }
            else if (stateNum == AnimStateUtil.STATE_NUM_DODGE_SHIFT)
            {
                targetAnimator.SetFloat("dodgeDir", 1);
            }


            string stateName = AnimStateUtil.GetStateName(stateNum);
            int layerIndex = 0; // 通常使用0，除非你有多个动画层
            AnimatorStateInfo animatorStateInfo = targetAnimator.GetCurrentAnimatorStateInfo(layerIndex);
            if (!animatorStateInfo.IsName(stateName)) {
                // 参数1：状态名；参数2：层索引（默认0）；参数3：归一化时间（0=从头播放）
                targetAnimator.Play(stateName, 0, 0f);
            }

            

        }
        catch (Exception e)
        {
            Debug.LogError($"旋转更新失败 ID:{playerId} | Error:{e.Message}\n{e.StackTrace}");
        }
    }


    // 玩家移除处理
    public void RemovePlayer(long playerId)
    {
        if (playerMap.Remove(playerId, out var go))
        {
            if (go != null) Destroy(go);
            Debug.Log($"移除玩家 ID:{playerId}");
        }
    }

    // 获取玩家对象（只读）
    public GameObject GetPlayerObject(long playerId)
    {
        playerMap.TryGetValue(playerId, out var go);
        return go;
    }

    // 清理所有玩家
    private void ClearAllPlayers()
    {
        foreach (var go in playerMap.Values)
        {
            Destroy(go);
            
        }

        playerMap.Clear();
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
        ClearAllPlayers();
        Debug.Log("RoomPlayerManager已销毁");
    }

    // 调试接口
    [ContextMenu("打印所有玩家")]
    private void LogAllPlayers()
    {
        Debug.Log("===== 当前玩家列表 =====");
        foreach (var kvp in playerMap)
        {
            Debug.Log($"ID:{kvp.Key} | 对象:{kvp.Value?.name ?? "已销毁"}");
        }
    }


    public long GetPlayerId(GameObject battleUnitGO) {


        foreach (var kvp in playerMap)
        {
            long otherId = kvp.Key;
            if (kvp.Value == battleUnitGO) { 
                return otherId;
            }
        }


        return -1L;

    }

}
