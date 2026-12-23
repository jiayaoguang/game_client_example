using System;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

#region WebSocket客户端实现（修复ReceiveAsync冲突版）
/// <summary>
/// WebSocket网络客户端实现（单线程+修复ReceiveAsync并发冲突）
/// </summary>
public class WebNetClient : NetClient
{
    #region 配置常量
    private const int WEBSOCKET_RECEIVE_BUFFER_SIZE = 32 * 1024;
    private const int CONNECT_TIMEOUT_MS = 5000;
    private const int OPERATION_TIMEOUT_MS = 3000;
    private const int RECEIVE_LOOP_DELAY_MS = 10; // 适度增加休眠，降低循环频率
    #endregion

    #region 私有字段（核心：增加接收状态标记）
    private ClientWebSocket _clientWebSocket;
    private string _currentWsUrl = "ws://127.0.0.1:8089";
    private readonly byte[] _receiveBuffer;

    // 关键：标记是否有正在执行的ReceiveAsync操作
    private volatile bool _isReceiving = false;

    // 异步接收循环的取消令牌（替代原线程循环）
    private CancellationTokenSource _receiveCts;
    #endregion

    #region 构造函数
    public WebNetClient() : base()
    {
        _receiveBuffer = new byte[WEBSOCKET_RECEIVE_BUFFER_SIZE];
        _receiveCts = new CancellationTokenSource();
    }
    #endregion

    #region 重写核心方法（修复接收冲突）
    protected override void Connect(string addr, int port)
    {
        if (string.IsNullOrEmpty(addr) || port <= 0 || port > 65535)
        {
            _logger.LogError($"无效的连接参数：地址={addr}，端口={port}");
            return;
        }
        Connect($"ws://{addr}:{port}");
    }

    private void Connect(string wsUrl)
    {
        if (IsConnected && _currentWsUrl == wsUrl && _clientWebSocket?.State == WebSocketState.Open)
        {
            _logger.LogWarning($"已连接到{wsUrl}，无需重复连接");
            return;
        }

        try
        {
            // 停止原有接收循环
            StopReceiveLoop();

            // 关闭旧连接
            DisconnectInternal();

            _clientWebSocket = new ClientWebSocket();
            _currentWsUrl = wsUrl;

            var connectTask = _clientWebSocket.ConnectAsync(new Uri(wsUrl), _cts.Token);
            bool connectSuccess = connectTask.Wait(CONNECT_TIMEOUT_MS, _cts.Token);

            if (connectSuccess && _clientWebSocket.State == WebSocketState.Open)
            {
                IsConnected = true;
                _logger.Log($"成功连接到WebSocket服务器：{wsUrl}");

                // 启动异步接收循环（替代原线程循环）
                StartReceiveLoopAsync();
            }
            else
            {
                _logger.LogError($"连接WebSocket服务器超时（{CONNECT_TIMEOUT_MS}ms）：{wsUrl}");
                DisconnectInternal();
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning($"连接WebSocket服务器被取消：{wsUrl}");
            DisconnectInternal();
        }
        catch (Exception e)
        {
            _logger.LogError($"连接WebSocket服务器失败 {wsUrl}：{e.Message}\n{e.StackTrace}");
            DisconnectInternal();
        }
    }

    public override void Send(int id, string content)
    {
        if (!IsConnected || _clientWebSocket?.State != WebSocketState.Open)
        {
            _logger.LogError($"WebSocket未连接/状态异常（{_clientWebSocket?.State}），无法发送消息");
            IsConnected = false;
            return;
        }

        if (string.IsNullOrEmpty(content))
        {
            _logger.LogWarning("发送内容为空，忽略本次发送");
            return;
        }
        _logger.Log("发送id : " + id);
        try
        {
            byte[] contentBytes = Encoding.UTF8.GetBytes(content);
            int contentLength = contentBytes.Length;
            int msgLength = 4 + contentLength;

            byte[] sendBytes = new byte[MESSAGE_HEADER_LENGTH + contentLength];
            //// 写入消息长度（大端序）
            //sendBytes[0] = (byte)(msgLength >> 24);
            //sendBytes[1] = (byte)(msgLength >> 16);
            //sendBytes[2] = (byte)(msgLength >> 8);
            //sendBytes[3] = (byte)msgLength;
            // 写入消息ID（大端序）
            sendBytes[0] = (byte)(id >> 24);
            sendBytes[1] = (byte)(id >> 16);
            sendBytes[2] = (byte)(id >> 8);
            sendBytes[3] = (byte)id;
            // 写入消息内容
            Array.Copy(contentBytes, 0, sendBytes, MESSAGE_HEADER_LENGTH, contentLength);

            _ = SendBytesAsync(sendBytes);
        }
        catch (Exception e)
        {
            IsConnected = false;
            _logger.LogError($"构建/发送WebSocket消息失败（ID：{id}）：{e.Message}\n{e.StackTrace}");
        }
    }

    /// <summary>
    /// 废弃原ReceiveOnceMsg，改用异步循环
    /// </summary>
    protected override void ReceiveOnceMsg()
    {
        // 空实现：不再通过原线程循环调用，避免重复触发
    }

    /// <summary>
    /// 启动异步接收循环（核心修复：避免并发ReceiveAsync）
    /// </summary>
    private async void StartReceiveLoopAsync()
    {
        // 重置接收状态
        _isReceiving = false;
        _receiveCts?.Dispose();
        _receiveCts = new CancellationTokenSource();

        _logger.Log("WebSocket异步接收循环已启动");

        while (IsConnected && !_cts.Token.IsCancellationRequested && !_receiveCts.Token.IsCancellationRequested)
        {
            try
            {
                // 关键：只有前一次接收完成，才执行下一次
                if (!_isReceiving && _clientWebSocket?.State == WebSocketState.Open)
                {
                    await ReceiveOnceMessagesAsync();
                }

                // 适度休眠，降低循环频率，避免空转
                await Task.Delay(RECEIVE_LOOP_DELAY_MS, _receiveCts.Token);
            }
            catch (OperationCanceledException)
            {
                _logger.Log("WebSocket接收循环已取消");
                break;
            }
            catch (Exception e)
            {
                _logger.LogError($"WebSocket接收循环异常：{e.Message}\n{e.StackTrace}");
                // 异常时短暂休眠，避免死循环报错
                await Task.Delay(100, _receiveCts.Token);
            }
        }

        _logger.Log("WebSocket异步接收循环已停止");
        IsConnected = false;
    }

    /// <summary>
    /// 停止异步接收循环
    /// </summary>
    private void StopReceiveLoop()
    {
        try
        {
            _receiveCts?.Cancel();
            _isReceiving = false;
        }
        catch (Exception e)
        {
            _logger.LogWarning($"停止接收循环异常：{e.Message}");
        }
    }

    /// <summary>
    /// 异步接收单次消息（增加状态标记，避免并发）
    /// </summary>
    private async Task ReceiveOnceMessagesAsync()
    {
        // 标记为正在接收，阻止新的ReceiveAsync调用
        _isReceiving = true;

        try
        {
            if (_clientWebSocket?.State != WebSocketState.Open)
            {
                IsConnected = false;
                return;
            }

            // 单次ReceiveAsync，确保同一时间只有一个
            WebSocketReceiveResult result = await _clientWebSocket.ReceiveAsync(
                new ArraySegment<byte>(_receiveBuffer),
                _cts.Token).ConfigureAwait(false);

            if (result.MessageType == WebSocketMessageType.Close)
            {
                IsConnected = false;
                _logger.Log($"WebSocket连接关闭：状态={result.CloseStatus}，描述={result.CloseStatusDescription ?? "无"}");

                if (_clientWebSocket.State == WebSocketState.Open)
                {
                    await _clientWebSocket.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "客户端响应关闭",
                        CancellationToken.None).ConfigureAwait(false);
                }
                return;
            }

            if (result.Count > 0)
            {
                HandleReceiveBytes(_receiveBuffer, result.Count);
            }
        }
        catch (OperationCanceledException)
        {
            // 正常取消，无需报错
        }
        catch (Exception e)
        {
            _logger.LogError($"WebSocket异步接收异常：{e.Message}\n{e.StackTrace}");
            IsConnected = false;
        }
        finally
        {
            // 无论成功/失败，标记为接收完成
            _isReceiving = false;
        }
    }




