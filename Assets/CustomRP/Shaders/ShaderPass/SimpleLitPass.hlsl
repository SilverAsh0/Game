#ifndef SIMPLE_LIT_PASS_INCLUDED
#define SIMPLE_LIT_PASS_INCLUDED


#include "../CoreLibrary//Common.hlsl"

#include "../CoreLibrary/Light//Light.hlsl"
#include "../CoreLibrary/Light/Lighting.hlsl"
#include "../CoreLibrary/GlobalIIIumination/GlobalIllumination.hlsl"



Varyings SimpleLitPassVertex(Attributes input)
{
    Varyings output;
    output.positionWS = TransformObjectToWorld(input.positionOS);
    output.positionSV = TransformWorldToHClip(output.positionWS);
    output.positionCS = ComputeScreenPos(output.positionSV);
    output.normalWS = TransformObjectToWorldNormal(input.normalOS);
    output.tangentWS.xyz = TransformObjectToWorldDir(input.tangentOS.xyz);
    output.tangentWS.w = input.tangentOS.w;
    output.uv = TRANSFORM_TEX(input.uv, _BaseTex);
    TRANSFER_GI_DATA(input, output)
    return output;
}

float4 SimpleLitPassFragment(Varyings input) : SV_TARGET
{
    InputData inputData = GetInputData(input);
    SurfaceData surface = GetSurfaceData(inputData);

    BRDFData brdf = GetBRDFDataSimple(surface);
    float3 lightingColor = 0.0f;

    lightingColor += GetMainForwardLightingColorSimple(inputData, brdf);
    lightingColor += GlobalIllumination(inputData);
    lightingColor += GetAdditionalForwardLightingColorSimple(inputData, brdf);
    float4 finalColor = float4(lightingColor, 1);
    return finalColor;
}


#endif
