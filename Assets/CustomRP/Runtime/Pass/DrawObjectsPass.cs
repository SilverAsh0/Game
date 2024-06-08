using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.Rendering;

public class DrawObjectsPass : CustomRenderPass
{
    private SortingCriteria _criteria = SortingCriteria.None;
    private RenderQueueRange _range = RenderQueueRange.all;
    private List<ShaderTagId> _tagIds = null;

    private static Material s_errorMaterial = new Material(Shader.Find("Hidden/InternalErrorShader"));

    private static ShaderTagId[] s_legacyShaderTagIds =
    {
        new ShaderTagId("Always"),
        new ShaderTagId("FORWARDBASE"),
        new ShaderTagId("PrepassBase"),
        new ShaderTagId("Vertex"),
        new ShaderTagId("VertexLMRGBM"),
        new ShaderTagId("VertexLM")
    };

    public const string Opaque = "DrawOpaqueObjectsPass";
    public const string Transparent = "DrawTransparentObjectsPass";

    public DrawObjectsPass(SortingCriteria criteria, RenderQueueRange range, ShaderTagId tagId, string passName)
    {
        _criteria = criteria;
        _range = range;
        _tagIds = new List<ShaderTagId>() { tagId };
        this.passName = passName;
    }

    public DrawObjectsPass(SortingCriteria criteria, RenderQueueRange range, ShaderTagId[] tagIds, string passName)
    {
        _criteria = criteria;
        _range = range;
        _tagIds = tagIds.ToList();
        this.passName = passName;
    }

    public override void Setup(ScriptableRenderContext context, RenderingData data)
    {
        //SetupBuiltInAttachment();
    }

    public override void Execute(ScriptableRenderContext context, RenderingData data)
    {
        //必须先提交
        CustomRenderPipeline.BeginSample(data.cmdBuffer, passName);
        RenderObject1(data, context);
        RenderObject2(data, context);
        CustomRenderPipeline.EndSample(data.cmdBuffer, passName);
    }

    public override void Dispose()
    {
        
    }

    void RenderObject1(RenderingData data, ScriptableRenderContext context)
    {
        //TODO：保存起来吗？虽然结构体
        var sortingSettings = new SortingSettings(data.camera) { criteria = _criteria };
        var drawingSettings = new DrawingSettings(_tagIds[0], sortingSettings);
        drawingSettings.perObjectData = PerObjectData.Lightmaps;
        for (int i = 1; i < _tagIds.Count; i++)
        {
            drawingSettings.SetShaderPassName(i, _tagIds[i]);
        }

        var filteringSettings = new FilteringSettings(_range);
        context.DrawRenderers(data.cullingResults, ref drawingSettings, ref filteringSettings);
    }

    void RenderObject2(RenderingData data, ScriptableRenderContext context)
    {
        //TODO:理论上来说不可见的应该也绘制成，来提醒开发者
        //绘制旧版的Shader为不支持的
        //同时这一段应该只在编辑器模式下运行
        //注意如果是错误的材质同样会导致阴影出现问题，待解决，理论上该物体不应该投射阴影
        var drawingSettings = new DrawingSettings(s_legacyShaderTagIds[0], new SortingSettings(data.camera))
        {
            overrideMaterial = s_errorMaterial
        };
        var filteringSettings = FilteringSettings.defaultValue;
        for (int i = 1; i < s_legacyShaderTagIds.Length; i++)
            drawingSettings.SetShaderPassName(i, s_legacyShaderTagIds[i]);

        context.DrawRenderers(data.cullingResults, ref drawingSettings, ref filteringSettings);
    }
}