#ifndef CUSTOM_BLIT_INCLUDED
#define CUSTOM_BLIT_INCLUDED

TEXTURE2D(_SrcTexture);
SAMPLER(sampler_linear_clamp);

float4 _BlitScaleBias;


struct Attributes
{
    float3 positionOS : POSITION;
    float2 uv : TEXCOORD0;
};

struct Varyings
{
    float4 positionCS : SV_POSITION;
    float2 screenUV : VAR_SCREEN_UV;
};


Varyings BlitVertex(uint vertexID : SV_VertexID)
{
    Varyings output;
    output.positionCS = float4(
        vertexID <= 1 ? -1.0 : 3.0,
        vertexID == 1 ? 3.0 : -1.0,
        1.0, 1.0);
    output.screenUV = float2(
        vertexID <= 1 ? 0.0 : 2.0,
        vertexID == 1 ? 2.0 : 0.0);
    output.screenUV = output.screenUV * _BlitScaleBias.xy + _BlitScaleBias.zw;
    return output;
}

float4 BlitFragment(Varyings input) : SV_TARGET
{
    return SAMPLE_TEXTURE2D(_SrcTexture, sampler_linear_clamp, input.screenUV);
}
#endif
