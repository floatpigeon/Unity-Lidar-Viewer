using System.Threading;
using UnityEngine;

public class LidarDataStreamMock : MonoBehaviour
{
    public LivePointCloudRenderer rendererComponent;

    public int pointsPerFrame = 60000;
    public int scanRateHz = 15;

    private Thread networkThread;
    private bool isRunning = false;

    void Start()
    {
        if (rendererComponent == null)
        {
            rendererComponent = GetComponent<LivePointCloudRenderer>();
        }

        isRunning = true;
        networkThread = new Thread(NetworkReceiveLoop);
        networkThread.IsBackground = true;
        networkThread.Start();
    }

    private void NetworkReceiveLoop()
    {
        int frameDurationMs = 1000 / scanRateHz;

        float time = 0;

        while (isRunning)
        {
            for (int i = 0; i < pointsPerFrame; i++)
            {
                float angle = (i / (float)pointsPerFrame) * Mathf.PI * 2f;
                float radius = 5f + Mathf.Sin(angle * 10f + time * 5f) * 2f;

                float x = Mathf.Cos(angle) * radius;
                float y = Mathf.Sin(angle) * radius;
                float z = (i % 16) * 0.1f; // 模拟 16 线雷达的高度差

                Vector3 parsedPoint = new Vector3(x, z, y); // 注意坐标系 Y/Z 互换

                rendererComponent.AddPointFromNetworkThread(parsedPoint);
            }

            rendererComponent.MarkFrameComplete();

            time += 0.1f;

            Thread.Sleep(frameDurationMs);
        }
    }

    void OnDestroy()
    {
        isRunning = false;
        if (networkThread != null && networkThread.IsAlive)
        {
            networkThread.Join(100);
            networkThread.Abort();
        }
    }
}
