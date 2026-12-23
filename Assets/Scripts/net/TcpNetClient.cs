#region TCP客户端实现（单线程优化版）
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

/// <summary>
/// TCP网络客户端实现（单线程专用版）
/// 核心优化：移除所有锁逻辑，保留性能/稳定性核心优化，适配单线程场景
/// </summary>
public class TcpNetClient : NetClient
{
    #region 配置常量（集中管理，便于维护）
    /// <summary>
    /// 重连间隔（毫秒）：避免频繁重连导致服务器压力
    /// </summary>
    private const int RECONNECT_INTERVAL_MS = 3000;

    /// <summary>
    /// 最大重连次数：防止无限重连
    /// </summary>
    private const int MAX_RECONNECT_COUNT = 5;

    /// <summary>
    /// 接收循环休眠时间（毫秒）：平衡响应速度与CPU占用
    /// </summary>
    private const int RECEIVE_LOOP_DELAY_MS = 1;

    /// <summary>
    /// 异常休眠时间（毫秒）：避免异常时高频循环报错
    /// </summary>
    private const int EXCEPTION_DELAY_MS = 100;
    #endregion

    #region 私有字段（移除锁，简化单线程逻辑）
    /// <summary>
    /// TCP Socket（单线程无需锁保护）
    /// </summary>
    private Socket _clientSocket;

    /// <summary>
    /// 接收缓冲区（预创建复用，避免频繁GC）
    /// </summary>
    private byte[] _receiveBuffer;

    /// <summary>
    /// 服务器配置
    /// </summary>
    private string _defaultIp = "127.0.0.1";
    private int _defaultPort = 8088;

    /// <summary>
    /// 重连控制（避免频繁/无限重连）
    /// </summary>
    private int _currentReconnectCount; // 当前重连次数
    private long _lastReconnectTime;    // 上次重连时间戳（毫秒）
    private volatile bool _isReconnecting; // 重连状态标记

    /// <summary>
    /// Socket状态缓存（避免频繁调用Connected属性）
    /// </summary>
    private volatile bool _isSocketConnected;
    #endregion

    #region 构造函数（简化：预初始化资源、重置状态）
    public TcpNetClient() : base()
    {
        // 预创建接收缓冲区，单线程复用，避免GC
        _receiveBuffer = new byte[RECEIVE_BUFFER_SIZE];
        
        // 初始化重连状态
        _currentReconnectCount = 0;
        _lastReconnectTime = 0;
        _isReconnecting = false;
        _isSocketConnected = false;
    }
    #endregion

    #region 重写核心方法（单线程专用，移除所有锁）
    /// <summary>
    /// 连接TCP服务器（单线程简化版）
    /// </summary>
    /// <param name="addr">服务器地址</param>
    /// <param name="port">服务器端口</param>
    protected override void Connect(string addr, int port)
    {
        // 更新默认配置
        _defaultIp = addr;
        _defaultPort = port;

        // 前置参数校验（避免无效操作）
        if (string.IsNullOrEmpty(addr) || port <= 0 || port > 65535)
        {
            _logger.LogError($"无效的TCP连接参数：地址={addr}，端口={port}");
            return;
        }

        try
        {
            // 关闭已有连接（确保资源释放）
            DisconnectInternal();

            // 初始化Socket（规范配置）
            _clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
            {
                NoDelay = true, // 禁用Nagle算法，降低延迟
                ReceiveTimeout = 120 * 1000, // 接收超时120秒
                SendTimeout = 5000, // 发送超时5秒
                
            };

            // 同步连接（非阻塞模式下的安全连接）
            IPEndPoint endPoint = new IPEndPoint(IPAddress.Parse(addr), port);
            _clientSocket.Connect(endPoint);

            // 验证连接状态（避免假连接）
            if (_clientSocket.Connected)
            {
                _isSocketConnected = true;
                IsConnected = true;
                _currentReconnectCount = 0; // 重置重连次数
                _logger.Log($"成功连接到TCP服务器：{addr}:{port}");

                // 更新默认配置
                _defaultIp = addr;
                _defaultPort = port;
            }
            else
            {
                _logger.LogError($"TCP连接失败：{addr}:{port}（Socket未处于连接状态）");
                DisconnectInternal();
            }
        }
        catch (SocketException ex)
        {
            _logger.LogError($"TCP Socket连接异常 {addr}:{port}：{ex.SocketErrorCode} - {ex.Message}");
            DisconnectInternal();
        }
        catch (Exception ex)
        {
            _logger.LogError($"TCP连接服务器失败 {addr}:{port}：{ex.Message}\n{ex.StackTrace}");
            DisconnectInternal();
        }
    }

