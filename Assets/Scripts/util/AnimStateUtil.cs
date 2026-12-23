using System.Collections.Generic;
using UnityEngine;

public class AnimStateUtil {





    public const int STATE_NUM_MOVE = 0;


    public const int STATE_NUM_JUMP = 1;

    public const int STATE_NUM_DODGE = 2;

    public const int STATE_NUM_DODGE_SHIFT = 3;


    public const int STATE_NUM_RISE = 4;


    public const int STATE_NUM_DAMAGE = 5;

    public const int STATE_NUM_SIMPLE_ATTACK_DAMAGE = 6;
    public const int STATE_NUM_SKILL1 = 7;
    public const int STATE_NUM_SKILL2 = 8;
    public const int STATE_NUM_SKILL3 = 9;
    public const int STATE_NUM_SKILL1_ATTACK = 10;
    public const int STATE_NUM_JUMP_ATTACK = 11;
    public const int STATE_NUM_DOUBLEJUMP = 12;
    public const int STATE_NUM_DIE = 13;
    public const int STATE_NUM_DEFENSE = 14;
    public const int STATE_NUM_ATTACK1 = 15;
    public const int STATE_NUM_ATTACK2 = 16;
    public const int STATE_NUM_ATTACK3 = 17;
    public const int STATE_NUM_DROP = 18;
    public const int STATE_NUM_JUMPEND = 19;





    public const string STATE_NAME_MOVE = "move";


    public const string STATE_NAME_JUMP = "jump";

    public const string STATE_NAME_DODGE = "dodge";

    public const string STATE_NAME_RISE = "rise";


    public const string STATE_NAME_DAMAGE = "damage";

    public const string STATE_NAME_SIMPLE_ATTACK_DAMAGE = "simpleAttackDamage";
    public const string STATE_NAME_SKILL1 = "skill1";
    public const string STATE_NAME_SKILL2 = "skill2";
    public const string STATE_NAME_SKILL3 = "skill3";
    public const string STATE_NAME_SKILL1_ATTACK = "skill1_attack";
    public const string STATE_NAME_JUMP_ATTACK = "jumpAttack";
    public const string STATE_NAME_DOUBLEJUMP = "doubleJump";
    public const string STATE_NAME_DIE = "DIE";
    public const string STATE_NAME_DEFENSE = "defense";
    public const string STATE_NAME_ATTACK1 = "attack1";
    public const string STATE_NAME_ATTACK2 = "attack2";
    public const string STATE_NAME_ATTACK3 = "attack3";
    public const string STATE_NAME_DROP = "drop";
    public const string STATE_NAME_JUMPEND = "jumpEnd";





    // 预计算状态哈希值（包含层路径）
    private static readonly int HASH_MOVE = Animator.StringToHash("Base Layer.move");
    private static readonly int HASH_JUMP = Animator.StringToHash("Base Layer.jump");
    private static readonly int HASH_DODGE = Animator.StringToHash("Base Layer.dodge");
    private static readonly int HASH_DODGE_SHIFT = Animator.StringToHash("Base Layer.dodge_shift");
    private static readonly int HASH_RISE = Animator.StringToHash("Base Layer.rise");
    private static readonly int HASH_DAMAGE = Animator.StringToHash("Base Layer.damage");
    private static readonly int HASH_SIMPLE_ATTACK_DAMAGE = Animator.StringToHash("Base Layer.simpleAttackDamage");
    private static readonly int HASH_SKILL1 = Animator.StringToHash("Base Layer.skill1");
    private static readonly int HASH_SKILL2 = Animator.StringToHash("Base Layer.skill2");
    private static readonly int HASH_SKILL3 = Animator.StringToHash("Base Layer.skill3");
    private static readonly int HASH_SKILL1_ATTACK = Animator.StringToHash("Base Layer.skill1_attack");
    private static readonly int HASH_JUMP_ATTACK = Animator.StringToHash("Base Layer.jumpAttack");
    private static readonly int HASH_DOUBLEJUMP = Animator.StringToHash("Base Layer.doubleJump");
    private static readonly int HASH_DIE = Animator.StringToHash("Base Layer.DIE");
    private static readonly int HASH_DEFENSE = Animator.StringToHash("Base Layer.defense");
    private static readonly int HASH_ATTACK1 = Animator.StringToHash("Base Layer.attack1");
    private static readonly int HASH_ATTACK2 = Animator.StringToHash("Base Layer.attack2");
    private static readonly int HASH_ATTACK3 = Animator.StringToHash("Base Layer.attack3");
    private static readonly int HASH_DROP = Animator.StringToHash("Base Layer.drop");
    private static readonly int HASH_JUMPEND = Animator.StringToHash("Base Layer.jumpEnd");

