using UnityEngine;
using UnityEngine.Rendering;

public abstract class CustomRenderPass
{
    public RTHandle ColorAttachment => colorAttachments[0];

    public RenderTargetIdentifier[] ColorAttachments
    {
        get
        {
            RenderTargetIdentifier[] identifiers = new RenderTargetIdentifier[MRTNumber];
            for (int i = 0; i < identifiers.Length; i++)
            {
                identifiers[i] = colorAttachments[i].nameID;
            }

            return identifiers;
        }
    } //应该返回合法的？

    public RTHandle DepthAttachment => depthAttachment;

    public ClearFlag ClearFlag  => clearFlag;
    public Color     ClearColor => clearColor;

    public RenderBufferStoreAction ColorStoreAction => colorStoreAction;
    public RenderBufferLoadAction  ColorLoadAction  => colorLoadAction;
    public RenderBufferStoreAction DepthStoreAction => depthStoreAction;
    public RenderBufferLoadAction  DepthLoadAction  => depthLoadAction;

    protected      string passName;
    private        RTHandle[] inputAttachments;
    private        RTHandle[] colorAttachments;
    private        RTHandle depthAttachment;
    private static RTHandle builtInColorAttachment = RTHandles.Alloc(BuiltinRenderTextureType.CameraTarget);
    private static RTHandle invalidAttachment = RTHandles.Alloc(0);
    private static RTHandle builtInDepthAttachment = RTHandles.Alloc(BuiltinRenderTextureType.CameraTarget);
    public         bool isOverriderCameraColorTarget;
    public         bool isMRT;
    public         int MRTNumber = 0;
    public         bool isOverriderCameraDepthTarget;
    private        ClearFlag clearFlag = ClearFlag.None;
    private        Color clearColor = Color.clear;
    private        RenderBufferStoreAction colorStoreAction = RenderBufferStoreAction.Store;
    private        RenderBufferLoadAction colorLoadAction = RenderBufferLoadAction.DontCare;
    private        RenderBufferStoreAction depthStoreAction = RenderBufferStoreAction.Store;
    private        RenderBufferLoadAction depthLoadAction = RenderBufferLoadAction.DontCare;

    protected CustomRenderPass()
    {
        inputAttachments = new RTHandle[10];
        colorAttachments = new RTHandle[10];
        ResetColorAttachments();
        ResetDepthAttachments();
        isMRT                        = false;
        isOverriderCameraColorTarget = false;
        isOverriderCameraDepthTarget = false;
    }

    public virtual void Setup(ScriptableRenderContext context, RenderingData data)
    {
    }

    public abstract void Execute(ScriptableRenderContext context, RenderingData data);

    //你说的对，但是内存泄露警告
    public abstract void Dispose();

    public void SetupClearFlag(ClearFlag clearFlag)
    {
        this.clearFlag  = clearFlag;
        this.clearColor = Color.clear;
    }

    public void SetupClearColor(Color clearColor)
    {
        this.clearFlag  = ClearFlag.All;
        this.clearColor = clearColor;
    }

    //该Pass将使用内置附件
    public void SetupBuiltInAttachment()
    {
        ResetColorAttachments();
        ResetDepthAttachments();
        isMRT                        = false;
        isOverriderCameraColorTarget = true;
        isOverriderCameraDepthTarget = true;
    }

    //该Pass将使用目标附件
    public void SetupColorAttachment(RTHandle colorAttachment)
    {
        ResetColorAttachments();
        colorAttachments[0]          = colorAttachment;
        isMRT                        = false;
        isOverriderCameraColorTarget = true;
    }

    //该Pass将使用目标附件
    public void SetupColorAttachments(RTHandle[] colorAttachments)
    {
        ResetColorAttachments();
        MRTNumber = Mathf.Min(this.colorAttachments.Length, colorAttachments.Length);
        isMRT     = MRTNumber > 1;
        for (int i = 0; i < MRTNumber; i++)
        {
            this.colorAttachments[i] = colorAttachments[i];
        }

        isOverriderCameraColorTarget = true;
    }

    //该Pass将使用目标附件
    public void SetupDepthAttachment(RTHandle depthAttachment)
    {
        this.depthAttachment         = depthAttachment;
        isOverriderCameraDepthTarget = true;
    }

    public void SetupAttachments(RTHandle colorAttachment, RTHandle depthAttachment)
    {
        SetupColorAttachment(colorAttachment);
        SetupDepthAttachment(depthAttachment);
    }

    public void SetupAttachments(RTHandle[] colorAttachments, RTHandle depthAttachment)
    {
        SetupColorAttachments(colorAttachments);
        SetupDepthAttachment(depthAttachment);
    }

    public void ResetColorAttachments()
    {
        colorAttachments[0] = builtInColorAttachment;
        for (int i = 1; i < colorAttachments.Length; i++)
        {
            colorAttachments[i] = invalidAttachment;
        }
    }

    public void ResetDepthAttachments()
    {
        depthAttachment = builtInDepthAttachment;
    }
}