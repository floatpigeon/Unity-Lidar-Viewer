using UnityEngine;
using Unity.Collections;
using System.Threading;

public class LivePointCloudRenderer : MonoBehaviour
{
    [Header("渲染设置")]
    public Material pointMaterial;
    public int maxPointsPerFrame = 300000;

    private NativeArray<Vector3> bufferA;
    private NativeArray<Vector3> bufferB;

    private bool isWritingToA = true;

    private int pointsWritten = 0;
    private volatile bool frameReadyToSwap = false;

    private ComputeBuffer pointBuffer;
    private int pointsToRender = 0;

    void Awake()
    {
        bufferA = new NativeArray<Vector3>(maxPointsPerFrame, Allocator.Persistent);
        bufferB = new NativeArray<Vector3>(maxPointsPerFrame, Allocator.Persistent);

        pointBuffer = new ComputeBuffer(maxPointsPerFrame, 12);
        if (pointMaterial != null)
        {
            pointMaterial.SetBuffer("_PointBuffer", pointBuffer);
        }
    }

    void Update()
    {
        if (frameReadyToSwap)
        {
            NativeArray<Vector3> readyBuffer = isWritingToA ? bufferA : bufferB;
            pointsToRender = pointsWritten;

            pointBuffer.SetData(readyBuffer, 0, 0, pointsToRender);

            isWritingToA = !isWritingToA;
            pointsWritten = 0;
            frameReadyToSwap = false;
        }
    }

    public void AddPointFromNetworkThread(Vector3 point)
    {
        if (!bufferA.IsCreated || !bufferB.IsCreated || pointsWritten >= maxPointsPerFrame) return;

        if (isWritingToA)
        {
            bufferA[pointsWritten] = point;
        }
        else
        {
            bufferB[pointsWritten] = point;
        }
        pointsWritten++;
    }

    public void MarkFrameComplete()
    {
        frameReadyToSwap = true;
    }

    void OnRenderObject()
    {
        if (pointBuffer != null && pointMaterial != null && pointsToRender > 0)
        {
            pointMaterial.SetPass(0);
            Graphics.DrawProceduralNow(MeshTopology.Points, pointsToRender);
        }
    }

    void OnDestroy()
    {
        if (bufferA.IsCreated) bufferA.Dispose();
        if (bufferB.IsCreated) bufferB.Dispose();

        if (pointBuffer != null)
        {
            pointBuffer.Release();
            pointBuffer = null;
        }
    }
}


