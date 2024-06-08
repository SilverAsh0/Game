using UnityEngine.Rendering;

public class DrawSkyboxPass : CustomRenderPass
{
    public DrawSkyboxPass()
    {
        passName = "DrawSkyboxPass";
    }

    public override void Setup(ScriptableRenderContext context, RenderingData data)
    {
    }

    public override void Execute(ScriptableRenderContext context, RenderingData data)
    {
        CustomRenderPipeline.BeginSample(data.cmdBuffer, passName);
        context.DrawSkybox(data.camera);
        CustomRenderPipeline.EndSample(data.cmdBuffer, passName);
    }

    public override void Dispose()
    {
        
    }
}