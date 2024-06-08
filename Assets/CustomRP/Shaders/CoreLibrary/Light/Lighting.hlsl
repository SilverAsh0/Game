#ifndef CUSTOM_LIGHTING_INCLUDED
#define CUSTOM_LIGHTING_INCLUDED

float3 IncomingLight(InputData input, Light light)
{
    return saturate(dot(input.normalWS, light.direction)) * light.color * light.shadow * light.attenuation;
}

float3 PhysicallyBasedLighting_URP(InputData input, BRDFData brdf, Light light)
{
    return IncomingLight(input, light) * DirectBRDF(light.direction, input.viewDirWS, input.normalWS, brdf);
}

float3 PhysicallyBasedLighting_Microfacet(InputData input, BRDFData brdf, Light light)
{
    return IncomingLight(input, light) * MicrofacetBRDF(light.direction, input.viewDirWS, input.normalWS, brdf);
}

float3 PhysicallyBasedLighting_BlinnPhong(InputData input, BRDFData brdf, Light light)
{
    return IncomingLight(input, light) * BlinnPhongBRDF(light.direction, input.viewDirWS, input.normalWS, brdf);
}

float3 GetMainForwardLightingColor(InputData input, BRDFData brdf)
{
    float3 lightingColor = 0;
    Light mainLight = GetMainLight(input);

    lightingColor += PhysicallyBasedLighting_Microfacet(input, brdf, mainLight);
    return lightingColor;
}

float3 GetAdditionalForwardLightingColor(InputData input, BRDFData brdf)
{
    float3 lightingColor = 0;
    //float lightRatio = GetTiledLightCount(inputData)/ TILE_MAX_LIGHTCOUNT;
    #ifdef TILED_SHADING
    for (int i = 0; i < GetTiledLightCount(input.screenUV); i++)
    {
        Light light = GetTiledLight(input.positionWS, input.screenUV, i);
        lightingColor += PhysicallyBasedLighting_Microfacet(input, brdf, light);
    }
    #elif CLUSTERED_SHADING
    #else
    for (int i = 0; i < GetAdditionalLightCount(); i++)
    {
        Light light = GetAdditionalLight(input.positionWS, i);
        lightingColor += PhysicallyBasedLighting_Microfacet(input, brdf, light);
    }
    #endif
    return lightingColor;
}

float3 GetMainForwardLightingColorSimple(InputData input, BRDFData brdf)
{
    float3 lightingColor = 0;
    Light mainLight = GetMainLight(input);

    lightingColor += PhysicallyBasedLighting_BlinnPhong(input, brdf, mainLight);
    return lightingColor;
}

float3 GetAdditionalForwardLightingColorSimple(InputData input, BRDFData brdf)
{
    float3 lightingColor = 0;
    //float lightRatio = GetTiledLightCount(inputData)/ TILE_MAX_LIGHTCOUNT;
    #ifdef TILED_SHADING
    for (int i = 0; i < GetTiledLightCount(input.screenUV); i++)
    {
        Light light = GetTiledLight(input.positionWS, input.screenUV, i);
        lightingColor += PhysicallyBasedLighting_Microfacet(input, brdf, light);
    }
    #elif CLUSTERED_SHADING
    #else
    for (int i = 0; i < GetAdditionalLightCount(); i++)
    {
        Light light = GetAdditionalLight(input.positionWS, i);
        lightingColor += PhysicallyBasedLighting_BlinnPhong(input, brdf, light);
    }
    #endif
    return lightingColor;
}

#endif