    /// <summary>
    /// 发送消息（TCP）（单线程简化版）
    /// </summary>
    /// <param name="id">消息ID</param>
    /// <param name="content">消息内容</param>
    public override void Send(int id, string content)
    {
        // 多层状态校验（单线程直接判断，无需锁）
        if (!IsConnected || !_isSocketConnected || _clientSocket == null)
        {
            _logger.LogWarning("TCP Socket未连接，跳过消息发送");
            return;
        }

        if (string.IsNullOrEmpty(content))
        {
            _logger.LogWarning("TCP发送内容为空，忽略本次发送");
            return;
        }

        // 单线程无需锁，直接校验Socket状态
        if (!_clientSocket.Connected)
        {
            _isSocketConnected = false;
            IsConnected = false;
            _logger.LogError("TCP Socket连接已断开，无法发送消息");
            return;
        }

        try
        {
            // 转换内容为字节数组
            byte[] contentBytes = Encoding.UTF8.GetBytes(content);
            int contentLength = contentBytes.Length;

            // 计算消息长度（4字节长度 + 内容长度）
            int msgLength = 4 + contentLength;

            // 构建发送缓冲区（遵循统一消息格式）
            byte[] sendBytes = new byte[MESSAGE_HEADER_LENGTH + contentLength];

            // 写入消息长度（大端序）
            sendBytes[0] = (byte)(msgLength >> 24);
            sendBytes[1] = (byte)(msgLength >> 16);
            sendBytes[2] = (byte)(msgLength >> 8);
            sendBytes[3] = (byte)msgLength;

            // 写入消息ID（大端序）
            sendBytes[4] = (byte)(id >> 24);
            sendBytes[5] = (byte)(id >> 16);
            sendBytes[6] = (byte)(id >> 8);
            sendBytes[7] = (byte)id;

            // 写入消息内容（直接拷贝，减少中间变量）
            Array.Copy(contentBytes, 0, sendBytes, MESSAGE_HEADER_LENGTH, contentLength);

            // 发送数据（非阻塞模式下的安全发送）
            int sendLen = _clientSocket.Send(sendBytes, SocketFlags.None);
            if (sendLen != sendBytes.Length)
            {
                _logger.LogWarning($"TCP消息发送不完整：预期{sendBytes.Length}字节，实际发送{sendLen}字节");
            }
        }
        catch (SocketException ex)
        {
            _isSocketConnected = false;
            IsConnected = false;
            _logger.LogError($"TCP发送消息异常（ID：{id}）：{ex.SocketErrorCode} - {ex.Message}");
        }
        catch (Exception ex)
        {
            _isSocketConnected = false;
            IsConnected = false;
            _logger.LogError($"TCP构建/发送消息失败（ID：{id}）：{ex.Message}\n{ex.StackTrace}");
        }
    }

