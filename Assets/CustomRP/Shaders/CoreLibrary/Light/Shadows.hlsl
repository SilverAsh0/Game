#ifndef CUSTOM_SHADOWS_INCLUDED
#define CUSTOM_SHADOWS_INCLUDED

#include "SoftShadow.hlsl"

#define MAX_CASCADES_COUNT 4

TEXTURE2D_SHADOW(_MainLightShadowTexture);

//TODO:硬件插值的问题，PCF泊松，PCSS
//但是PCF泊松好像不能直接利用硬件？？？
//包括PCSS也是不能利用硬件？？？

#define SHADOW_SAMPLER_POINT_CMP sampler_point_clamp_compare
SAMPLER_CMP(SHADOW_SAMPLER_POINT_CMP);

#define SHADOW_SAMPLER_LINEAR_CMP sampler_linear_clamp_compare
SAMPLER_CMP(SHADOW_SAMPLER_LINEAR_CMP);

#define SHADOW_SAMPLER sampler_point_clamp
SAMPLER(SHADOW_SAMPLER);

struct ShadowData
{
    float3 positionWS;
    float3 normalWS;
    float viewDepth;
};


//x为1/_MaxShadowDistance
//y为1/_DistanceFade;
//z为1/_CascadeFade;
//w为_MaxShadowDistance
float4 _FadeParam;

//x为Softness，越大，阴影越软，阴影越大
float4 _SoftParam;

//x为ShadowStrength，y为Shadow纹理大小，zShadow为纹理大小的倒数
float4 _MainLightShadowParam;
float4x4 _MainLightShadowMatrices[MAX_CASCADES_COUNT];

int _CascadeCount;
//每个级联的纹素大小，用于施加法线偏移
float _CascadeNormalBias[MAX_CASCADES_COUNT];
//w为级联球的半径平方
float4 _CascadeCullingSpheres[MAX_CASCADES_COUNT];

float GetDistanceFadeShadowFactor(float viewDepth)
{
    return saturate((1 - viewDepth * _FadeParam.x) * _FadeParam.y);
}

float GetCascadeFadeShadowFactor(float distance, float radius)
{
    return saturate((1 - distance / radius) * _FadeParam.z);
}

int GetCascadeIndex(float3 positionWS)
{
    for (int i = 0; i < _CascadeCount; i++)
    {
        float disSquare = SquareLength(positionWS.xyz, _CascadeCullingSpheres[i].xyz);
        if (disSquare <= _CascadeCullingSpheres[i].w)
        {
            return i;
        }
    }
    return MAX_CASCADES_COUNT;
}

float GetShadowFadeFactor(ShadowData input, int index)
{
    float disSquare = SquareLength(input.positionWS.xyz, _CascadeCullingSpheres[index].xyz);
    float fadeFactor = GetDistanceFadeShadowFactor(input.viewDepth);

    if (index == _CascadeCount - 1)
    {
        fadeFactor *= GetCascadeFadeShadowFactor(disSquare, _CascadeCullingSpheres[index].w);
    }
    return fadeFactor;
}

float GetCascadeBlendFactor(ShadowData input, int index)
{
    float blendFactor = 1; // 1是倾向于前一个级联，0时倾向于后一个级联
    if (index != _CascadeCount - 1)
    {
        float disSquare = SquareLength(input.positionWS.xyz, _CascadeCullingSpheres[index].xyz);
        blendFactor = GetCascadeFadeShadowFactor(disSquare, _CascadeCullingSpheres[index].w);
    }
    return blendFactor;
}

float SampleCascadeShadow(float3 shadowCoord)
{
    return SAMPLE_TEXTURE2D_SHADOW(_MainLightShadowTexture, SHADOW_SAMPLER_LINEAR_CMP, shadowCoord);;
}

float SampleNextCascadeShadow(ShadowData input, int index)
{
    //采样下一个级联
    float3 positionWS = input.positionWS + _CascadeNormalBias[index + 1] * input.normalWS;
    float4 positionCS = mul(_MainLightShadowMatrices[index + 1], float4(positionWS, 1));
    float3 shadowCoord = positionCS.xyz / positionCS.w;
    float shadow = SampleCascadeShadow(shadowCoord);
    return shadow;
}

