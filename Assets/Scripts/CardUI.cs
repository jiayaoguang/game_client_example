using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

/// <summary>
/// 单张卡牌UI组件（手牌/战场通用，精简版）
/// </summary>
public class CardUI : MonoBehaviour
{
    [Header("卡牌基础UI组件")]
    public Image cardBg;               // 卡牌背景
    public Image cardIcon;             // 卡牌图标
    public TMP_Text cardNameText;      // 卡牌名称
    public TMP_Text costText;          // 能量消耗
    public TMP_Text attackText;        // 攻击力
    public TMP_Text hpText;            // 血量
    public Button cardButton;          // 点击按钮

    // 卡牌数据与事件
    private CardInfo cardData;
    public CardInfo CardData => cardData;
    public Action<CardUI> OnCardClick;

    // 卡牌状态
    private bool isBattleCard = false; // 是否为战场卡牌

    void Awake()
    {
        // 绑定按钮点击事件
        if (cardButton != null)
        {
            cardButton.onClick.AddListener(OnClick);
        }

    }

    /// <summary>
    /// 初始化卡牌UI
    /// </summary>
    public void InitCard(CardInfo data)
    {


        cardData = data;
        // 赋值卡牌信息
        cardNameText.text = data.cardName;
        costText.text = data.cost.ToString();
        attackText.text = data.attack.ToString();
        hpText.text = data.hp.ToString();
        // 加载卡牌图标（Resources示例，可替换为Addressables）
        LoadSprite();
        // 初始化为手牌状态
        isBattleCard = false;
    }


    public void LoadSprite() {
        if (!string.IsNullOrEmpty(cardData.spritePath))
        {

            Debug.Log("Resources.Load : " + cardData.spritePath);
            Sprite icon = Resources.Load<Sprite>(cardData.spritePath);
            //if (icon != null) cardIcon.sprite = icon;
            if (icon != null)
            {
                this.GetComponent<Image>().sprite = icon;

            }
            else
            {
                Debug.Log("Resources.Load : " + cardData.spritePath + " data is null");
            }
        }
    }


    /// <summary>
    /// 设置卡牌是否可交互
    /// </summary>
    public void SetInteractable(bool interactable)
    {
        if (cardButton != null)
        {
            cardButton.interactable = interactable;
            cardBg.color = interactable ? Color.white : new Color(0.7f, 0.7f, 0.7f); // 灰度效果
        }
    }

    /// <summary>
    /// 设置为战场卡牌状态
    /// </summary>
    public void SetBattleCardState()
    {

        cardButton.GetComponentInChildren<TMP_Text>().text = "攻击";

        isBattleCard = true;
        SetInteractable(true); // 战场卡牌始终可交互（释放技能/攻击）
    }

    /// <summary>
    /// 卡牌内部点击事件
    /// </summary>
    private void OnClick()
    {
        OnCardClick?.Invoke(this);
        // 战场卡牌额外逻辑（释放技能/攻击，可对接战斗管理器）
        if (isBattleCard)
        {
            //BattleManager.Instance?.UseCardSkill(cardData.cardId);
        }
    }

    private void OnDestroy()
    {
        OnCardClick = null;
    }
}