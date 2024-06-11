#ifndef STENCIL_DEFERRED_PASS_INCLUDED
#define STENCIL_DEFERRED_PASS_INCLUDED

#include "../CoreLibrary/Common.hlsl"

#include "../CoreLibrary/Light//Light.hlsl"
#include "../CoreLibrary/Light/Lighting.hlsl"
#include "../CoreLibrary/GlobalIIIumination/GlobalIllumination.hlsl"

#include "../CoreLibrary/GBuffer.hlsl"


struct Attribute
{
    float3 positionOS : POSITION;
};

struct Varying
{
    float4 positionCS : SV_POSITION;
    float3 screenUV : VAR_SCREEN_UV;
};


Varying StencilVolumeVertex(Attribute input)
{
    Varying output;
    output.positionCS = float4(input.positionOS.xy, 0, 1);
    output.screenUV = output.positionCS.xyw;

    #ifdef UNITY_UV_STARTS_AT_TOP
    output.screenUV.xy = output.screenUV.xy * float2(0.5, -0.5) + 0.5 * output.screenUV.z;
    #else
    output.screenUV.xy = output.screenUV.xy * 0.5 + 0.5 * output.screenUV.z;
    #endif

    return output;
}


float4 StencilVolumeFragment(Varying input) :SV_Target
{
    SurfaceData surface = SurfaceDataFromGBuffer(input.screenUV);
    InputData inputData = InputDataFromGBuffer(input.screenUV);

    // #ifdef _CLIPPING
    // clip(surface.alpha - _Cutoff);
    // #endif

    BRDFData brdf = GetBRDFData(surface);

    float3 lightingColor = 0.0f;
    lightingColor += GetMainForwardLightingColor(inputData, brdf);
    lightingColor += GlobalIllumination(inputData);
    lightingColor += GetAdditionalForwardLightingColor(inputData, brdf);
    float4 color = float4(lightingColor, surface.alpha);
    return color;
}


Varying CustomLitDeferredVertex(Attribute input)
{
    Varying output;
    output.positionCS = float4(input.positionOS.xy, 0, 1);
    output.screenUV = output.positionCS.xyw;

    #ifdef UNITY_UV_STARTS_AT_TOP
    output.screenUV.xy = output.screenUV.xy * float2(0.5, -0.5) + 0.5 * output.screenUV.z;
    #else
    output.screenUV.xy = output.screenUV.xy * 0.5 + 0.5 * output.screenUV.z;
    #endif

    return output;
}


float4 CustomLitDeferredFragment(Varying input) :SV_Target
{
    SurfaceData surface = SurfaceDataFromGBuffer(input.screenUV);
    InputData inputData = InputDataFromGBuffer(input.screenUV);

    // #ifdef _CLIPPING
    // clip(surface.alpha - _Cutoff);
    // #endif

    BRDFData brdf = GetBRDFData(surface);

    float3 lightingColor = 0.0f;
    lightingColor += GetMainForwardLightingColor(inputData, brdf);
    lightingColor += GlobalIllumination(inputData);
    lightingColor += GetAdditionalForwardLightingColor(inputData, brdf);
    float4 color = float4(lightingColor, surface.alpha);
    return color;
}

Varying SimpleLitDeferredVertex(Attribute input)
{
    Varying output;
    output.positionCS = float4(input.positionOS.xy, 0, 1);
    output.screenUV = output.positionCS.xyw;

    #ifdef UNITY_UV_STARTS_AT_TOP
    output.screenUV.xy = output.screenUV.xy * float2(0.5, -0.5) + 0.5 * output.screenUV.z;
    #else
    output.screenUV.xy = output.screenUV.xy * 0.5 + 0.5 * output.screenUV.z;
    #endif

    return output;
}


float4 SimpleLitDeferredFragment(Varying input) :SV_Target
{
    SurfaceData surface = SurfaceDataFromGBuffer(input.screenUV);
    InputData inputData = InputDataFromGBuffer(input.screenUV);

    // #ifdef _CLIPPING
    // clip(surface.alpha - _Cutoff);
    // #endif

    BRDFData brdf = GetBRDFDataSimple(surface);

    float3 lightingColor = 0.0f;
    lightingColor += GetMainForwardLightingColorSimple(inputData, brdf);
    lightingColor += GlobalIllumination(inputData);
    lightingColor += GetAdditionalForwardLightingColorSimple(inputData, brdf);
    float4 color = float4(lightingColor, surface.alpha);
    return color;
}

#endif
