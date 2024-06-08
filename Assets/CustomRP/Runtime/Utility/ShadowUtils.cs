using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

public static class ShadowUtils
{
    internal static readonly bool m_ForceShadowPointSampling;

    static ShadowUtils()
    {
        m_ForceShadowPointSampling = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Metal &&
                                     GraphicsSettings.HasShaderDefine(Graphics.activeTier,
                                         BuiltinShaderDefine.UNITY_METAL_SHADOWS_USE_POINT_FILTERING);
    }

    public static bool ShadowRTReAllocateIfNeeded(ref RTHandle handle, int width, int height, int bits,
        int anisoLevel = 1, float mipMapBias = 0, string name = "")
    {
        if (ShadowRTNeedsReAlloc(handle, width, height, bits, anisoLevel, mipMapBias, name))
        {
            handle?.Release();
            handle = AllocShadowRT(width, height, bits, anisoLevel, mipMapBias, name);
            return true;
        }

        return false;
    }

    public static bool ShadowRTNeedsReAlloc(RTHandle handle, int width, int height, int bits, int anisoLevel,
        float mipMapBias, string name)
    {
        if (handle == null || handle.rt == null)
            return true;
        var descriptor = GetTemporaryShadowTextureDescriptor(width, height, bits);
        if (m_ForceShadowPointSampling)
        {
            if (handle.rt.filterMode != FilterMode.Point)
                return true;
        }
        else
        {
            if (handle.rt.filterMode != FilterMode.Bilinear)
                return true;
        }

        //生成新的描述符，然后和handle中的对比，如果不一致就重新申请
        //应该对比更详细的信息，而不仅仅是一个宽高，还有位数，格式等等
        return handle.rt.descriptor.width != width || handle.rt.descriptor.height != height;
    }

    public static RTHandle AllocShadowRT(int width, int height, int bits, int anisoLevel, float mipMapBias, string name)
    {
        var rtd = GetTemporaryShadowTextureDescriptor(width, height, bits);
        return RTHandles.Alloc(rtd, m_ForceShadowPointSampling ? FilterMode.Point : FilterMode.Bilinear,
            TextureWrapMode.Clamp, isShadowMap: true, name: name);
    }

    private static RenderTextureDescriptor GetTemporaryShadowTextureDescriptor(int width, int height, int bits)
    {
        var format = GraphicsFormatUtility.GetDepthStencilFormat(bits, 0);
        RenderTextureDescriptor rtd =
            new RenderTextureDescriptor(width, height, GraphicsFormat.None, format);
        rtd.shadowSamplingMode = SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES2
            ? ShadowSamplingMode.CompareDepths
            : ShadowSamplingMode.None;
        return rtd;
    }
}