/**
 * Gets the cascade weights based on the world position of the fragment and the poisitions of the split spheres for each cascade.
 * Returns a float4 with only one component set that corresponds to the appropriate cascade.
 */
//这种方式采样级联也挺不错的，urp似乎就是这种
float4 GetCascadeWeights(float3 positionWS)
{
    float3 fromCenter0 = positionWS.xyz - _CascadeCullingSpheres[0].xyz;
    float3 fromCenter1 = positionWS.xyz - _CascadeCullingSpheres[1].xyz;
    float3 fromCenter2 = positionWS.xyz - _CascadeCullingSpheres[2].xyz;
    float3 fromCenter3 = positionWS.xyz - _CascadeCullingSpheres[3].xyz;
    float4 distances2 = float4(dot(fromCenter0, fromCenter0), dot(fromCenter1, fromCenter1),
                               dot(fromCenter2, fromCenter2), dot(fromCenter3, fromCenter3));
    float4 cascadeRadius = float4(_CascadeCullingSpheres[0].w, _CascadeCullingSpheres[1].w, _CascadeCullingSpheres[2].w,
                                  _CascadeCullingSpheres[3].w);
    float4 weights = float4(distances2 < cascadeRadius);
    weights.yzw = saturate(weights.yzw - weights.xyz);
    return weights;
}

float GetScale(float4 cascadeWeights)
{
    float scale = 1.0;
    scale = cascadeWeights.y > 0.0 ? 2.0 : scale;
    scale = cascadeWeights.z > 0.0 ? 4.0 : scale;
    scale = cascadeWeights.w > 0.0 ? 8.0 : scale;
    return 1.0 / scale;
}

float SampleMainLightCascadeShadow(ShadowData input)
{
    if (input.viewDepth >= _FadeParam.w)
        return 1;

    int index = GetCascadeIndex(input.positionWS);

    if (index >= MAX_CASCADES_COUNT)
        return 1;

    float strength = _MainLightShadowParam.x;
    float fadeFactor = GetShadowFadeFactor(input, index);

    // #ifdef _CASCADE_BLEND_DITHER
    // float blendFactor = GetCascadeBlendFactor(input, index);
    // if (blendFactor < 1.0f && blendFactor < surface.dither)
    // {
    //     index += 1;
    // }
    // #endif

    //法线偏置
    float3 positionWS = input.positionWS + _CascadeNormalBias[index] * input.normalWS * _FadeParam.z;
    float4 positionCS = mul(_MainLightShadowMatrices[index], float4(positionWS, 1));
    float3 shadowCoord = positionCS.xyz / positionCS.w;

    //软阴影
    #ifdef PCF
    
    float2 textureSize = _MainLightShadowParam.yz;
    float shadow = SamplePCF(shadowCoord, textureSize,
                             TEXTURE2D_ARGS(_MainLightShadowTexture, SHADOW_SAMPLER_LINEAR_CMP));
    
    #elif _PCSS
    
    float textureSize = _MainLightShadowParam.z;
    float softness = _SoftParam.x;
    float4 cascadeWeights = GetCascadeWeights(positionWS);
    //越大的级联越分散
    float scale = GetScale(cascadeWeights);
    float shadow = SamplePCSS(shadowCoord, textureSize, softness, scale,
                              TEXTURE2D_ARGS(_MainLightShadowTexture, SHADOW_SAMPLER),
                              TEXTURE2D_SHADOW_ARGS(_MainLightShadowTexture, SHADOW_SAMPLER_POINT_CMP));
    #else
    float shadow = SampleCascadeShadow(shadowCoord);
    #endif

    //采样下一级联进行混合的方式在边界处下还是很硬
    //在1024分辨率下问题非常显著
    //URP也没有完美解决该问题...
    //个人感觉抖动在表现上要好于前者，但是移动摄像机会发生闪烁
    // #ifdef _CASCADE_BLEND_SOFT
    // float blendFactor = GetCascadeBlendFactor(input , index);
    // if (blendFactor < 1.0f)
    // {
    //     float nextShadow = SampleNextCascadeShadow(input ,index);
    //     shadow = lerp(nextShadow, shadow, blendFactor);
    // }
    // #endif

    return lerp(1, shadow, fadeFactor * strength);
}

#endif
