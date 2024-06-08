using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class TiledLightCullingPass : CustomRenderPass
{
    private static int _RWTiledLightCount    = Shader.PropertyToID("_RWTiledLightCount");
    private static int _RWTiledLightIndex    = Shader.PropertyToID("_RWTiledLightIndex");
    private static int _TiledLightCountArray = Shader.PropertyToID("_TiledLightCountArray");
    private static int _TiledLightIndexArray = Shader.PropertyToID("_TiledLightIndexArray");
    private static int _TiledLightCount      = Shader.PropertyToID("_TiledLightCount");
    private static int _TiledLightIndex      = Shader.PropertyToID("_TiledLightIndex");
    private static int _CameraTile           = Shader.PropertyToID("_CameraTile");
    private static int _CameraLeftBottom     = Shader.PropertyToID("_CameraLeftBottom");

    private ComputeBuffer m_TiledLightCount;
    private ComputeBuffer m_TiledLightIndex;
    private ComputeShader computeShader;
    private CommandBuffer cmdBuffer;

    private uint[]  arrayCount  = null;
    private uint[]  arrayIndex  = null;
    private float[] arrayCount1 = null;
    private float[] arrayIndex1 = null;

    private Vector2 markTile;
    private Vector4 m_CameraTile       = Vector4.zero;
    private Vector4 m_CameraLeftBottom = Vector4.zero;


    public TiledLightCullingPass()
    {
        passName      = "TiledLightCullingPass";
        cmdBuffer     = new CommandBuffer { name = passName };
        computeShader = Resources.Load<ComputeShader>("TiledLightCulling");
    }

    public override void Setup(ScriptableRenderContext context, RenderingData data)
    {
        CustomRenderPipeline.ExecuteBuffer(cmdBuffer);
    }

    public override void Execute(ScriptableRenderContext context, RenderingData data)
    {
        int tileNumX = Mathf.CeilToInt((float)data.camera.pixelWidth  / TiledLight.TILE_PIXEL_NUM_X);
        int tileNumY = Mathf.CeilToInt((float)data.camera.pixelHeight / TiledLight.TILE_PIXEL_NUM_Y);

        int index = computeShader.FindKernel("CSMain");

        float near   = data.camera.nearClipPlane;
        float aspect = data.camera.aspect;
        //unity使用垂直fov
        float fov2   = data.camera.fieldOfView         / 2;
        float height = Mathf.Tan(Mathf.Deg2Rad * fov2) * near * 2;
        float width  = height                          * aspect;

        float tileWidth  = width  / ((float)data.camera.pixelWidth  / TiledLight.TILE_PIXEL_NUM_X);
        float tileHeight = height / ((float)data.camera.pixelHeight / TiledLight.TILE_PIXEL_NUM_Y);
        bool  mark       = (int)markTile.x * (int)markTile.y < tileNumX * tileNumY;

        m_CameraTile.x = tileWidth;
        m_CameraTile.y = tileHeight;
        if (mark)
        {
            markTile.x = tileNumX;
            markTile.y = tileNumY;
        }

        m_CameraTile.z     = tileNumX;
        m_CameraTile.w     = tileNumY;
        m_CameraLeftBottom = new Vector4(-width / 2, -height / 2, -near);

        cmdBuffer.SetComputeVectorParam(computeShader, _CameraTile,       m_CameraTile);
        cmdBuffer.SetComputeVectorParam(computeShader, _CameraLeftBottom, m_CameraLeftBottom);
        cmdBuffer.SetGlobalVector(_CameraTile,       m_CameraTile);
        cmdBuffer.SetGlobalVector(_CameraLeftBottom, m_CameraLeftBottom);
        int tileCount = tileNumX * tileNumY;

        if (m_TiledLightCount != null && mark)
        {
            m_TiledLightCount.Dispose();
            m_TiledLightCount = null;
        }

        if (m_TiledLightCount == null)
        {
            arrayCount        = new uint[tileCount];
            arrayCount1       = new float[tileCount];
            m_TiledLightCount = new ComputeBuffer(tileCount, sizeof(uint));
        }

        if (m_TiledLightIndex != null && mark)
        {
            m_TiledLightIndex.Dispose();
            m_TiledLightIndex = null;
        }

        if (m_TiledLightIndex == null)
        {
            arrayIndex        = new uint[tileCount  * TiledLight.TILE_MAX_LIGHTCOUNT];
            arrayIndex1       = new float[tileCount * TiledLight.TILE_MAX_LIGHTCOUNT];
            m_TiledLightIndex = new ComputeBuffer(tileCount, sizeof(uint) * TiledLight.TILE_MAX_LIGHTCOUNT);
        }

        computeShader.SetBuffer(index, _RWTiledLightCount, m_TiledLightCount);
        computeShader.SetBuffer(index, _RWTiledLightIndex, m_TiledLightIndex);

        cmdBuffer.DispatchCompute(computeShader, index, tileNumX, tileNumY, 1);

        cmdBuffer.SetGlobalBuffer(_TiledLightCount, m_TiledLightCount);
        cmdBuffer.SetGlobalBuffer(_TiledLightIndex, m_TiledLightIndex);

        ComputeBufferReadBack();
        CustomRenderPipeline.ExecuteBuffer(cmdBuffer);
    }

    public override void Dispose()
    {
        if (m_TiledLightCount != null)
        {
            m_TiledLightCount.Dispose();
        }

        if (m_TiledLightIndex != null)
        {
            m_TiledLightIndex.Dispose();
        }
    }

    public void ComputeBufferReadBack()
    {
        int tileCount = (int)(m_CameraTile.z * m_CameraTile.w);
        try
        {
            m_TiledLightCount.GetData(arrayCount);
            m_TiledLightIndex.GetData(arrayIndex);

            for (int i = 0; i < arrayCount.Length; i++)
            {
                arrayCount[i] = 10;
            }

            for (int i = 0; i < arrayIndex.Length; i++)
            {
                arrayIndex[i] = 10;
            }

            // cmdBuffer.SetGlobalFloatArray(_TiledLightCountArray, arrayCount1);
            // cmdBuffer.SetGlobalFloatArray(_TiledLightIndexArray, arrayIndex1);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }
}