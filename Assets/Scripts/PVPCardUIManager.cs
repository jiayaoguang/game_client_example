//using Config;
//using System;
//using System.Collections;
//using System.Collections.Generic;
//using TMPro;
//using UnityEngine;
//using UnityEngine.SceneManagement;
//using UnityEngine.UI;

///// <summary>
///// PVP卡牌对战UI管理器（对外暴露AddHandCard核心接口，手牌可点击移动到战场）
///// 已移除PVP状态控制、资源配置段，精简核心逻辑
///// </summary>
//public class PVPCardUIManager : MonoBehaviour
//{


//    [Header("核心容器与UI引用")]
//    public Transform selfHandCardRoot;      // 我方手牌容器（HorizontalLayoutGroup+ScrollRect）
//    public Transform selfBattleFieldRoot;   // 我方战场容器（GridLayoutGroup）
//    public TMP_Text energyText;             // 我方能量显示
//    public GameObject cardPrefab;           // 卡牌预制体（仅保留必要引用，非配置段）

//    public TMP_Text hpText;             // 我方hp显示

//    public TMP_Text selfNameText;             // 我方名字显示



//    public GameObject cardBgPrefab;         // 卡牌背面预制体


//    public Transform enemyHandCardRoot;      // 敌人手牌容器（HorizontalLayoutGroup+ScrollRect）
//    public Transform enemyBattleFieldRoot;   // 敌人战场容器（GridLayoutGroup）
//    public TMP_Text enemyEnergyText;         // 敌人能量显示
//    public TMP_Text enemyHpText;             // 敌人hp显示

//    public TMP_Text enemyNameText;           // 敌人名字显示


//    public TMP_Text roundNoticeText;



//    // 内部硬编码参数（替代原资源配置/PVP状态控制，可根据需求自行修改）
//    private int maxBattleCardCount = 20;     // 战场最大卡牌数量

//    private bool isInteractable = true;     // 全局卡牌交互开关（由外部接口控制）

//    // 私有状态
//    private List<CardUI> handCardList = new List<CardUI>();
//    private List<CardUI> battleCardList = new List<CardUI>();
//    private CardUI selectedBattleCard;      //选中的战斗区域卡牌


//    private List<CardUI> enemyHandCardList = new List<CardUI>();
//    private List<CardUI> enemyBattleCardList = new List<CardUI>();


//    // 单例：对外全局访问
//    public static PVPCardUIManager Instance;

//    public RoomPlayerInfo selfRoomPlayerInfo = new RoomPlayerInfo();

//    public RoomPlayerInfo enemyRoomPlayerInfo = new RoomPlayerInfo();


//    private long roundPlayerId = 0;


//    void Awake()
//    {

//        InitRoomPlayerInfo();

//        Instance = this;
//        UpdateHpUI();
//        UpdateEnergyUI(); // 初始化能量显示

//        UpdateEnemyHpUI();
//        UpdateEnemyEnergyUI();

//        selfNameText.text = DataManager.instance.GetPlayerData().username;

//        enemyNameText.text = GetEnemyName();

//        SwitchRound(DataManager.instance.roomMsg.roundPlayerId);

//    }


//    private void InitRoomPlayerInfo() {


//        SCEnterRoomMsg roomMsg = DataManager.instance.roomMsg;


//        RoomPlayerMsg selfRoomPlayerMsg = null;
//        RoomPlayerMsg enemyRoomPlayerMsg = null;

//        if (roomMsg.playerAMsg.playerId == DataManager.instance.GetPlayerData().id)
//        {

//            selfRoomPlayerMsg = roomMsg.playerAMsg;
//            enemyRoomPlayerMsg = roomMsg.playerBMsg;

//        }
//        else {

//            selfRoomPlayerMsg = roomMsg.playerBMsg;
//            enemyRoomPlayerMsg = roomMsg.playerAMsg;

//        }


