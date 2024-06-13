using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public class CustomRenderer
{
    private const string        bufferName = "CustomRenderer";
    private       CommandBuffer cmdBuffer  = new CommandBuffer() { name = bufferName };

    //private ShaderTagId[]  litShaderTag     = { new("CustomUnlit"), new("SimpleLit"), new("CustomLit") };
    //顺序勿乱改，GBufferPass目前通过枚举绑定了顺序
    private ShaderTagId[] litShaderTag = { new("CustomUnlit"), new("CustomLit"), new("SimpleLit") };
    private GlobalLights  globalLights = new GlobalLights();

    private DrawObjectsPass           forwardOpaqueObjectPass;
    private DrawObjectsPass           forwardTransparentObjectPass;
    private GBufferPass               gBufferPass;
    private DeferredShadingPass       deferredShadingPass;
    private DrawSkyboxPass            skyboxPass;
    private MainLightShadowCasterPass mainLightShadowCasterPass;
    private FinalBiltPass             finalBiltPass;
    private TiledLightCullingPass     tiledLightCullingPass;
    private List<CustomRenderPass>    renderPasses = new List<CustomRenderPass>();

    //引入PrePass时，应该考虑对于forwward这种depth应该绘制到内置rt上？？？
    public RTHandle activeCameraColorAttachment = null;
    public RTHandle activeCameraDepthAttachment = null;

    private bool currentFrameColor;
    private bool currentFrameDepth;

    public static RTHandleSystem rtHandleSystem = new RTHandleSystem();

    public CustomRenderer(CustomRenderPipelineAsset asset)
    {
        mainLightShadowCasterPass = new MainLightShadowCasterPass();

        forwardOpaqueObjectPass =
            new DrawObjectsPass(SortingCriteria.CommonOpaque, RenderQueueRange.opaque, litShaderTag,
                                DrawObjectsPass.Opaque);

        forwardTransparentObjectPass =
            new DrawObjectsPass(SortingCriteria.CommonTransparent, RenderQueueRange.transparent, litShaderTag,
                                DrawObjectsPass.Transparent);

        gBufferPass           = new GBufferPass(SortingCriteria.CommonOpaque, RenderQueueRange.opaque, litShaderTag);
        deferredShadingPass   = new DeferredShadingPass();
        skyboxPass            = new DrawSkyboxPass();
        tiledLightCullingPass = new TiledLightCullingPass();
        finalBiltPass         = new FinalBiltPass();
    }

    public void RendererBegin(ScriptableRenderContext context, RenderingData data)
    {
        RenderTextureDescriptor colorDescriptor = data.cameraData.cameraTargetColorDescriptor;
        RenderTextureDescriptor depthDescriptor = data.cameraData.cameraTargetDepthDescriptor;
        RenderingUtils.ReAllocateIfNeeded(ref activeCameraColorAttachment, colorDescriptor,
                                          name: "_CameraColorAttachment");
        RenderingUtils.ReAllocateIfNeeded(ref activeCameraDepthAttachment, depthDescriptor,
                                          name: "_CameraDepthAttachment");
        cmdBuffer.SetGlobalTexture("_CameraDepthAttachment", activeCameraDepthAttachment);
        CustomRenderPipeline.ExecuteBuffer(data.cmdBuffer);
    }

    public void SetRenderPass(RenderingData data)
    {
        renderPasses.Clear();
        //还要插入不透明的一些处理等等
        renderPasses.Add(mainLightShadowCasterPass);

        switch (data.highShadingPath)
        {
            case HighShadingPath.None:
                break;
            case HighShadingPath.Tiled:
                renderPasses.Add(tiledLightCullingPass);
                break;
            //case HighShadingPath.Clustered:
            //  break;
            default:

                break;
        }

        switch (data.baseShadingPath)
        {
            case BaseShadingPath.Forward:
                renderPasses.Add(forwardOpaqueObjectPass);
                break;
            case BaseShadingPath.Deferred:
                renderPasses.Add(gBufferPass);
                renderPasses.Add(deferredShadingPass);
                break;
            default:
                break;
        }

        renderPasses.Add(skyboxPass);
        renderPasses.Add(forwardTransparentObjectPass);
        renderPasses.Add(finalBiltPass);
    }

    public void RendererEnd(ScriptableRenderContext context, RenderingData data)
    {
        currentFrameColor = true;
        currentFrameDepth = true;
    }

    public void RendererSetUp(ScriptableRenderContext context, RenderingData data)
    {
        context.SetupCameraProperties(data.camera);
        globalLights.Setup(context, data);
        //UI在Scene中的绘制是通过实体几何的方式，因此需要发射
#if UNITY_EDITOR
        if (data.camera.cameraType == CameraType.SceneView)
            ScriptableRenderContext.EmitWorldGeometryForSceneView(data.camera);
#endif
        CustomRenderPipeline.Submit(cmdBuffer);
    }

    public void Render(ScriptableRenderContext context, RenderingData data)
    {
        CustomRenderPipeline.BeginSample(cmdBuffer, bufferName);
        RendererSetUp(context, data);
        for (int i = 0; i < renderPasses.Count; i++)
        {
            renderPasses[i].Setup(context, data);
        }

        for (int i = 0; i < renderPasses.Count; i++)
        {
            var renderPass = renderPasses[i];
            ExecuteRenderPass(renderPass, context, data);
        }
#if UNITY_EDITOR
        DrawGizmos(context, data);
#endif
        CustomRenderPipeline.EndSample(cmdBuffer, bufferName);
        CustomRenderPipeline.Submit();
    }

    public void ExecuteRenderPass(CustomRenderPass renderPass, ScriptableRenderContext context, RenderingData data)
    {
        //用这个进行clear和Set，保证插入的Sample正确显示
        CommandBuffer cmdBuffer = data.cmdBuffer;
        //ClearFlag判断...
        ClearFlag clearFlag  = renderPass.ClearFlag;
        Color     clearColor = renderPass.ClearColor;

        RTHandle depthAttachment = renderPass.DepthAttachment;
        RTHandle colorAttachment = renderPass.ColorAttachment;

        if (!renderPass.isOverriderCameraDepthTarget)
        {
            depthAttachment = activeCameraDepthAttachment;
        }

        if (!renderPass.isMRT)
        {
            //Attachment判断...
            if (!renderPass.isOverriderCameraColorTarget)
            {
                colorAttachment = activeCameraColorAttachment;
            }

            //Action判断...
            RenderBufferLoadAction  colorLoadAction  = renderPass.ColorLoadAction;
            RenderBufferStoreAction colorStoreAction = renderPass.ColorStoreAction;
            RenderBufferLoadAction  depthLoadAction  = renderPass.DepthLoadAction;
            RenderBufferStoreAction depthStoreAction = renderPass.DepthStoreAction;

            //还应该设置一下Viewport？？？
            //先设置RenderTarget，然后Clear
            //注意depth和color大小不同时的判断
            cmdBuffer.SetRenderTarget(colorAttachment, depthAttachment);
        }
        else
        {
            //Attachment判断...
            RenderTargetIdentifier[] colorAttachments = renderPass.ColorAttachments;
            //Action判断...
            RenderBufferLoadAction  colorLoadAction  = renderPass.ColorLoadAction;
            RenderBufferStoreAction colorStoreAction = renderPass.ColorStoreAction;
            RenderBufferLoadAction  depthLoadAction  = renderPass.DepthLoadAction;
            RenderBufferStoreAction depthStoreAction = renderPass.DepthStoreAction;

            //还应该设置一下Viewport？？？
            //先设置RenderTarget，然后Clear
            //注意depth和color大小不同时的判断
            cmdBuffer.SetRenderTarget(colorAttachments, depthAttachment);
        }

        //清理自定义目标
        if (renderPass.isOverriderCameraColorTarget || renderPass.isOverriderCameraDepthTarget)
        {
            if (depthAttachment == activeCameraDepthAttachment)
            {
                currentFrameDepth = false;
            }

            if (colorAttachment == activeCameraColorAttachment)
            {
                currentFrameColor = false;
            }

            if (clearFlag != ClearFlag.None)
            {
                cmdBuffer.ClearRenderTarget(clearFlag >= ClearFlag.Depth, clearFlag >= ClearFlag.Color, clearColor);
            }
        }
        else //清理CameraTarget
        {
            if (clearFlag != ClearFlag.None)
            {
                cmdBuffer.ClearRenderTarget(clearFlag >= ClearFlag.Depth, clearFlag >= ClearFlag.Color, clearColor);
            }
            else
            {
                if (currentFrameColor && currentFrameDepth)
                {
                    cmdBuffer.ClearRenderTarget(true, true, clearColor);
                }
                else if (currentFrameDepth)
                {
                    cmdBuffer.ClearRenderTarget(true, false, clearColor);
                }
                else if (currentFrameColor)
                {
                    cmdBuffer.ClearRenderTarget(false, true, clearColor);
                }
            }

            currentFrameDepth = false;
            currentFrameColor = false;
        }
        // else if (renderPass.isOverriderCameraColorTarget)
        // {
        //     if (clearFlag != ClearFlag.None)
        //         cmdBuffer.ClearRenderTarget(false, clearFlag >= ClearFlag.Color, clearColor);
        // }
        // else if (renderPass.isOverriderCameraDepthTarget)
        // {
        //     if (clearFlag != ClearFlag.None)
        //         cmdBuffer.ClearRenderTarget(clearFlag >= ClearFlag.Depth, false, clearColor);
        // }
        // else
        // {
        // }

        //最终执行
        CustomRenderPipeline.ExecuteBuffer(cmdBuffer);
        renderPass.Execute(context, data);
        CustomRenderPipeline.Submit(cmdBuffer);
    }

    public void Dispose()
    {
        for (int i = 0; i < renderPasses.Count; i++)
        {
            renderPasses[i].Dispose();
        }

        globalLights.Dispose();
    }
#if UNITY_EDITOR
    public void DrawGizmos(ScriptableRenderContext context, RenderingData data)
    {
        if (Handles.ShouldRenderGizmos())
        {
            context.DrawGizmos(data.camera, GizmoSubset.PreImageEffects);
            context.DrawGizmos(data.camera, GizmoSubset.PostImageEffects);
        }
    }
#endif
}