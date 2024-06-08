using UnityEngine;
using UnityEngine.Rendering;
using ShadowData = RenderingData.ShadowData;

public class MainLightShadowCasterPass : CustomRenderPass
{
    //TODO:实现透明物体的的阴影效果
    private CommandBuffer cmdBuffer;

    private const int maxAtlasCount    = 2;
    private const int maxCascadesCount = 4;

    private static string[] SoftShadowKeyword = { "_NONE", "_PCF", "_VSM", "_PCSS" };
    private static string[] PCFFilterKeyword  = { "_NONE", "_PCF3x3", "_PCF5x5", "_PCF7x7", "_PCFRandom" };
    private static string[] BlendKeyword      = { "_NONE", "_CASCADE_BLEND_SOFT", "_CASCADE_BLEND_DITHER" };

    private static int fadeParamId = Shader.PropertyToID("_FadeParam");
    private static int softParamId = Shader.PropertyToID("_SoftParam");

    private static int mainLightShadowParamId    = Shader.PropertyToID("_MainLightShadowParam");
    private static int mainLightShadowTextureId  = Shader.PropertyToID("_MainLightShadowTexture");
    private static int mainLightShadowMatricesId = Shader.PropertyToID("_MainLightShadowMatrices");

    private static int cascadeCountId          = Shader.PropertyToID("_CascadeCount");
    private static int cascadeNormalBiasId     = Shader.PropertyToID("_CascadeNormalBias");
    private static int cascadeCullingSpheresId = Shader.PropertyToID("_CascadeCullingSpheres");

    private RTHandle emptyLightShadowTexture = null;
    private RTHandle mainLightShadowTexture  = null;

    private float[]     cascadeNormalBias       = new float[maxCascadesCount];
    private Vector4[]   cascadeCullingSpheres   = new Vector4[maxCascadesCount];
    private Matrix4x4[] mainLightShadowMatrices = new Matrix4x4[maxCascadesCount];


    private bool isEmpty = true;

    public MainLightShadowCasterPass()
    {
        passName  = "MainLightShadowCasterPass";
        cmdBuffer = new CommandBuffer() { name = passName };
    }

    public override void Setup(ScriptableRenderContext context, RenderingData data)
    {
        if (!data.lightingData.hasMainLight)
        {
            isEmpty = true;
        }
        else
        {
            int   mainLightIndex = data.lightingData.mainLightIndex;
            Light mainLight      = data.cullingResults.visibleLights[mainLightIndex].light;
            data.shadowData.shadowNearPlane = mainLight.shadowNearPlane;
            isEmpty                         = mainLight.shadowStrength <= 0 || mainLight.shadows == LightShadows.None;
            int textureSize = data.shadowData.shadowmapSize;

            ShadowUtils.ShadowRTReAllocateIfNeeded(ref emptyLightShadowTexture, 1, 1, 16,
                                                   1, 0, "_EmptyLightShadowTexture");
            ShadowUtils.ShadowRTReAllocateIfNeeded(ref mainLightShadowTexture, textureSize, textureSize,
                                                   32, 1, 0, "_MainLightShadowTexture");
            //如果没有合适的阴影投射物同样不执行ShadowPass
            isEmpty |= !data.cullingResults.GetShadowCasterBounds(mainLightIndex, out Bounds bounds);
        }

        if (isEmpty)
            SetupAttachments(emptyLightShadowTexture, emptyLightShadowTexture);
        else
            SetupAttachments(mainLightShadowTexture, mainLightShadowTexture);

        SetupClearFlag(ClearFlag.Depth);
    }

    public override void Execute(ScriptableRenderContext context, RenderingData data)
    {
        CustomRenderPipeline.BeginSample(cmdBuffer, passName);

        if (isEmpty)
        {
            RenderEmpty(context, data);
        }
        else
        {
            RenderShadows(context, data);
        }

        CustomRenderPipeline.EndSample(cmdBuffer, passName);
    }

    public override void Dispose()
    {
    }

    void RenderEmpty(ScriptableRenderContext context, RenderingData data)
    {
        cmdBuffer.SetGlobalTexture(mainLightShadowTextureId, emptyLightShadowTexture);
    }

