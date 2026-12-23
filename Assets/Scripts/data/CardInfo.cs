using Config;
using System;

/// <summary>
/// 卡牌数据模型（联网同步核心，与UI解耦）
/// </summary>
[Serializable]
public class CardInfo
{
    public int cardId;          // 卡牌唯一ID（联网同步用）
    public int cardSn;          // 卡牌sn（配置表sn）
    public string cardName;     // 卡牌名称
    public int cost;            // 消耗能量
    public int attack;          // 攻击力
    public int hp;              // 血量/耐久
    public string desc;         // 卡牌描述
    public string spritePath;   // 卡牌图片路径（Resources/Addressables）
    public int ownerId;         // 卡牌所属玩家ID（PVP区分敌我）

    public ConfCard confCard;

}