    // 状态名称映射字典（用于错误日志）
    private static readonly System.Collections.Generic.Dictionary<int, string> StateNameMap =
        new System.Collections.Generic.Dictionary<int, string>
    {
        { HASH_MOVE, "move" },
        { HASH_JUMP, "jump" },
        { HASH_DODGE, "dodge" },
        { HASH_DODGE_SHIFT, "dodge_shift" },
        { HASH_RISE, "rise" },
        { HASH_DAMAGE, "damage" },
        { HASH_SIMPLE_ATTACK_DAMAGE, "simpleAttackDamage" },
        { HASH_SKILL1, "skill1" },
        { HASH_SKILL2, "skill2" },
        { HASH_SKILL3, "skill3" },
        { HASH_SKILL1_ATTACK, "skill1_attack" },
        { HASH_JUMP_ATTACK, "jumpAttack" },
        { HASH_DOUBLEJUMP, "doubleJump" },
        { HASH_DIE, "DIE" },
        { HASH_DEFENSE, "defense" },
        { HASH_ATTACK1, "attack1" },
        { HASH_ATTACK2, "attack2" },
        { HASH_ATTACK3, "attack3" },
        { HASH_DROP, "drop" },
        { HASH_JUMPEND, "jumpEnd" }
    };


    // 状态哈希值映射字典
    private static readonly Dictionary<int, int> StateHashToNumMap = new Dictionary<int, int>();
    //{
    //    { Animator.StringToHash("Base Layer.move"), STATE_NUM_MOVE },
    //    { Animator.StringToHash("Base Layer.jump"), STATE_NUM_JUMP },
    //    { Animator.StringToHash("Base Layer.dodge"), STATE_NUM_DODGE },
    //    { Animator.StringToHash("Base Layer.dodge_shift"), STATE_NUM_DODGE_SHIFT },
    //    { Animator.StringToHash("Base Layer.rise"), STATE_NUM_RISE },
    //    { Animator.StringToHash("Base Layer.damage"), STATE_NUM_DAMAGE },
    //    { Animator.StringToHash("Base Layer.simpleAttackDamage"), STATE_NUM_SIMPLE_ATTACK_DAMAGE },
    //    { Animator.StringToHash("Base Layer.skill1"), STATE_NUM_SKILL1 },
    //    { Animator.StringToHash("Base Layer.skill2"), STATE_NUM_SKILL2 },
    //    { Animator.StringToHash("Base Layer.skill3"), STATE_NUM_SKILL3 },
    //    { Animator.StringToHash("Base Layer.skill1_attack"), STATE_NUM_SKILL1_ATTACK },
    //    { Animator.StringToHash("Base Layer.jumpAttack"), STATE_NUM_JUMP_ATTACK },
    //    { Animator.StringToHash("Base Layer.doubleJump"), STATE_NUM_DOUBLEJUMP },
    //    { Animator.StringToHash("Base Layer.DIE"), STATE_NUM_DIE },
    //    { Animator.StringToHash("Base Layer.defense"), STATE_NUM_DEFENSE },
    //    { Animator.StringToHash("Base Layer.attack1"), STATE_NUM_ATTACK1 },
    //    { Animator.StringToHash("Base Layer.attack2"), STATE_NUM_ATTACK2 },
    //    { Animator.StringToHash("Base Layer.attack3"), STATE_NUM_ATTACK3 },
    //    { Animator.StringToHash("Base Layer.drop"), STATE_NUM_DROP },
    //    { Animator.StringToHash("Base Layer.jumpEnd"), STATE_NUM_JUMPEND },

