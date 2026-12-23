using UnityEngine;

public class NetManager : MonoBehaviour
{
    // Start is called before the first frame update


    public string ip = "127.0.0.1";
    public int port = 8080;


    private static NetManager netManager;

    public static NetManager Instance
    {
        get
        {
            return netManager;
        }
    }



    public NetClient netClient;



    void Start()
    {
        UnityEngine.Debug.Log("before start .................");

        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            // 这是web平台
            netClient = new WebNetClient();
        }
        else
        {
            netClient = new TcpNetClient();
        }
        
        // 你可以继续为其他平台添加判断



        netManager = this;

        InitAllMsg();


        netClient.StartClient(ip, port);

        UnityEngine.Debug.Log("start .................");


        


        DontDestroyOnLoad(this);

        //netClient.Send(new LotteryMsg());
    }



    private void InitAllMsg() 
    {

        netClient.RegisterProto(108 , typeof(CSLoginMsg));
        netClient.RegisterProto(109, typeof(SCLoginMsg));


        
        netClient.RegisterProto(124, typeof(SCEnterRoomMsg));

        netClient.RegisterProto(127, typeof(SCRoomEndMsg));

        netClient.RegisterProto(130, typeof(SCTipMsg));




        netClient.RegisterProto(1000, typeof(CSMatchRoomMsg));
        netClient.RegisterProto(1001, typeof(SCMatchRoomMsg));


        netClient.RegisterProto(1010, typeof(CSClientFrameMsg));
        netClient.RegisterProto(1012, typeof(SCServerFrameMsg));
        netClient.RegisterProto(1013, typeof(CSBattleAttackMsg));
        netClient.RegisterProto(1014, typeof(SCBattleAttackMsg));
        





        netClient.RegisterProcessor(127, new RoomEndReplyProcessor());

        netClient.RegisterProcessor(130, new TipProcessor());

        netClient.RegisterProcessor(109, new LoginReplyProcessor());

        netClient.RegisterProcessor(1001, new MatchRoomReplyProcessor());
        netClient.RegisterProcessor(124, new EnterRoomReplyProcessor());


        netClient.RegisterProcessor(1012, new ServerFrameProcessor());

        netClient.RegisterProcessor(1014, new BattleAttackReplyProcessor());
        


    }

    // Update is called once per frame
    void Update()
    {
        netClient.Update();

    }


    private void OnDestroy()
    {
        netClient.StopClient();
    }


    public void SendNetMsg(object msg) {
        netClient.Send(msg);
    }

}