//        selfRoomPlayerInfo.id = selfRoomPlayerMsg.playerId;
//        selfRoomPlayerInfo.hp = selfRoomPlayerMsg.hp;
//        selfRoomPlayerInfo.energy = selfRoomPlayerMsg.energy;


//        enemyRoomPlayerInfo.id = enemyRoomPlayerMsg.playerId;
//        enemyRoomPlayerInfo.hp = enemyRoomPlayerMsg.hp;
//        enemyRoomPlayerInfo.energy = enemyRoomPlayerMsg.energy;

//    }



//    public string GetEnemyName() {
//        if (DataManager.instance.GetPlayerData().id == DataManager.instance.roomMsg.playerAMsg.playerId)
//        {
//            return DataManager.instance.roomMsg.playerBMsg.name;
//        }
//        else {
//            return DataManager.instance.roomMsg.playerAMsg.name;
//        }

//    }


//    #region 对外暴露核心接口（核心：AddHandCard + 状态控制）
//    /// <summary>
//    /// 对外核心接口：添加手牌到我方手牌区
//    /// </summary>
//    /// <param name="cardData">卡牌数据（联网同步后传入）</param>
//    /// <returns>创建的卡牌UI对象</returns>
//    public CardUI AddHandCard(CardInfo cardData)
//    {
//        // 校验：仅添加我方卡牌
//        if (cardData == null)
//        {
//            Debug.LogError("卡牌数据为空，添加失败！");
//            return null;
//        }

//        // 1. 实例化卡牌预制体
//        GameObject cardObj = Instantiate(cardPrefab, selfHandCardRoot);
//        CardUI cardUI = cardObj.GetComponent<CardUI>();
//        if (cardUI == null) cardUI = cardObj.AddComponent<CardUI>();

//        // 2. 初始化卡牌+绑定点击事件
//        cardUI.InitCard(cardData);
//        cardUI.OnCardClick += OnHandCardClick;
//        // 3. 添加到手牌列表+设置交互状态
//        handCardList.Add(cardUI);


//        Debug.Log($"添加手牌成功：{cardData.cardName}，当前手牌数：{handCardList.Count}");
//        return cardUI;
//    }



//    /**
//     * 添加敌人手牌
//     */
//    public CardUI AddEnemyHandCard(CardInfo cardData)
//    {
//        // 校验：仅添加我方卡牌
//        if (cardData == null)
//        {
//            Debug.LogError("卡牌数据为空，添加失败！");
//            return null;
//        }

//        // 1. 实例化卡牌预制体
//        GameObject cardObj = Instantiate(cardBgPrefab, enemyHandCardRoot);
//        CardUI cardUI = cardObj.GetComponent<CardUI>();
//        if (cardUI == null) cardUI = cardObj.AddComponent<CardUI>();

//        // 2. 初始化卡牌+绑定点击事件
//        cardUI.InitCard(cardData);
//        //cardUI.OnCardClick += OnHandCardClick;
//        // 3. 添加到手牌列表+设置交互状态
//        enemyHandCardList.Add(cardUI);


//        Debug.Log($"添加敌人手牌成功：{cardData.cardName}，当前手牌数：{enemyHandCardList.Count}");
//        return cardUI;
//    }




//    /// <summary>
//    /// 对外接口：切换回合（控制卡牌可操作状态）
//    /// </summary>
//    /// <param name="isMyTurn">是否我方回合</param>
//    public void SwitchRound(long roundPlayerId)
//    {

//        this.roundPlayerId = roundPlayerId;


//        // 批量更新所有手牌交互状态
//        foreach (var card in handCardList)
//        {
//            card.SetInteractable(isInteractable && roundPlayerId == DataManager.instance.GetPlayerData().id);
//        }

//        selectedBattleCard = null;