    //};
    // 静态构造函数：初始化字典并添加重复检测
    static AnimStateUtil()
    {
        // 创建临时字典
        var tempMap = new Dictionary<int, int>();

        // 添加状态映射并检测重复
        AddStateMapping(tempMap, "Base Layer.move", STATE_NUM_MOVE);
        AddStateMapping(tempMap, "Base Layer.jump", STATE_NUM_JUMP);
        AddStateMapping(tempMap, "Base Layer.dodge", STATE_NUM_DODGE);
        AddStateMapping(tempMap, "Base Layer.dodge_shift", STATE_NUM_DODGE_SHIFT);
        AddStateMapping(tempMap, "Base Layer.rise", STATE_NUM_RISE);
        AddStateMapping(tempMap, "Base Layer.damage", STATE_NUM_DAMAGE);
        AddStateMapping(tempMap, "Base Layer.simpleAttackDamage", STATE_NUM_SIMPLE_ATTACK_DAMAGE);
        AddStateMapping(tempMap, "Base Layer.skill1", STATE_NUM_SKILL1);
        AddStateMapping(tempMap, "Base Layer.skill2", STATE_NUM_SKILL2);
        AddStateMapping(tempMap, "Base Layer.skill3", STATE_NUM_SKILL3);
        AddStateMapping(tempMap, "Base Layer.skill1_attack", STATE_NUM_SKILL1_ATTACK);
        AddStateMapping(tempMap, "Base Layer.jumpAttack", STATE_NUM_JUMP_ATTACK);
        AddStateMapping(tempMap, "Base Layer.doubleJump", STATE_NUM_DOUBLEJUMP);
        AddStateMapping(tempMap, "Base Layer.DIE", STATE_NUM_DIE);
        AddStateMapping(tempMap, "Base Layer.defense", STATE_NUM_DEFENSE);
        AddStateMapping(tempMap, "Base Layer.attack1", STATE_NUM_ATTACK1);
        AddStateMapping(tempMap, "Base Layer.attack2", STATE_NUM_ATTACK2);
        AddStateMapping(tempMap, "Base Layer.attack3", STATE_NUM_ATTACK3);
        AddStateMapping(tempMap, "Base Layer.drop", STATE_NUM_DROP);
        AddStateMapping(tempMap, "Base Layer.jumpEnd", STATE_NUM_JUMPEND);

        // 将临时字典赋值给静态字典
        StateHashToNumMap = tempMap;
    }

    // 辅助方法：添加状态映射并检测重复
    private static void AddStateMapping(Dictionary<int, int> map, string statePath, int stateNum)
    {
        int hash = Animator.StringToHash(statePath);
        if (map.ContainsKey(hash))
        {
            throw new System.InvalidOperationException(
                $"重复的状态哈希: {hash} (路径: {statePath})");
        }
        map.Add(hash, stateNum);
    }

    public static int GetStateNum(Animator animator, int layerIndex = 0)
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(layerIndex);
        int currentHash = stateInfo.shortNameHash;


        int stateNum = StateHashToNumMap[stateInfo.fullPathHash];

        if (stateNum < 0) {
            return STATE_NUM_MOVE;
        }


        return stateNum;
        
    }


    //public static int GetStateNum(AnimatorStateInfo stateInfo) {

    //    /**
    //     * STATE_NUM_DODGE_SHIFT 向前冲刺特殊处理了
    //     */

    //    // 提取关键信息（状态名用短名，避免带层路径）
    //    int currentStateNum = stateInfo.IsName(STATE_NAME_MOVE) ? STATE_NUM_MOVE :
    //                              stateInfo.IsName(STATE_NAME_JUMP) ? STATE_NUM_JUMP :
    //                              stateInfo.IsName(STATE_NAME_DODGE) ? STATE_NUM_DODGE : 0;// 兜底默认状态
    //    return currentStateNum;
    //}


    public static string GetStateName(int stateNum)
    {
        switch (stateNum)
        {
            case STATE_NUM_MOVE: return STATE_NAME_MOVE;
            case STATE_NUM_JUMP: return STATE_NAME_JUMP;
            case STATE_NUM_DODGE: return STATE_NAME_DODGE;
            case STATE_NUM_DODGE_SHIFT: return STATE_NAME_DODGE;
            case STATE_NUM_RISE: return STATE_NAME_RISE;
            case STATE_NUM_DAMAGE: return STATE_NAME_DAMAGE;
            case STATE_NUM_SIMPLE_ATTACK_DAMAGE: return STATE_NAME_SIMPLE_ATTACK_DAMAGE;
            case STATE_NUM_SKILL1: return STATE_NAME_SKILL1;
            case STATE_NUM_SKILL2: return STATE_NAME_SKILL2;
            case STATE_NUM_SKILL3: return STATE_NAME_SKILL3;
            case STATE_NUM_SKILL1_ATTACK: return STATE_NAME_SKILL1_ATTACK;
            case STATE_NUM_JUMP_ATTACK: return STATE_NAME_JUMP_ATTACK;
            case STATE_NUM_DOUBLEJUMP: return STATE_NAME_DOUBLEJUMP;
            case STATE_NUM_DIE: return STATE_NAME_DIE;
            case STATE_NUM_DEFENSE: return STATE_NAME_DEFENSE;
            case STATE_NUM_ATTACK1: return STATE_NAME_ATTACK1;
            case STATE_NUM_ATTACK2: return STATE_NAME_ATTACK2;
            case STATE_NUM_ATTACK3: return STATE_NAME_ATTACK3;
            case STATE_NUM_DROP: return STATE_NAME_DROP;
            case STATE_NUM_JUMPEND: return STATE_NAME_JUMPEND;
            default:
                Debug.LogWarning($"Unhandled state number: {stateNum}");
                return STATE_NAME_MOVE;
        }
    }

}