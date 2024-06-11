using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

//TODO:Tiled SHading优化
//TODO：延迟着色优化
//TODO：MSAA支持
//TODO：抗锯齿支持
public class CustomRenderPipeline : RenderPipeline
{
    internal static RTHandleResourcePool    RTHandlePool = new RTHandleResourcePool();
    private static  ScriptableRenderContext Context;

    private CustomRenderPipelineAsset asset;
    private CustomRenderer            renderer;
    private RenderingData             renderingData;

    public CustomRenderPipeline(CustomRenderPipelineAsset asset)
    {
        GraphicsSettings.useScriptableRenderPipelineBatching = true;
        GraphicsSettings.lightsUseLinearIntensity            = true;

        this.asset    = asset;
        renderer      = new CustomRenderer(asset);
        renderingData = new RenderingData();
    }

    protected override void Render(ScriptableRenderContext context, Camera[] cameras)
    {
        CustomRenderPipeline.Context = context;
        RenderCamera(context, cameras.ToList());
    }

    private void RenderCamera(ScriptableRenderContext context, List<Camera> camera)
    {
        for (int i = 0; i < camera.Count; i++)
        {
            RenderSingleCamera(context, camera[i]);
        }
    }

    private void RenderSingleCamera(ScriptableRenderContext context, Camera camera)
    {
        renderingData.camera          = camera;
        renderingData.renderer        = renderer;
        renderingData.baseShadingPath = asset.baseShadingPath;
        renderingData.highShadingPath = asset.highShadingPath;
        if (!InitializeCameraData(context, renderingData))
            return;
        if (!InitializeShadowData(context, renderingData))
            return;
        if (!Culling(context, renderingData))
            return;
        if (!InitializeLightData(context, renderingData))
            return;


        RTHandles.SetReferenceSize(renderingData.cameraData.cameraTargetColorDescriptor.width,
                                   renderingData.cameraData.cameraTargetColorDescriptor.height);


        //开始执行
        renderer.RendererBegin(context, renderingData);
        renderer.SetRenderPass(renderingData);
        renderer.Render(context, renderingData);
        //再来个渲染结束调用，需要清除上一个的rt？？？
        renderer.RendererEnd(context, renderingData);
    }

    private bool Culling(ScriptableRenderContext context, RenderingData renderingData)
    {
        Camera camera = renderingData.camera;
        //p为剔除需要的参数列表
        if (!camera.TryGetCullingParameters(out ScriptableCullingParameters p))
            return false;

        //使用context执行剔除
        p.shadowDistance             = Mathf.Min(renderingData.shadowData.maxShadowDistance, camera.farClipPlane);
        renderingData.cullingResults = context.Cull(ref p);
        return true;
    }

    protected bool InitializeCameraData(ScriptableRenderContext context, RenderingData renderingData)
    {
        var camera     = renderingData.camera;
        var cameraData = renderingData.cameraData;
        cameraData.resolution = new Vector2Int(camera.pixelWidth, camera.pixelHeight);

        cameraData.cameraTargetColorDescriptor = CreateCameraTargetColorDescriptor(camera);
        cameraData.cameraTargetDepthDescriptor = CreateCameraTargetDepthDescriptor(camera);
        return true;
    }

    private bool InitializeLightData(ScriptableRenderContext context, RenderingData renderingData)
    {
        var lights         = renderingData.cullingResults.visibleLights;
        var mainLightIndex = -1;
        for (int i = 0; i < lights.Length; i++)
        {
            bool isValid            = mainLightIndex      != -1;
            bool isDirectionalLight = lights[i].lightType == LightType.Directional;
            if (!isValid && isDirectionalLight ||
                isValid && isDirectionalLight &&
                lights[i].light.intensity >= lights[mainLightIndex].light.intensity)
            {
                mainLightIndex = i;
            }
        }

        if (mainLightIndex == -1)
        {
            Debug.LogWarning("Can't Find MainLight!");
            renderingData.lightingData.mainLightIndex    = -1;
            renderingData.lightingData.mainLight         = null;
            this.renderingData.lightingData.hasMainLight = false;
            return true;
        }

        renderingData.lightingData.lights            = lights;
        this.renderingData.lightingData.hasMainLight = true;
        renderingData.lightingData.mainLightIndex    = mainLightIndex;
        renderingData.lightingData.mainLight         = lights[mainLightIndex].light;
        return true;
    }

