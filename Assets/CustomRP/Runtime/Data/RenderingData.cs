using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class RenderingData
{
    public class LightingData
    {
        public NativeArray<VisibleLight> lights;
        public Light                     mainLight;
        public bool                      hasMainLight   = false;
        public int                       mainLightIndex = -1;
    }

    public class ShadowData
    {
        public float shadowNearPlane;
        public int   shadowmapSize;

        public float maxShadowDistance;

        public int     cascadeCount;
        public Vector3 cascadeRatios;

        public CascadeBlend cascadeBlend;
        public float        distanceFade;
        public float        cascadeFade;

        public float constantBias;
        public float slopeBias;
        public float normalBias;

        public SoftShadow softShadow;
        public PCFFilter  pcfFilter;
        public float      softness;
    }

    public class CameraData
    {
        public RenderTextureDescriptor cameraTargetColorDescriptor;
        public RenderTextureDescriptor cameraTargetDepthDescriptor;
        public Vector2Int              resolution;
        public Vector2                 scale;
    }

    public CullingResults  cullingResults;
    public Camera          camera;
    public CustomRenderer  renderer;
    public CommandBuffer   cmdBuffer    = new CommandBuffer() { name = "" };
    public CameraData      cameraData   = new CameraData();
    public ShadowData      shadowData   = new ShadowData();
    public LightingData    lightingData = new LightingData();
    public BaseShadingPath baseShadingPath;
    public HighShadingPath highShadingPath;

    public RenderingData()
    {
    }
}