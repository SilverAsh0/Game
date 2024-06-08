#ifndef CUSTOM_LIT_PASS_INCLUDED
#define CUSTOM_LIT_PASS_INCLUDED

//里面包含了很多自定义宏
//以及Unity的原生库和特性库，因此需要放在首位
#include "../CoreLibrary//Common.hlsl"

#include "../CoreLibrary/Light//Light.hlsl"
#include "../CoreLibrary/Light/Lighting.hlsl"
#include "../CoreLibrary/GlobalIIIumination/GlobalIllumination.hlsl"


Varyings CustomLitPassVertex(Attributes input)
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

//TOOD：引入清漆层
float4 CustomLitPassFragment(Varyings input) : SV_TARGET
{
    InputData inputData = GetInputData(input);
    SurfaceData surface = GetSurfaceData(inputData);

    BRDFData brdf = GetBRDFData(surface);
    float3 lightingColor = 0.0f;

    lightingColor += GetMainForwardLightingColor(inputData, brdf);
    lightingColor += GlobalIllumination(inputData);
    lightingColor += GetAdditionalForwardLightingColor(inputData, brdf);
    // float4 positionCS = input.positionClipSpace;
    // float2 screenUV = positionCS.xy / positionCS.w;
    float4 finalColor = float4(lightingColor, 1);
    return finalColor;
}
#endif