    void RenderShadows(ScriptableRenderContext context, RenderingData data)
    {
        var            shadowData     = data.shadowData;
        int            mainLightIndex = data.lightingData.mainLightIndex;
        CullingResults cullingResults = data.cullingResults;
        int            textureSize    = shadowData.shadowmapSize;
        var shadowDrawingSettings =
            new ShadowDrawingSettings(cullingResults, mainLightIndex, BatchCullingProjectionType.Orthographic);
        //这些偏移之类的数据是可以直接从Light中读取的
        //light.shadowBias
        cmdBuffer.SetGlobalDepthBias(shadowData.constantBias, shadowData.slopeBias);
        //CSM渲染
        for (int i = 0; i < shadowData.cascadeCount; i++)
        {
            cullingResults.ComputeDirectionalShadowMatricesAndCullingPrimitives(mainLightIndex, i,
                                                                                shadowData.cascadeCount,
                                                                                shadowData.cascadeRatios, textureSize,
                                                                                shadowData.shadowNearPlane,
                                                                                out Matrix4x4 viewMatrix,
                                                                                out Matrix4x4 projectionMatrix,
                                                                                out ShadowSplitData splitData);

            //从较大级联中剔除较小级联中部分的阴影投射物
            //splitData.shadowCascadeBlendCullingFactor=1;
            shadowDrawingSettings.splitData = splitData;
            Vector4 cullingSphere = splitData.cullingSphere;
            //使用纹素大小作为normalBias的参考之一
            float texelSize = 2 * cullingSphere.w * 1.414f / textureSize;
            cullingSphere.w          *= cullingSphere.w;
            cascadeNormalBias[i]     =  texelSize;
            cascadeCullingSpheres[i] =  cullingSphere;
            Vector2 offset = SetTileViewport(i, textureSize);
            mainLightShadowMatrices[i] = ConvertToAtlasMatrix(projectionMatrix * viewMatrix, offset);
            cmdBuffer.SetViewProjectionMatrices(viewMatrix, projectionMatrix);
            CustomRenderPipeline.ExecuteBuffer(cmdBuffer);
            context.DrawShadows(ref shadowDrawingSettings);
        }

        //是否启用软阴影也可以从Light的属性中读取
        SetSoftShadowKeyword(shadowData);
        SetFadeProperties(shadowData);
        SetCascadeProperties(shadowData);
        Light mainLight = data.lightingData.mainLight;
        cmdBuffer.SetGlobalTexture(mainLightShadowTextureId, mainLightShadowTexture);
        cmdBuffer.SetGlobalVector(mainLightShadowParamId, new Vector4(mainLight.shadowStrength,
                                                                      shadowData.shadowmapSize,
                                                                      1.0f / shadowData.shadowmapSize, 0));
        //恢复正常设置
        cmdBuffer.SetGlobalDepthBias(0, 0);
        context.SetupCameraProperties(data.camera);
    }

    Vector2 SetTileViewport(int index, float tileSize)
    {
        tileSize = tileSize / (maxAtlasCount);
        Vector2 offset = new Vector2(index      % maxAtlasCount, index / maxAtlasCount);
        cmdBuffer.SetViewport(new Rect(offset.x * tileSize, offset.y   * tileSize, tileSize, tileSize));
        return offset;
    }

    Matrix4x4 ConvertToAtlasMatrix(Matrix4x4 pv, Vector2 offset)
    {
        if (SystemInfo.usesReversedZBuffer)
        {
            pv.m20 = -pv.m20;
            pv.m21 = -pv.m21;
            pv.m22 = -pv.m22;
            pv.m23 = -pv.m23;
        }

        Matrix4x4 scale = Matrix4x4.identity;
        scale.m00 = 0.25f;
        scale.m11 = 0.25f;
        scale.m22 = 0.5f;

        Matrix4x4 translate = Matrix4x4.identity;
        translate.m03 = offset.x * 0.5f + 0.25f;
        translate.m13 = offset.y * 0.5f + 0.25f;
        translate.m23 = 0.5f;

        return translate * scale * pv;
    }

    void SetSoftShadowKeyword(ShadowData shadowData)
    {
        for (int i = 2; i < SoftShadowKeyword.Length; i++)
        {
            Shader.DisableKeyword(SoftShadowKeyword[i]);
        }

        for (int i = 1; i < PCFFilterKeyword.Length; i++)
        {
            Shader.DisableKeyword(PCFFilterKeyword[i]);
        }

        switch (shadowData.softShadow)
        {
            case SoftShadow.None:
                break;
            case SoftShadow.PCF:

                if (shadowData.softShadow != SoftShadow.None)
                {
                    Shader.EnableKeyword(PCFFilterKeyword[(int)shadowData.pcfFilter]);
                }

                break;
            case SoftShadow.PCSS:
                cmdBuffer.SetGlobalVector(softParamId, new Vector4(shadowData.softness, 0));
                Shader.EnableKeyword(SoftShadowKeyword[(int)shadowData.softShadow]);
                break;
            default:
                Shader.EnableKeyword(SoftShadowKeyword[(int)shadowData.softShadow]);
                break;
        }

        for (int i = 1; i < BlendKeyword.Length; i++)
        {
            Shader.EnableKeyword(BlendKeyword[(int)shadowData.cascadeBlend]);
        }
    }

    void SetFadeProperties(ShadowData shadowData)
    {
        cmdBuffer.SetGlobalVector(fadeParamId, new Vector4(1 / shadowData.maxShadowDistance,
                                                           1 / shadowData.distanceFade, 1 / shadowData.cascadeFade,
                                                           shadowData.maxShadowDistance));
    }

    void SetCascadeProperties(ShadowData shadowData)
    {
        cmdBuffer.SetGlobalInt(cascadeCountId, shadowData.cascadeCount);
        cmdBuffer.SetGlobalFloatArray(cascadeNormalBiasId, cascadeNormalBias);
        cmdBuffer.SetGlobalVectorArray(cascadeCullingSpheresId, cascadeCullingSpheres);
        cmdBuffer.SetGlobalMatrixArray(mainLightShadowMatricesId, mainLightShadowMatrices);
    }
}