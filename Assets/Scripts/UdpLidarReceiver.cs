using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;

public class UdpLidarReceiver : MonoBehaviour
{
    [Header("接收设置")]
    public int listenPort = 8080;
    public LivePointCloudRenderer rendererComponent;

    private UdpClient udpClient;
    private Thread receiveThread;
    private bool isRunning = false;

    void Start()
    {
        if (rendererComponent == null)
        {
            rendererComponent = GetComponent<LivePointCloudRenderer>();
        }

        StartReceiver();
    }

    void StartReceiver()
    {
        try
        {
            udpClient = new UdpClient(listenPort);
            udpClient.Client.ReceiveBufferSize = 1024 * 1024;

            isRunning = true;

            receiveThread = new Thread(ReceiveDataLoop);
            receiveThread.IsBackground = true;
            receiveThread.Start();

            Debug.Log($"[UDP] 已启动，正在监听端口 {listenPort}");
        }
        catch (Exception e)
        {
            Debug.LogError($"[UDP] 启动失败: {e.Message}");
        }
    }

    private void ReceiveDataLoop()
    {
        IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);

        bool hasReceivedFirstPacket = false;
        int framePointsCounter = 0;
        int frameLogThrottle = 0;

        while (isRunning)
        {
            try
            {
                byte[] receiveBytes = udpClient.Receive(ref remoteEndPoint);

                if (!hasReceivedFirstPacket)
                {
                    Debug.Log($"[UDP] 成功接收到来自 {remoteEndPoint.Address} 的第一个数据包！网络大动脉已打通！");
                    hasReceivedFirstPacket = true;
                }

                if (receiveBytes.Length == 12)
                {
                    float x = BitConverter.ToSingle(receiveBytes, 0);
                    if (float.IsNaN(x))
                    {
                        rendererComponent.MarkFrameComplete();

                        frameLogThrottle++;
                        if (frameLogThrottle >= 150)
                        {
                            Debug.Log($"[UDP] 成功渲染一帧！该帧包含 {framePointsCounter} 个点");
                            frameLogThrottle = 0;
                        }
                        framePointsCounter = 0;
                        continue;
                    }
                }

                int totalFloats = receiveBytes.Length / 4;
                int totalPoints = totalFloats / 3;
                framePointsCounter += totalPoints;

                for (int i = 0; i < totalPoints; i++)
                {
                    int offset = i * 12;
                    float x = BitConverter.ToSingle(receiveBytes, offset);
                    float y = BitConverter.ToSingle(receiveBytes, offset + 4);
                    float z = BitConverter.ToSingle(receiveBytes, offset + 8);

                    rendererComponent.AddPointFromNetworkThread(new Vector3(x, z, y));
                }
            }
            catch (SocketException e)
            {
                if (isRunning)
                    Debug.LogWarning($"[UDP] Socket 异常: {e.Message}");
            }
            catch (Exception e)
            {
                if (isRunning)
                    Debug.LogError($"[UDP] 解析异常: {e.Message}");
            }
        }
    }

    void OnDestroy()
    {
        isRunning = false;

        if (udpClient != null)
        {
            udpClient.Close();
        }

        if (receiveThread != null && receiveThread.IsAlive)
        {
            receiveThread.Join(200);
            if (receiveThread.IsAlive)
            {
                receiveThread.Abort();
            }
        }
    }
}
