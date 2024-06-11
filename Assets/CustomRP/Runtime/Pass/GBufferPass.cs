using Unity.Collections;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

public enum StencilDeferredMask
{
    // Bits [0,3] are reserved for users
    UserMask = 0b_0000_1111,

    //[6,7]位用于材质ID
    MaterialMask = 0b_0110_0000,

    //目前是三个材质
    MaterialCustomUnlit = 0b_0000_0000,
    MaterialSimpleLit   = 0b_0001_0000,
    MaterialCustomLit   = 0b_0010_0000,

    //剩下一个保留位暂时未使用
    MaterialReserveLit = 0b_0011_0000
}

public class GBufferPass : CustomRenderPass
{
    //0为Albedo
    //1为F0
    //2为normal
    //3为position
    private const int GBufferCount     = 4;
    private const int MaxMaterialCount = 3;

    private SortingCriteria  criteria = SortingCriteria.None;
    private RenderQueueRange range    = RenderQueueRange.all;

    private RTHandle[] m_GBufferAttachments;

    //可以尝试引入Input附件
    private static string[] s_GBufferNames =
    {
        "_GBuffer0",
        "_GBuffer1",
        "_GBuffer2",
        "_GBuffer3",
        // "_GBuffer4",
        // "_GBuffer5",
        // "_GBuffer6"
    };

    private static int[] s_GBufferIds =
    {
        Shader.PropertyToID(s_GBufferNames[0]),
        Shader.PropertyToID(s_GBufferNames[1]),
        Shader.PropertyToID(s_GBufferNames[2]),
        Shader.PropertyToID(s_GBufferNames[3]),
        // Shader.PropertyToID(s_GBufferNames[4]),
        // Shader.PropertyToID(s_GBufferNames[5]),
        // Shader.PropertyToID(s_GBufferNames[6]),
    };

    private static GraphicsFormat[] s_GBufferFormats =
    {
        GraphicsFormat.R8G8B8A8_UNorm,      //Albedo
        GraphicsFormat.R8G8B8A8_UNorm,      //Specular
        GraphicsFormat.R8G8B8A8_SNorm,      // Normal
        GraphicsFormat.R16G16B16A16_SFloat, //位置还是蛮耗费的，能不用还是尽量不用吧
    };

    //需要和litShaderTag中的顺序一一对应ms
    private static StencilDeferredMask[] stencilMasks =
    {
        StencilDeferredMask.MaterialCustomUnlit,
        StencilDeferredMask.MaterialSimpleLit,
        StencilDeferredMask.MaterialCustomLit
    };

    //调用光照模式为GBuffer的Pass
    private ShaderTagId GBuffer = new("GBuffer");

    //调用键为GBufferMaterialType的Shader
    private ShaderTagId GBufferMaterialTypeKey = new("GBufferMaterialType");

    //调用值为...的Shader
    private ShaderTagId[] GBufferMaterialTypeValues;

    //重写模板的Pass
    private RenderStateBlock[] renderStateBlocks;

    public GBufferPass(SortingCriteria criteria, RenderQueueRange range, ShaderTagId[] gBufferMaterialTypeValues)
    {
        passName      = "GBufferPass";
        this.criteria = criteria;
        this.range    = range;

        m_GBufferAttachments      = new RTHandle[GBufferCount];
        renderStateBlocks         = new RenderStateBlock[MaxMaterialCount];
        GBufferMaterialTypeValues = gBufferMaterialTypeValues;
    }

    public override void Setup(ScriptableRenderContext context, RenderingData data)
    {
        RenderTextureDescriptor descriptor = data.cameraData.cameraTargetColorDescriptor;
        descriptor.useMipMap = false;
        //Gbuffer的附件格式也是一个小坑
        //最重要的就是这个法线的申请，其他倒是其次一点
        for (int i = 0; i < GBufferCount; i++)
        {
            descriptor.graphicsFormat = s_GBufferFormats[i];
            RTHandle rtHandle = m_GBufferAttachments[i];
            RenderingUtils.ReAllocateIfNeeded(ref rtHandle, descriptor, name: s_GBufferNames[i]);
            m_GBufferAttachments[i] = rtHandle;
        }

        //设置当前Pass的颜色附件，深度附件
        SetupColorAttachments(m_GBufferAttachments);
        SetupClearFlag(ClearFlag.All);

        // 设置模板材质重写ID
        RenderStateBlock stateBlock = new RenderStateBlock();
        for (int i = 0; i < renderStateBlocks.Length; i++)
        {
            renderStateBlocks[i] =
                OverwriteStencil(stateBlock, (int)StencilDeferredMask.MaterialMask, (int)stencilMasks[i]);
        }

        for (int i = 0; i < GBufferCount; i++)
        {
            data.cmdBuffer.SetGlobalTexture(s_GBufferNames[i], m_GBufferAttachments[i]);
        }

        CustomRenderPipeline.ExecuteBuffer(data.cmdBuffer);
    }


