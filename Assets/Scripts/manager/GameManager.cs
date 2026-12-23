/*using DotNetty.Handlers.Logging;
using DotNetty.Transport.Bootstrapping;
using DotNetty.Transport.Channels;
using DotNetty.Transport.Channels.Sockets;*/

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace yg
{
    public class GameManager : MonoBehaviour
    {

        public static GameManager instance;




        void Awake()
        {

            instance = this;

            DontDestroyOnLoad(gameObject);


            //if (Application.isMobilePlatform) {
            //    // 设置为左横屏（常用）
            //    Screen.orientation = ScreenOrientation.LandscapeLeft;
            //}

            //Application.targetFrameRate = 300;
            /*Bootstrap bootstrap = new Bootstrap();
            IEventLoopGroup eventLoopGroup = new MultithreadEventLoopGroup(1);
            bootstrap.Group(eventLoopGroup);
            bootstrap.Channel<TcpServerSocketChannel>();// 设置通道模式为TcpSocket
            bootstrap.Option(ChannelOption.SoBacklog, 1024);

            bootstrap.Handler(new LoggingHandler(LogLevel.WARN));

            bootstrap.Handler(new MyChannelHandler<System.Object>());

            bootstrap.Option(ChannelOption.SoKeepalive, true);//是否启用心跳保活机制

            channelTask = bootstrap.ConnectAsync("127.0.0.1",8080);*/


            //TcpClient.Connect();

            //Console.WriteLine("1111111111111111");



            //InstanceManager.instance.netClient.start();



        }





        // Update is called once per frame
        void Update()
        {



        }

        private void OnDestroy()
        {
            if (instance == this) instance = null;

        }



        // 异步跳转方法（绑定按钮的方法）
        public void SwitchSceneAsync(string targetSceneName)
        {
            StartCoroutine(LoadSceneCoroutine(targetSceneName));
        }

        // 协程实现异步加载
        private IEnumerator LoadSceneCoroutine(string sceneName)
        {
            // 开始异步加载，设置为“加载完成后激活场景”
            AsyncOperation asyncOp = SceneManager.LoadSceneAsync(sceneName);
            asyncOp.allowSceneActivation = true; // 设为false可手动控制激活时机

            // 实时获取加载进度（0~0.9为加载中，1.0为加载完成）
            while (!asyncOp.isDone)
            {
                float progress = Mathf.Clamp01(asyncOp.progress / 0.9f); // 转换为0~1的进度

                string tipText = $"加载中...{(int)(progress * 100)}%";
                TipManager.instance.AddTips(tipText);
                yield return null; // 等待下一帧
            }
        }



    }
}
