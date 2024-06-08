#ifndef CUSTOM_GLOBALILLUMINATION_INCLUDED
#define CUSTOM_GLOBALILLUMINATION_INCLUDED

#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/EntityLighting.hlsl"



float3 SampleLightmap(float2 lightmapUV)
{
    float3 irradiance = 0;
    #ifdef LIGHTMAP_ON
    irradiance = SampleSingleLightmap(TEXTURE2D_ARGS(unity_lightmap, samplerunity_lightmap),
                                      lightmapUV, unity_LightmapST, true, float4(1, 1, 0, 0));
    #endif
    return irradiance;
}

float3 GlobalIllumination(InputData input)
{
    float3 irradiance = SampleLightmap(GI_FRAGMENT_DATA(input));
    return irradiance;
}

#endif