    private bool InitializeShadowData(ScriptableRenderContext context, RenderingData renderingData)
    {
        var shadowData     = renderingData.shadowData;
        var shadowSettings = asset.shadowsSettings;
        shadowData.shadowmapSize     = (int)shadowSettings.shadowmapSize;
        shadowData.maxShadowDistance = shadowSettings.maxShadowDistance;
        shadowData.cascadeCount      = shadowSettings.cascadeCount;

        shadowData.cascadeRatios = new Vector3(shadowSettings.cascadeRatio1, shadowSettings.cascadeRatio2,
                                               shadowSettings.cascadeRatio3);

        shadowData.cascadeBlend = shadowSettings.cascadeBlend;
        shadowData.distanceFade = shadowSettings.distanceFade;
        shadowData.cascadeFade  = shadowSettings.cascadeFade;

        shadowData.constantBias = shadowSettings.constantBias;
        shadowData.slopeBias    = shadowSettings.slopeBias;
        shadowData.normalBias   = shadowSettings.normalBias;

        shadowData.softShadow = shadowSettings.softShadow;
        shadowData.pcfFilter  = shadowSettings.pcfFilter;
        shadowData.softness   = shadowSettings.softness;
        return true;
    }

    //TODO:SceneView的RT不是空，对于color附件来说，描述符的depthbit应该为0，否则会出问题，不知道背后什么情况
    public static RenderTextureDescriptor CreateCameraTargetColorDescriptor(Camera camera)
    {
        // URP里面支持以低分辨率的方式进行渲染
        // 然后blit成原生分辨率
        int                     renderScale  = 1;
        int                     scaledWidth  = (int)((float)camera.pixelWidth  * renderScale);
        int                     scaledHeight = (int)((float)camera.pixelHeight * renderScale);
        RenderTextureDescriptor desc         = new RenderTextureDescriptor();
        desc           = new RenderTextureDescriptor(camera.pixelWidth, camera.pixelHeight);
        desc.dimension = TextureDimension.Tex2D;
        desc.width     = scaledWidth;
        desc.height    = scaledHeight;
        //根据是否启用hdr决定
        desc.graphicsFormat     = SystemInfo.GetGraphicsFormat(DefaultFormat.LDR);
        desc.sRGB               = QualitySettings.activeColorSpace == ColorSpace.Linear;
        desc.depthStencilFormat = GraphicsFormat.None;
        desc.depthBufferBits    = 0;
        desc.msaaSamples        = 1;
        //对于depth应该关掉,color应该开启
        desc.useMipMap = true;
        // Make sure dimension is non zero
        desc.width  = Mathf.Max(1, desc.width);
        desc.height = Mathf.Max(1, desc.height);

        desc.enableRandomWrite = false;
        desc.bindMS            = false;
        desc.useDynamicScale   = camera.allowDynamicResolution;
        return desc;
    }

    public static RenderTextureDescriptor CreateCameraTargetDepthDescriptor(Camera camera)
    {
        //TOOD：考虑缩放分辨率的问题
        int                     renderScale  = 1;
        int                     scaledWidth  = (int)((float)camera.pixelWidth  * renderScale);
        int                     scaledHeight = (int)((float)camera.pixelHeight * renderScale);
        RenderTextureDescriptor desc         = new RenderTextureDescriptor();
        desc           = new RenderTextureDescriptor(camera.pixelWidth, camera.pixelHeight);
        desc.dimension = TextureDimension.Tex2D;
        desc.width     = scaledWidth;
        desc.height    = scaledHeight;
        //根据是否启用hdr决定
        desc.graphicsFormat = GraphicsFormat.None;
        //深度为24位，同时支持模板附件，
        desc.depthStencilFormat = GraphicsFormat.D24_UNorm_S8_UInt;
        desc.depthBufferBits    = 32;
        desc.msaaSamples        = 1;
        //对于depth应该关掉,color应该开启
        desc.useMipMap = false;
        // Make sure dimension is non zero
        desc.width  = Mathf.Max(1, desc.width);
        desc.height = Mathf.Max(1, desc.height);

        desc.enableRandomWrite = false;
        desc.bindMS            = false;
        desc.useDynamicScale   = camera.allowDynamicResolution;
        return desc;
    }

    public static void BeginSample(CommandBuffer buffer)
    {
        buffer.BeginSample(buffer.name);
    }

    public static void BeginSample(CommandBuffer buffer, string bufferName)
    {
        buffer.BeginSample(bufferName);
        Context.ExecuteCommandBuffer(buffer);
        buffer.Clear();
    }

    public static void EndSample(CommandBuffer buffer)
    {
        buffer.EndSample(buffer.name);
    }

    public static void EndSample(CommandBuffer buffer, string bufferName)
    {
        buffer.EndSample(bufferName);
        Context.ExecuteCommandBuffer(buffer);
        buffer.Clear();
    }

    public static void ExecuteBuffer(CommandBuffer buffer)
    {
        Context.ExecuteCommandBuffer(buffer);
        buffer.Clear();
    }

    public static void Submit()
    {
        Context.Submit();
    }

    public static void Submit(CommandBuffer buffer)
    {
        Context.ExecuteCommandBuffer(buffer);
        buffer.Clear();
        Context.Submit();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        renderer?.Dispose();
    }
}


//FUBZTOcz/EVeW1JAErWYd46Tbb/cPJ80l5jyuidYAIQ=123