using TMPro;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class GlobalLights
{
    private static int mainLightColor     = Shader.PropertyToID("_MainLightColor");
    private static int mainLightDirection = Shader.PropertyToID("_MainLightDirection");

    //基础着色路径灯光数量，forward似乎并没有想象中的不堪，只能支持4盏灯光
    //至少在3060下，十几盏还是轻轻松松的
    private const int ADDITIONAL_MAX_LIGHT = 1024;

    private static int _AdditionalLightsCount     = Shader.PropertyToID("_AdditionalLightsCount");
    private static int _AdditionalLightsPosition  = Shader.PropertyToID("_AdditionalLightsPosition");
    private static int _AdditionalLightsColor     = Shader.PropertyToID("_AdditionalLightsColor");
    private static int _AdditionalLightsDirection = Shader.PropertyToID("_AdditionalLightsDirection");
    private static int _AdditionalLightsAttention = Shader.PropertyToID("_AdditionalLightsAttention");

    private Vector4[] m_AdditionalLightsPosition  = null;
    private Vector4[] m_AdditionalLightsColor     = null;
    private Vector4[] m_AdditionalLightsDirection = null;
    private Vector4[] m_AdditionalLightsAttention = null;

    private GraphicsBuffer graphicsBuffer1 = null;
    private GraphicsBuffer graphicsBuffer2 = null;
    private GraphicsBuffer graphicsBuffer3 = null;
    private GraphicsBuffer graphicsBuffer4 = null;

    private int maxLightCount     = 0;
    private int maxLightCountMark = 0;

    //TODO:光的强度等等属性应该也发过去
    public void Setup(ScriptableRenderContext context, RenderingData data)
    {
        CommandBuffer cmdBuffer = data.cmdBuffer;
        SetLightCount(data);
        SetLightKeyWord(data);
        SetMainLightProperties(cmdBuffer, data);
        SetAdditionalLightProperties(cmdBuffer, data);
        CustomRenderPipeline.ExecuteBuffer(cmdBuffer);
    }

    public void SetLightCount(RenderingData data)
    {
        HighShadingPath highShadingPath = data.highShadingPath;
        maxLightCountMark = maxLightCount;
        switch (highShadingPath)
        {
            case HighShadingPath.None:
                maxLightCount = ADDITIONAL_MAX_LIGHT;
                break;

            case HighShadingPath.Tiled:
                maxLightCount = TiledLight.TILED_SHADING_MAX_LIGHTCOUNT;
                break;

            //case HighShadingPath.Clustered: break;
            default: break;
        }

        bool mark = maxLightCountMark < maxLightCount;
        if (mark)
        {
            m_AdditionalLightsPosition  = new Vector4[maxLightCount];
            m_AdditionalLightsColor     = new Vector4[maxLightCount];
            m_AdditionalLightsDirection = new Vector4[maxLightCount];
            m_AdditionalLightsAttention = new Vector4[maxLightCount];
            if (graphicsBuffer1 != null)
            {
                graphicsBuffer1.Dispose();
                graphicsBuffer2.Dispose();
                graphicsBuffer3.Dispose();
                graphicsBuffer4.Dispose();
                graphicsBuffer1 = null;
                graphicsBuffer2 = null;
                graphicsBuffer3 = null;
                graphicsBuffer4 = null;
            }

            if (graphicsBuffer1 == null)
            {
                graphicsBuffer1 =
                    new GraphicsBuffer(GraphicsBuffer.Target.Structured, maxLightCount, sizeof(float) * 4);
                graphicsBuffer2 =
                    new GraphicsBuffer(GraphicsBuffer.Target.Structured, maxLightCount, sizeof(float) * 4);
                graphicsBuffer3 =
                    new GraphicsBuffer(GraphicsBuffer.Target.Structured, maxLightCount, sizeof(float) * 4);
                graphicsBuffer4 =
                    new GraphicsBuffer(GraphicsBuffer.Target.Structured, maxLightCount, sizeof(float) * 4);
            }
        }
    }

    public void SetLightKeyWord(RenderingData data)
    {
        HighShadingPath highShadingPath = data.highShadingPath;
        switch (highShadingPath)
        {
            case HighShadingPath.None:
                maxLightCount = ADDITIONAL_MAX_LIGHT;
                Shader.DisableKeyword("TILED_SHADING");
                break;

            case HighShadingPath.Tiled:
                maxLightCount = TiledLight.TILED_SHADING_MAX_LIGHTCOUNT;
                Shader.EnableKeyword("TILED_SHADING");
                break;

            //case HighShadingPath.Clustered: break;
            default: break;
        }
    }

    public void SetMainLightProperties(CommandBuffer cmdBuffer, RenderingData data)
    {
        if (!data.lightingData.hasMainLight)
        {
            cmdBuffer.SetGlobalVector(mainLightColor,     Vector4.zero);
            cmdBuffer.SetGlobalVector(mainLightDirection, Vector4.zero);
            return;
        }

        int     index     = data.lightingData.mainLightIndex;
        Light   mainLight = data.lightingData.lights[index].light;
        Vector4 color     = data.lightingData.lights[index].finalColor;
        cmdBuffer.SetGlobalVector(mainLightColor,     color);
        cmdBuffer.SetGlobalVector(mainLightDirection, mainLight.transform.forward);
    }

    //TODO：使用指针优化VisiableLight的访问
    public void SetAdditionalLightProperties(CommandBuffer cmdBuffer, RenderingData data)
    {
        int lightCount     = 0;
        int mainLightIndex = data.lightingData.mainLightIndex;
        var visiableLights = data.lightingData.lights;
        for (int i = 0; i < visiableLights.Length && lightCount < maxLightCount; i++)
        {
            if (i == mainLightIndex)
                continue;
            Light   light     = visiableLights[i].light;
            Vector4 color     = Vector4.one;
            Vector4 position  = Vector4.zero;
            Vector4 dir       = Vector4.zero;
            Vector4 attention = Vector4.one;
            switch (light.type)
            {
                case LightType.Directional:
                    //为z轴
                    position    = -visiableLights[i].localToWorldMatrix.GetColumn(2);
                    position.w  = 0;
                    attention.x = 0;
                    break;
                case LightType.Point:
                    position    = visiableLights[i].localToWorldMatrix.GetColumn(3);
                    position.w  = visiableLights[i].range;
                    attention.y = visiableLights[i].range * visiableLights[i].range;
                    break;
                case LightType.Spot:
                    position   = visiableLights[i].localToWorldMatrix.GetColumn(3);
                    position.w = 1;
                    dir        = -visiableLights[i].localToWorldMatrix.GetColumn(2);
                    dir.w      = visiableLights[i].range;
                    //计算Angle衰减
                    float innerCos = Mathf.Cos(Mathf.Deg2Rad * light.innerSpotAngle * 0.5f);
                    float outerCos = Mathf.Cos(Mathf.Deg2Rad * light.spotAngle      * 0.5f);
                    attention.y = visiableLights[i].range * visiableLights[i].range;
                    float a = 1         / Mathf.Max(innerCos - outerCos, 0.001f);
                    float b = -outerCos * a;
                    attention.z = a;
                    attention.w = b;
                    break;
                default:
                    break;
            }

            color                                   = visiableLights[i].finalColor;
            m_AdditionalLightsColor[lightCount]     = color;
            m_AdditionalLightsPosition[lightCount]  = position;
            m_AdditionalLightsDirection[lightCount] = dir;
            m_AdditionalLightsAttention[lightCount] = attention;
            lightCount++;
        }

        cmdBuffer.SetGlobalInt(_AdditionalLightsCount, lightCount);

        cmdBuffer.SetBufferData(graphicsBuffer1, m_AdditionalLightsPosition);
        cmdBuffer.SetBufferData(graphicsBuffer2, m_AdditionalLightsColor);
        cmdBuffer.SetBufferData(graphicsBuffer3, m_AdditionalLightsDirection);
        cmdBuffer.SetBufferData(graphicsBuffer4, m_AdditionalLightsAttention);
        cmdBuffer.SetGlobalBuffer(_AdditionalLightsPosition,  graphicsBuffer1);
        cmdBuffer.SetGlobalBuffer(_AdditionalLightsColor,     graphicsBuffer2);
        cmdBuffer.SetGlobalBuffer(_AdditionalLightsDirection, graphicsBuffer3);
        cmdBuffer.SetGlobalBuffer(_AdditionalLightsAttention, graphicsBuffer4);
        // cmdBuffer.SetGlobalVectorArray(_AdditionalLightsPosition,  m_AdditionalLightsPosition);
        // cmdBuffer.SetGlobalVectorArray(_AdditionalLightsColor,     m_AdditionalLightsColor);
        // cmdBuffer.SetGlobalVectorArray(_AdditionalLightsDirection, m_AdditionalLightsDirection);
        // cmdBuffer.SetGlobalVectorArray(_AdditionalLightsAttention, m_AdditionalLightsAttention);
    }

    public void Dispose()
    {
        if (graphicsBuffer1 != null)
        {
            graphicsBuffer1.Dispose();
            graphicsBuffer2.Dispose();
            graphicsBuffer3.Dispose();
            graphicsBuffer4.Dispose();
            graphicsBuffer1 = null;
            graphicsBuffer2 = null;
            graphicsBuffer3 = null;
            graphicsBuffer4 = null;
        }
    }
}