    //向GBuffer渲染

    //URP的deferred 在常规管线下和渲染图下走的设置不一样
    public override void Execute(ScriptableRenderContext context, RenderingData data)
    {
        //RenderSingleMaterial(context, data);
        RenderStencilMaterial(context, data);
    }

    public override void Dispose()
    {
    }

    //仅支持CustomLitMaterial
    public void RenderSingleMaterial(ScriptableRenderContext context, RenderingData data)
    {
        CommandBuffer cmdBuffer = data.cmdBuffer;
        cmdBuffer.BeginSample(passName);
        CustomRenderPipeline.ExecuteBuffer(cmdBuffer);
        SortingSettings sortingSettings = new SortingSettings(data.camera) { criteria = SortingCriteria.CommonOpaque };
        DrawingSettings drawingSettings = new DrawingSettings(GBuffer, sortingSettings);
        FilteringSettings filteringSettings = new FilteringSettings(range);
        NativeArray<ShaderTagId> tagValues = new NativeArray<ShaderTagId>(GBufferMaterialTypeValues, Allocator.Temp);
        NativeArray<RenderStateBlock>
            stateBlocks = new NativeArray<RenderStateBlock>(renderStateBlocks, Allocator.Temp);
        context.DrawRenderers(data.cullingResults, ref drawingSettings, ref filteringSettings, GBufferMaterialTypeKey,
                              false, tagValues, stateBlocks);
        cmdBuffer.EndSample(passName);
        CustomRenderPipeline.ExecuteBuffer(cmdBuffer);
    }

    //设置模板状态并写入
    public void RenderStencilMaterial(ScriptableRenderContext context, RenderingData data)
    {
        //使用不同的模板测试规则，调用光照模式为Gbuffer的Pass进行渲染
        CommandBuffer cmdBuffer = data.cmdBuffer;
        cmdBuffer.BeginSample(passName);
        CustomRenderPipeline.ExecuteBuffer(cmdBuffer);
        SortingSettings sortingSettings = new SortingSettings(data.camera) { criteria = SortingCriteria.CommonOpaque };
        DrawingSettings drawingSettings = new DrawingSettings(GBuffer, sortingSettings);
        FilteringSettings filteringSettings = new FilteringSettings(range);
        //这两个的大小需要对应
        NativeArray<ShaderTagId> tagValues = new NativeArray<ShaderTagId>(GBufferMaterialTypeValues, Allocator.Temp);
        NativeArray<RenderStateBlock>
            stateBlocks = new NativeArray<RenderStateBlock>(renderStateBlocks, Allocator.Temp);
        //context.DrawRenderers(data.cullingResults, ref drawingSettings, ref filteringSettings);
        context.DrawRenderers(data.cullingResults, ref drawingSettings, ref filteringSettings, GBufferMaterialTypeKey,
                              false, tagValues, stateBlocks);
        cmdBuffer.EndSample(passName);
        CustomRenderPipeline.ExecuteBuffer(cmdBuffer);
    }

    public RenderStateBlock OverwriteStencil(RenderStateBlock block, int stencilWriteMask, int stencilRef)
    {
        if (!block.stencilState.enabled)
        {
            block.stencilState = new StencilState(true, 0, (byte)stencilWriteMask,
                                                  CompareFunction.Always, StencilOp.Replace, StencilOp.Keep,
                                                  StencilOp.Keep,
                                                  CompareFunction.Always, StencilOp.Replace, StencilOp.Keep,
                                                  StencilOp.Keep);
        }
        else
        {
            StencilState s = block.stencilState;
            CompareFunction funcFront = s.compareFunctionFront != CompareFunction.Disabled
                                            ? s.compareFunctionFront
                                            : CompareFunction.Always;
            CompareFunction funcBack = s.compareFunctionBack != CompareFunction.Disabled
                                           ? s.compareFunctionBack
                                           : CompareFunction.Always;
            StencilOp passFront  = s.passOperationFront;
            StencilOp failFront  = s.failOperationFront;
            StencilOp zfailFront = s.zFailOperationFront;
            StencilOp passBack   = s.passOperationBack;
            StencilOp failBack   = s.failOperationBack;
            StencilOp zfailBack  = s.zFailOperationBack;

            block.stencilState = new StencilState(true, (byte)(s.readMask & 0x0F),
                                                  (byte)(s.writeMask | stencilWriteMask),
                                                  funcFront, passFront, failFront, zfailFront,
                                                  funcBack, passBack, failBack, zfailBack);
        }

        block.mask             |= RenderStateMask.Stencil;
        block.stencilReference =  (block.stencilReference & (int)StencilDeferredMask.UserMask) | stencilRef;

        return block;
    }
}