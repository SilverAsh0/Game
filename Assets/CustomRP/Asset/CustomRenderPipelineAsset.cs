using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;


public enum BaseShadingPath
{
    Forward,
    Deferred,
}

public enum HighShadingPath
{
    None,
    Tiled,
    //Clustered,
}

[CreateAssetMenu(menuName = "Rendering/Custom Render Pipeline")]
public class CustomRenderPipelineAsset : RenderPipelineAsset
{
    public BaseShadingPath baseShadingPath = BaseShadingPath.Forward;
    public HighShadingPath highShadingPath = HighShadingPath.None;
    public ShadowSettings  shadowsSettings = default;

    protected override RenderPipeline CreatePipeline()
    {
        return new CustomRenderPipeline(this);
    }
}