    protected override void HandleReceiveBytes(byte[] buffer, int readLen)
    {
        if (readLen <= 0 || buffer == null) return;


        byte[] newBuffer = new byte[readLen - 4];
        Array.Copy(buffer, 4, newBuffer, 0, newBuffer.Length);


        // 2. 解析完整消息
        int currentIndex = 0;

        // 解析消息ID（大端序）
        int msgId = (buffer[currentIndex] << 24) |
                           (buffer[currentIndex + 1] << 16) |
                           (buffer[currentIndex + 2] << 8) |
                           buffer[currentIndex + 3];

        // 发布事件
        PublishEvent(msgId, newBuffer);


    }



    /// <summary>
    /// 重写StartReceive：空实现（改用异步循环）
    /// </summary>
    protected override void StartReceive()
    {
        // 不再启动原线程循环，改为在Connect成功后启动异步循环
        _logger.Log("WebSocket接收已改用异步循环启动");
    }

    protected override void Disconnect()
    {
        StopReceiveLoop();
        DisconnectInternal();
    }

    public override void Dispose()
    {
        StopReceiveLoop();
        _receiveCts?.Dispose();
        _clientWebSocket?.Dispose();
        _clientWebSocket = null;
        base.Dispose();
    }
    #endregion

    #region 辅助方法
    private async Task SendBytesAsync(byte[] data)
    {
        if (_clientWebSocket?.State != WebSocketState.Open || !IsConnected)
        {
            return;
        }

        try
        {
            await _clientWebSocket.SendAsync(
                new ArraySegment<byte>(data),
                WebSocketMessageType.Binary,
                endOfMessage: true,
                _cts.Token).ConfigureAwait(false);
        }
        catch (Exception e)
        {
            _logger.LogError($"WebSocket发送数据异常：{e.Message}");
            IsConnected = false;
        }
    }

    private void DisconnectInternal()
    {
        StopReceiveLoop();

        if (_clientWebSocket != null)
        {
            try
            {
                if (_clientWebSocket.State == WebSocketState.Open)
                {
                    _clientWebSocket.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "客户端主动关闭",
                        CancellationToken.None).Wait(1000);
                }
            }
            catch (Exception e)
            {
                _logger.LogWarning($"WebSocket关闭异常：{e.Message}");
            }
            finally
            {
                _clientWebSocket.Dispose();
                _clientWebSocket = null;
            }
        }

        IsConnected = false;
        _logger.Log($"已断开WebSocket连接：{_currentWsUrl}");
    }
    #endregion
}

#endregion