//        string roundPlayerName = "";
//        if (roundPlayerId == DataManager.instance.roomMsg.playerAMsg.playerId)
//        {
//            roundPlayerName = DataManager.instance.roomMsg.playerAMsg.name;
//        }
//        else {
//            roundPlayerName = DataManager.instance.roomMsg.playerBMsg.name;
//        }


//        roundNoticeText.text = "玩家 :" + roundPlayerName + " 的回合";

//        TipManager.instance.AddTips("玩家 :" + roundPlayerName + " 的回合");

//    }

//    /// <summary>
//    /// 对外接口：全局控制卡牌交互（同步/网络异常时锁定）
//    /// </summary>
//    /// <param name="isInteractable">是否可操作</param>
//    public void SetCardInteractable(bool isInteractable)
//    {
//        this.isInteractable = isInteractable;
//        foreach (var card in handCardList)
//        {
//            card.SetInteractable(isInteractable);
//        }
//    }
//    #endregion

//    /// <summary>
//    /// 更新能量UI显示
//    /// </summary>
//    private void UpdateEnergyUI()
//    {
//        energyText.text = "" + selfRoomPlayerInfo.energy;
//        //enemyEnergyText.text = "" + enemyEnergy;
//    }
//    public void UpdateSelfEnergy(int energyNum)
//    {
//        selfRoomPlayerInfo.energy = energyNum;
//        UpdateEnergyUI();
//    }

//    private void UpdateHpUI()
//    {
//        hpText.text = "" + selfRoomPlayerInfo.hp;
//        //enemyHpText.text = "" + enemyHp;
//    }


//    public void UpdateSelfHp(int hpNum)
//    {
//        selfRoomPlayerInfo.hp = hpNum;
//        UpdateHpUI();
//    }



//    private void UpdateEnemyEnergyUI()
//    {
//        enemyEnergyText.text = "" + enemyRoomPlayerInfo.energy;
//    }
//    public void UpdateEnemyEnergy(int energyNum)
//    {
//        enemyRoomPlayerInfo.energy = energyNum;
//        UpdateEnemyEnergyUI();
//    }

//    private void UpdateEnemyHpUI()
//    {
//        enemyHpText.text = "" + enemyRoomPlayerInfo.hp;
//    }


//    public void UpdateEnemyHp(int hpNum)
//    {
//        enemyRoomPlayerInfo.hp = hpNum;
//        UpdateEnemyHpUI();
//    }


//    /// <summary>
//    /// 手牌点击事件：校验条件→移动到战场
//    /// </summary>
//    private void OnHandCardClick(CardUI cardUI)
//    {

//        if (!IsSelfRound()) {
//            TipManager.instance.AddTips("不是你的回合");
//            return;
//        }



//        if (battleCardList.Contains(cardUI)) {
            
//            if (enemyBattleCardList.Count == 0)
//            {
//                SendAttackEnemyMsg(cardUI.CardData.cardId , 0);
//            }
//            else {
//                ShowEnemySelectedButton();
//                selectedBattleCard = cardUI;
//                TipManager.instance.AddTips("请选择目标卡牌");
//            }
//            return;
//        }


//        // 基础校验
//        if ( !isInteractable) return;
//        //if (cardUI.CardData.cost > selfRoomPlayerInfo.energy)
//        //{
//        //    TipManager.instance?.AddTips($"能量不足！需要{cardUI.CardData.cost}点");
//        //    return;
//        //}
//        if (battleCardList.Count >= maxBattleCardCount)
//        {
//            TipManager.instance?.AddTips("战场已满，无法放置卡牌！");
//            return;
//        }

        
//        // 获取战场空位置并移动卡牌
//        Transform emptyPos = GetSelfEmptyBattlePos();
//        if (emptyPos != null)
//        {
//            Debug.Log("send MoveCardToBattle..............");
//            //MoveCardToBattle(cardUI, emptyPos);

//            SendUseCardMsg(cardUI.CardData.cardId);

//        }
//        else {

