using Config;
using System;

/// <summary>
/// 卡牌数据模型（联网同步核心，与UI解耦）
/// </summary>
[Serializable]
public class CardInfoMsg
{
    public int id;          // 卡牌唯一ID（联网同步用）
    public int sn;          // 卡牌sn（配置表sn）
    public int hp;


}