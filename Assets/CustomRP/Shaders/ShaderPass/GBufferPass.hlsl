#ifndef GBUFFER_PASS_INCLUDED
#define GBUFFER_PASS_INCLUDED

#include "../CoreLibrary/Common.hlsl"
#include "../CoreLibrary/BRDF/SurfaceData.hlsl"

#include "../CoreLibrary/GBuffer.hlsl"


//为每种光照模式自定义写入buffer的内容
Varyings CustomLitGBufferPassVertex(Attributes input)
{
    Varyings output;
    output.positionWS = TransformObjectToWorld(input.positionOS);
    output.positionSV = TransformWorldToHClip(output.positionWS);
    output.normalWS = TransformObjectToWorldNormal(input.normalOS);
    output.tangentWS.xyz = TransformObjectToWorldDir(input.tangentOS.xyz);
    output.tangentWS.w = input.tangentOS.w;
    output.uv = TRANSFORM_TEX(input.uv, _BaseTex);
    TRANSFER_GI_DATA(input, output)
    return output;
}


FragmentOutput CustomLitGBufferPassFragment(Varyings input): SV_TARGET
{
    InputData inputData = GetInputData(input);
    SurfaceData surface = GetSurfaceData(inputData);
    // #ifdef _CLIPPING
    // clip(surface.alpha - _Cutoff);
    // #endif

    return SurfaceDataAndInputDataToGBuffer(surface, inputData);
}

//为每种光照模式自定义写入buffer的内容
Varyings SimpleLitGBufferPassVertex(Attributes input)
{
    Varyings output;
    output.positionWS = TransformObjectToWorld(input.positionOS);
    output.positionSV = TransformWorldToHClip(output.positionWS);
    output.normalWS = TransformObjectToWorldNormal(input.normalOS);
    output.tangentWS.xyz = TransformObjectToWorldDir(input.tangentOS.xyz);
    output.tangentWS.w = input.tangentOS.w;
    output.uv = TRANSFORM_TEX(input.uv, _BaseTex);
    TRANSFER_GI_DATA(input, output)
    return output;
}


FragmentOutput SimpleLitGBufferPassFragment(Varyings input): SV_TARGET
{
    InputData inputData = GetInputData(input);
    SurfaceData surface = GetSurfaceData(inputData);
    // #ifdef _CLIPPING
    // clip(surface.alpha - _Cutoff);
    // #endif

    return SurfaceDataAndInputDataToGBuffer(surface, inputData);
}


#endif