//            Debug.Log("before MoveCardToBattle..............GetEmptyBattlePos");

//        }
//    }


//    private void OnEnemyBattleCardSelectClick(CardUI cardUI)
//    {

//        if (enemyBattleCardList.Contains(cardUI))
//        {
//            if (selectedBattleCard != null)
//            {
//                TipManager.instance.AddTips("攻击目标卡牌 ： " + cardUI.CardData.cardName);
//                SendAttackEnemyMsg(selectedBattleCard.CardData.cardId, cardUI.CardData.cardId);
//                HideEnemySelectedButton();
//                selectedBattleCard = null;
//            }
//            else
//            {
//                Debug.Log("selectedBattleCard == null");
//            }
//            return;
//        }
//    }



//    public void ShowEnemySelectedButton() {
//        foreach ( CardUI cardUI in this.enemyBattleCardList ) {
//            cardUI.cardButton.gameObject.SetActive(true);

//        }
//    }

//    public void HideEnemySelectedButton()
//    {
//        foreach (CardUI cardUI in this.enemyBattleCardList)
//        {
//            cardUI.cardButton.gameObject.SetActive(false);
//        }
//    }


//    public void SendAttackEnemyMsg(int myCardId , int targetCardId) {
//        CSBattleAttackMsg battleAttackMsg = new CSBattleAttackMsg();


//        NetManager.Instance.netClient.Send(battleAttackMsg);
//    }




//    private void SendUseCardMsg(int cardId) {

//        CSBattleUseCardMsg sendMsg = new CSBattleUseCardMsg();
//        sendMsg.cardId = cardId;
//        NetManager.Instance.netClient.Send(sendMsg);
//    }


//    /// <summary>
//    /// 获取战场第一个空位置
//    /// </summary>
//    private Transform GetSelfEmptyBattlePos()
//    {
//        foreach (Transform child in selfBattleFieldRoot)
//        {
//            if (child.childCount == 0) return child;
//        }
//        return null;
//    }


//    /// <summary>
//    /// 获取战场第一个空位置
//    /// </summary>
//    private Transform GetEnemyEmptyBattlePos()
//    {
//        foreach (Transform child in enemyBattleFieldRoot)
//        {
//            if (child.childCount == 0) return child;
//        }
//        return null;
//    }


//    public void MoveSelfCardToBattle(int cardId) {


//        Debug.Log("will MoveCardToBattle..............");

//        CardUI cardUI = GetSelfCardUI(cardId);

//        Transform emptyPos = GetSelfEmptyBattlePos();
//        if (emptyPos != null)
//        {
//            Debug.Log(" MoveCardToBattle..............");


//            MoveCardToBattle(cardUI,emptyPos);

//        }
//        else
//        {

//            Debug.Log("before MoveCardToBattle..............GetEmptyBattlePos");

//        }

//    }



//    public void MoveEnemyCardToBattle(int cardId ,int cardSn)
//    {


//        Debug.Log("will MoveCardToBattle..............");

//        CardUI cardUI = GetEnemyFirstCardUI();
//        cardUI.CardData.cardId = cardId;
//        cardUI.CardData.cardSn = cardSn;

//        InitCardDataBySn(cardUI.CardData , cardSn);


//        Transform emptyPos = GetEnemyEmptyBattlePos();
//        if (emptyPos != null)
//        {
//            Debug.Log(" MoveCardToBattle..............");


//            MoveEnemyCardToBattle(cardUI, emptyPos);

//        }
//        else
//        {

//            Debug.Log("before MoveEnemyCardToBattle..............GetEmptyBattlePos");

//        }

//    }


//    /// <summary>
//    /// 将手牌移动到战场核心逻辑
//    /// </summary>
//    private void MoveEnemyCardToBattle(CardUI cardUI, Transform targetPos)
//    {
//        // 列表更新
//        enemyHandCardList.Remove(cardUI);
//        enemyBattleCardList.Add(cardUI);

