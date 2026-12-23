using UnityEngine;

public class RemotePlayer : AvatarBattleUnit {


    private Vector3 targetPos; // 服务器目标位置
    private Quaternion targetRot; // 服务器目标旋转
    private Vector3 posVelocity; // SmoothDamp速度缓存
    private bool hasNewData; // 是否有新的服务器数据需要平滑

    private float _serverFrameInterval = 0.02f;

    protected override void Start()
    {
        //transform.position = new Vector3(transform.position.x , 5, transform.position.z);

        base.Start();

        characterController = GetComponent<CharacterController>();
        if (characterController != null)
        {
            Destroy(characterController);
        }



    }


    protected override void MoveOffset(Vector3 moveOffset)
    {
        //do nothing
    }




    // 每帧执行平滑插值（核心：把离散的服务器数据转连续移动）
    protected override void Update()
    {
        base.Update();
;
        if (!hasNewData) 
        {
            return;
        }



        //  位置平滑（SmoothDamp更丝滑，适配服务器帧间隔）
        posVelocity = Vector3.zero; // 重置速度（避免累积）
        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPos,
            ref posVelocity,
            _serverFrameInterval * 0.5f, // 平滑时间=帧间隔的一半，保证下次数据到来前刚好到位
            Mathf.Infinity,
            Time.deltaTime
        );

        // 旋转平滑（四元数球形插值，避免旋转抖动）
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRot,
            Time.deltaTime / (_serverFrameInterval * 0.3f) // 旋转比位置稍快，更自然
        );

        // 10. 接近目标后标记为无新数据（避免过度插值）
        if (Vector3.Distance(transform.position, targetPos) < 0.01f &&
            Quaternion.Angle(transform.rotation, targetRot) < 0.5f)
        {
            hasNewData = false;
        }

    }


    public void UpdateTargetPos(Vector3 targetPos)
    {
        this.targetPos = targetPos;
        hasNewData = true;

    }

    public void UpdateTargetRot(Quaternion targetRot)
    {
        this.targetRot = targetRot;
        hasNewData = true;

    }



    public override void BeAttack(BattleUnit attackUnit, int attackType) {
        //Debug.Log("BeAttack start ...............");
        if (!(attackUnit is Player))
        {
            Debug.Log("BeAttack attackUnit not player ...............");
            return;
        }


        if (IsDie())
        {
            return;
        }
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("dodge"))
        {
            Debug.Log("攻击被闪避");
            return;
        }


        //DataManager.instance.playerData.



        CSBattleAttackMsg battleAttackMsg = new CSBattleAttackMsg();
        battleAttackMsg.attackType = attackType;
        battleAttackMsg.attackTime = 0;

        long targetPlayerId = RoomPlayerManager.instance.GetPlayerId(this.gameObject);
        battleAttackMsg.targetPlayerId = targetPlayerId;

        NetManager.Instance.SendNetMsg(battleAttackMsg);



    }





}