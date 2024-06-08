#ifndef CUSTOM_UNLIT_PASS_INCLUDED
#define CUSTOM_UNLIT_PASS_INCLUDED

#include "../CoreLibrary/Common.hlsl"

struct Attributes
{
    float3 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float2 uv : TEXCOORD0;
};

struct Varyings
{
    float4 positionCS : SV_POSITION;
    float2 uv : TEXCOORD0;
};


TEXTURE2D(_BaseTex);
SAMPLER(sampler_BaseTex);

CBUFFER_START(UnityPerMaterial)
    float4 _BaseTex_ST;
    float4 _BaseColor;
    float _Cutoff;
CBUFFER_END

Varyings UnlitPassVertex(Attributes input)
{
    Varyings output;
    output.positionCS = TransformObjectToHClip(input.positionOS);
    output.uv = TRANSFORM_TEX(input.uv, _BaseTex);
    return output;
}

float4 UnlitPassFragment(Varyings input) : SV_TARGET
{
    float4 color = SAMPLE_TEXTURE2D(_BaseTex, sampler_BaseTex, input.uv);
    return _BaseColor * color;
}
#endif