//        // 卡牌位置/父物体更新
//        cardUI.transform.SetParent(targetPos);
//        cardUI.transform.localPosition = Vector3.zero;
//        cardUI.transform.localScale = Vector3.one;

//        //// 扣除能量+更新UI
//        //currentEnergy -= cardUI.CardData.cost;
//        //UpdateSelfEnergyUI();

//        // 通知联网模块：同步卡牌放置状态到对手端
//        //NetworkManager.Instance?.SendCardPlaceRequest(cardUI.CardData.cardId, targetPos.GetSiblingIndex());


//        cardUI.OnCardClick += OnEnemyBattleCardSelectClick;


//        cardUI.hpText.gameObject.SetActive(true);
//        cardUI.hpText.text = "hp : " + cardUI.CardData.hp;


//        cardUI.LoadSprite();

//        // 战场卡牌状态更新（可点击释放技能/攻击）
//        cardUI.SetBattleCardState();

//        cardUI.cardButton.GetComponentInChildren<TMP_Text>().text = "选中";

//        TipManager.instance?.AddTips($"放置卡牌：{cardUI.CardData.cardName}");
//    }


//    /// <summary>
//    /// 将手牌移动到战场核心逻辑
//    /// </summary>
//    private void MoveCardToBattle(CardUI cardUI, Transform targetPos)
//    {
//        // 列表更新
//        handCardList.Remove(cardUI);
//        battleCardList.Add(cardUI);

//        // 卡牌位置/父物体更新
//        cardUI.transform.SetParent(targetPos);
//        cardUI.transform.localPosition = Vector3.zero;
//        cardUI.transform.localScale = Vector3.one;

//        //// 扣除能量+更新UI
//        //currentEnergy -= cardUI.CardData.cost;
//        //UpdateSelfEnergyUI();

//        // 通知联网模块：同步卡牌放置状态到对手端
//        //NetworkManager.Instance?.SendCardPlaceRequest(cardUI.CardData.cardId, targetPos.GetSiblingIndex());
//        cardUI.hpText.gameObject.SetActive(true);

//        cardUI.hpText.text = "hp : " + cardUI.CardData.hp;


//        // 战场卡牌状态更新（可点击释放技能/攻击）
//        cardUI.SetBattleCardState();
//        TipManager.instance?.AddTips($"放置卡牌：{cardUI.CardData.cardName}");
//    }

//    #region 辅助方法
//    /// <summary>
//    /// 清空所有卡牌（场景切换/对战结束时调用）
//    /// </summary>
//    public void ClearAllCards()
//    {
//        foreach (var card in handCardList) {
//            try
//            {

//                Destroy(card.gameObject);
//            }
//            catch (Exception e) { 
//                Debug.LogException(e);
//            }
        
//        }
//        foreach (var card in battleCardList) {
//            try
//            {

//                Destroy(card.gameObject);
//            }
//            catch (Exception e)
//            {
//                Debug.LogException(e);
//            }
//        }
//        handCardList.Clear();
//        battleCardList.Clear();

//        selectedBattleCard = null;
//    }

//    private void OnDestroy()
//    {
//        ClearAllCards();
//        Instance = null;
//    }
//    #endregion


//    public CardUI GetSelfCardUI(int cardId) {

//        foreach (var card in handCardList) {

//            if (cardId == card.CardData.cardId) {
//                return card;
//            }
//        }

//        return null; 
//    }



//    public CardUI GetEnemyFirstCardUI()
//    {

//        return enemyHandCardList[0];
//    }



//    public void InitCardDataBySn(CardInfo cardData , int cardSn) {

//        ConfCard confCard = ConfigManager.Instance.GetConfig<ConfCard>(cardSn);

//        cardData.spritePath = confCard.imageUrl;


//        cardData.cardSn = confCard.sn;

