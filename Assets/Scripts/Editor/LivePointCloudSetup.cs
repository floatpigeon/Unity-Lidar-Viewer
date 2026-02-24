using UnityEditor;
using UnityEngine;

public class LivePointCloudSetup : EditorWindow
{
    [MenuItem("Tools/[Test] 配置实时雷达数据流 Demo (双缓冲)")]
    public static void SetupLiveDemo()
    {
        Shader shader = Shader.Find("Custom/PointCloudShader");
        if (shader == null)
        {
            Debug.LogError("[ERROR] Can't Found Shader 'Custom/PointCloudShader'。");
            return;
        }

        string matPath = "Assets/PointCloudMat.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, matPath);
        }
        else
        {
            mat.shader = shader;
        }

        GameObject manager = GameObject.Find("LiveLidarSystem");
        if (manager == null)
        {
            manager = new GameObject("LiveLidarSystem");
        }

        LivePointCloudRenderer renderer = manager.GetComponent<LivePointCloudRenderer>();
        if (renderer == null)
        {
            renderer = manager.AddComponent<LivePointCloudRenderer>();
        }
        renderer.pointMaterial = mat;

        LidarDataStreamMock mockStream = manager.GetComponent<LidarDataStreamMock>();
        if (mockStream == null)
        {
            mockStream = manager.AddComponent<LidarDataStreamMock>();
        }
        mockStream.rendererComponent = renderer;

        if (Camera.main != null)
        {
            Camera.main.transform.position = new Vector3(0, 10, -20);
            Camera.main.transform.LookAt(Vector3.zero);
        }

        Debug.Log("[INFO] 实时双缓冲渲染架构搭建完毕！请点击 Play 运行");
    }
}