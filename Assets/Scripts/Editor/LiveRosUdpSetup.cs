using UnityEditor;
using UnityEngine;

public class LiveRosUdpSetup : EditorWindow
{
    [MenuItem("Tools/[RUN] 配置连接 ROS2 (UDP)")]
    public static void SetupRosUdpDemo()
    {
        GameObject manager = GameObject.Find("LiveLidarSystem");
        if (manager == null)
        {
            Debug.LogError("找不到 LiveLidarSystem 物体！");
            return;
        }

        LidarDataStreamMock mockStream = manager.GetComponent<LidarDataStreamMock>();
        if (mockStream != null)
        {
            DestroyImmediate(mockStream);
            Debug.Log("已移除本地的模拟点云发生器 (LidarDataStreamMock)");
        }

        UdpLidarReceiver udpReceiver = manager.GetComponent<UdpLidarReceiver>();
        if (udpReceiver == null)
        {
            udpReceiver = manager.AddComponent<UdpLidarReceiver>();
        }

        LivePointCloudRenderer renderer = manager.GetComponent<LivePointCloudRenderer>();
        udpReceiver.rendererComponent = renderer;
        udpReceiver.listenPort = 8080;

        if (Camera.main != null)
        {
            Camera.main.transform.position = new Vector3(0, 10, -20);
            Camera.main.transform.LookAt(Vector3.zero);
        }

        Debug.Log("[INFO] ROS2 UDP 连接已配置！端口: 8080");
    }
}