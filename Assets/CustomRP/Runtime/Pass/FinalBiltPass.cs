using UnityEngine;
using UnityEngine.Rendering;

public class FinalBiltPass : CustomRenderPass
{
    private        CommandBuffer cmdBuffer;
    private static int           blitScaleBiasId = Shader.PropertyToID("_BlitScaleBias");
    private static int           sourceId        = Shader.PropertyToID("_SrcTexture");

    private static Material blitMaterial = new Material(Shader.Find("Hidden/Blit"));

    public FinalBiltPass()
    {
        passName  = "FinalBiltPass";
        cmdBuffer = new CommandBuffer() { name = passName };
    }

    public override void Setup(ScriptableRenderContext context, RenderingData data)
    {
        SetupBuiltInAttachment();
    }

    public override void Execute(ScriptableRenderContext context, RenderingData data)
    {
        if (blitMaterial == null)
        {
            blitMaterial = new Material(Shader.Find("Hidden/Blit"));
        }

        RTHandle source = data.renderer.activeCameraColorAttachment;

        //是否需要翻转Blit
        //该管线默认以左下角为原点，在某些情况下需要翻转Blit
        //渲染到SceneCamera以及系统支持翻转
        //如果从始至终不需要BlitPass也是同理
        bool isSceneCamera = data.camera.cameraType == CameraType.SceneView;
        bool yflip         = isSceneCamera && SystemInfo.graphicsUVStartsAtTop;
        Vector2 viewportScale = source.useScaling
                                    ? new Vector2(source.rtHandleProperties.rtHandleScale.x,
                                                  source.rtHandleProperties.rtHandleScale.y)
                                    : Vector2.one;
        Vector4 scaleBias = yflip
                                ? new Vector4(viewportScale.x, -viewportScale.y, 0, viewportScale.y)
                                : new Vector4(viewportScale.x, viewportScale.y,  0, 0);

        cmdBuffer.SetGlobalVector(blitScaleBiasId, scaleBias);
        cmdBuffer.SetGlobalTexture(sourceId, source);
        //会自动插入Sample
        cmdBuffer.DrawProcedural(Matrix4x4.identity, blitMaterial, -1, MeshTopology.Triangles, 3, 1);
        CustomRenderPipeline.ExecuteBuffer(cmdBuffer);
    }

    public override void Dispose()
    {
        
    }
}