//        cardData.hp = confCard.hp;
//        cardData.attack = confCard.attack;
//        cardData.cardName = confCard.name;

//        cardData.confCard = confCard;

//    }



//    public void UpdateEnemyBattleCardHp(int cardId,int hp) {

//        CardUI findCard = null;

//        for (int i=0;i<enemyBattleCardList.Count;i++) { 
            
//            CardUI card = enemyBattleCardList[i];

//            if (card.CardData.cardId == cardId) {
//                findCard = card;
//                break;
//            }

//        }

//        if (findCard == null) {
//            Debug.Log("UpdateEnemyBattleCardHp fail , card not found");
//            return;
//        }



//        findCard.CardData.hp = hp;

//        findCard.hpText.text = "hp : " + hp;

//        if (hp <= 0) {
//            TipManager.instance.AddTips("card : " + findCard.name + "died");
//            enemyBattleCardList.Remove(findCard);
//            findCard.transform.SetParent(null);
//            Destroy(findCard.gameObject);
//        }

//    }


//    public void UpdateSelfBattleCardHp(int cardId, int hp)
//    {

//        CardUI findCard = null;

//        for (int i = 0; i < battleCardList.Count; i++)
//        {

//            CardUI card = battleCardList[i];

//            if (card.CardData.cardId == cardId)
//            {
//                findCard = card;
//                break;
//            }

//        }

//        if (findCard == null)
//        {
//            Debug.Log("UpdateSelfBattleCardHp fail , card not found");
//            return;
//        }



//        findCard.CardData.hp = hp;


//        findCard.hpText.text = "hp : " + hp;

//        if (hp <= 0)
//        {
//            TipManager.instance.AddTips("card : " + findCard.name + "died");
//            battleCardList.Remove(findCard);
//            findCard.transform.SetParent(null);
//            Destroy(findCard.gameObject);
//        }

//    }


//    public bool IsSelfRound() {


//        return DataManager.instance.GetPlayerData().id == roundPlayerId;

//    }



//    public void RoomEnd(long winPlayerId) {

//        string winPlayerName = "";

//        string winNotice = "";

//        if (winPlayerId == DataManager.instance.roomMsg.playerAMsg.playerId)
//        {
//            winPlayerName = DataManager.instance.roomMsg.playerAMsg.name;


//            winNotice = "player " + winPlayerName + " win ";
//        }
//        else if (winPlayerId == DataManager.instance.roomMsg.playerBMsg.playerId)
//        {
//            winPlayerName = DataManager.instance.roomMsg.playerBMsg.name;
//            winNotice = "player " + winPlayerName + " win ";
//        }
//        else 
//        {
//            winNotice = "nobody win";
//        }


//        this.roundNoticeText.text = winNotice;

//        TipManager.instance.AddTips(winNotice);

//        DelayLoadLobbyScene();

//    }


//    /// <summary>
//    /// 延迟跳转场景的协程
//    /// </summary>
//    /// <param name="delayTime">延迟时间（秒）</param>
//    /// <returns></returns>
//    IEnumerator LoadSceneWithDelay(float delayTime)
//    {
//        // 可选：延迟期间执行额外逻辑（如播放音效、显示提示）
//        Debug.Log("3秒后将跳转场景...");

//        // 等待指定秒数
//        yield return new WaitForSeconds(delayTime);

//        // 方式1：通过场景名称跳转（推荐，可读性高）
//        SceneManager.LoadScene("LobbyScene");

//        // 方式2：通过场景索引跳转（Build Settings中的序号，从0开始）
//        // SceneManager.LoadScene(1);

//        // 可选：异步加载（适合大场景，避免卡顿）
//        // SceneManager.LoadSceneAsync(targetSceneName);
//    }

//    // 手动触发跳转（如按钮点击调用）
//    public void DelayLoadLobbyScene()
//    {
//        StartCoroutine(LoadSceneWithDelay(3f));
//    }

//}