    /// <summary>
    /// 接收一次消息（单线程简化版）
    /// </summary>
    protected override void ReceiveOnceMsg()
    {
        // 前置取消校验（优先响应停止指令）
        if (_cts.Token.IsCancellationRequested)
        {
            return;
        }

        // 单线程直接校验Socket状态
        if (_clientSocket == null || !_clientSocket.Connected)
        {
            _isSocketConnected = false;
            IsConnected = false;
        }

        try
        {
            // 重连逻辑（规范控制：间隔+次数限制）
            if (!_isSocketConnected && !_isReconnecting)
            {
                AttemptReconnect();
                return;
            }

            // 非阻塞Socket接收（单线程直接调用）
            int readLen = 0;
            if (_clientSocket != null && _clientSocket.Connected)
            {
                readLen = _clientSocket.Receive(_receiveBuffer, SocketFlags.None);
            }

            // 处理接收结果
            if (readLen > 0)
            {
                // 有效数据：交给基类处理粘包/拆包
                HandleReceiveBytes(_receiveBuffer, readLen);
                // 正常接收后重置重连次数
                _currentReconnectCount = 0;
            }
            else if (readLen == 0)
            {
                // 读取长度为0：服务器主动断开连接
                _logger.LogWarning("TCP服务器主动断开连接");
                _isSocketConnected = false;
                IsConnected = false;
            }

            // 正常接收后的轻量休眠（降低CPU占用）
            if (readLen >= 0)
            {
                Thread.Sleep(RECEIVE_LOOP_DELAY_MS);
            }
        }
        catch (SocketException ex)
        {
            // 非阻塞模式下的正常无数据异常（无需报错）
            if (ex.SocketErrorCode != SocketError.WouldBlock)
            {
                _logger.LogError($"TCP Socket接收异常：{ex.SocketErrorCode} - {ex.Message}");
                _isSocketConnected = false;
                IsConnected = false;
                Thread.Sleep(EXCEPTION_DELAY_MS); // 异常休眠，避免高频报错
            }
            else
            {
                Thread.Sleep(RECEIVE_LOOP_DELAY_MS); // 无数据时正常休眠
            }
        }
        catch (ThreadInterruptedException)
        {
            _logger.Log("TCP接收线程被中断（正常退出）");
        }
        catch (Exception ex)
        {
            _logger.LogError($"TCP接收消息异常：{ex.Message}\n{ex.StackTrace}");
            _isSocketConnected = false;
            IsConnected = false;
            Thread.Sleep(EXCEPTION_DELAY_MS); // 异常休眠，避免高频报错
        }
    }

    /// <summary>
    /// 断开连接（单线程简化版）
    /// </summary>
    protected override void Disconnect()
    {
        DisconnectInternal();
    }

    /// <summary>
    /// 释放资源（单线程简化版）
    /// </summary>
    public override void Dispose()
    {
        // 停止重连
        _isReconnecting = false;
        
        // 释放Socket资源（单线程直接操作）
        DisconnectInternal();

        // 调用基类释放逻辑
        base.Dispose();
        
        // 清空缓冲区引用
        _receiveBuffer = null;
    }
    #endregion

    #region 辅助方法（单线程专用，移除所有锁）
    /// <summary>
    /// 尝试重连（规范控制：间隔+次数限制）
    /// </summary>
    private void AttemptReconnect()
    {
        // 重连前置校验（单线程直接判断）
        if (_isReconnecting || string.IsNullOrEmpty(_defaultIp) || _defaultPort <= 0)
        {
            return;
        }

        // 次数限制：超过最大次数停止重连
        if (_currentReconnectCount >= MAX_RECONNECT_COUNT)
        {
            _logger.LogError($"TCP重连次数达到上限（{MAX_RECONNECT_COUNT}次），停止重连");
            return;
        }

        // 时间间隔限制：避免频繁重连
        long currentTime = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;
        if (currentTime - _lastReconnectTime < RECONNECT_INTERVAL_MS)
        {
            return;
        }

        try
        {
            _isReconnecting = true;
            _currentReconnectCount++;
            _lastReconnectTime = currentTime;

            _logger.Log($"TCP尝试重连（{_currentReconnectCount}/{MAX_RECONNECT_COUNT}）：{_defaultIp}:{_defaultPort}");
            
            // 执行重连
            Connect(_defaultIp, _defaultPort);
        }
        catch (Exception ex)
        {
            _logger.LogError($"TCP重连失败：{ex.Message}");
        }
        finally
        {
            _isReconnecting = false;
        }
    }

    /// <summary>
    /// 内部断开连接逻辑（单线程复用）
    /// </summary>
    private void DisconnectInternal()
    {
        // 重置重连状态
        _isReconnecting = false;
        _currentReconnectCount = 0;
        _lastReconnectTime = 0;

        // 释放Socket资源（闭环处理）
        if (_clientSocket != null)
        {
            try
            {
                if (_clientSocket.Connected)
                {
                    // 优雅关闭：先关闭发送/接收，再关闭Socket
                    _clientSocket.Shutdown(SocketShutdown.Both);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"TCP Socket关闭Shutdown异常：{ex.Message}");
            }
            finally
            {
                _clientSocket.Close();
                _clientSocket.Dispose();
                _clientSocket = null;
            }
        }

        // 重置状态
        _isSocketConnected = false;
        IsConnected = false;
        _logger.Log($"已断开TCP连接：{_defaultIp}:{_defaultPort}");
    }
    #endregion
}
#endregion