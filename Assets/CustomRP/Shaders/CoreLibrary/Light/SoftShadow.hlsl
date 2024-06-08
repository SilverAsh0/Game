#ifndef SOFT_SHADOW_INCLUDED
#define SOFT_SHADOW_INCLUDED

#define PCF

#ifdef _PCF3x3
        #define PCF_FILTER_SAMPLES 4
        #define PCF_FILTER_SETUP SampleShadow_ComputeSamples_Tent_3x3
#elif _PCF5x5
        #define PCF_FILTER_SAMPLES 9
        #define PCF_FILTER_SETUP SampleShadow_ComputeSamples_Tent_5x5
#elif _PCF7x7
        #define PCF_FILTER_SAMPLES 16
        #define PCF_FILTER_SETUP SampleShadow_ComputeSamples_Tent_7x7
#elif _PCFRandom
        #define PCF_FILTER_SAMPLES 16
        #define PCF_FILTER_SETUP SampleShadow_ComputeSamples_Random
#else
#undef PCF
#endif

#define PCSS_SAMPLES 32

#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Shadow/ShadowSamplingTent.hlsl"

//定义字面量应该加static关键字
static const float2 poissonDisk[64] = {
    float2(0.0617981, 0.07294159),
    float2(0.6470215, 0.7474022),
    float2(-0.5987766, -0.7512833),
    float2(-0.693034, 0.6913887),
    float2(0.6987045, -0.6843052),
    float2(-0.9402866, 0.04474335),
    float2(0.8934509, 0.07369385),
    float2(0.1592735, -0.9686295),
    float2(-0.05664673, 0.995282),
    float2(-0.1203411, -0.1301079),
    float2(0.1741608, -0.1682285),
    float2(-0.09369049, 0.3196758),
    float2(0.185363, 0.3213367),
    float2(-0.1493771, -0.3147511),
    float2(0.4452095, 0.2580113),
    float2(-0.1080467, -0.5329178),
    float2(0.1604507, 0.5460774),
    float2(-0.4037193, -0.2611179),
    float2(0.5947998, -0.2146744),
    float2(0.3276062, 0.9244621),
    float2(-0.6518704, -0.2503952),
    float2(-0.3580975, 0.2806469),
    float2(0.8587891, 0.4838005),
    float2(-0.1596546, -0.8791054),
    float2(-0.3096867, 0.5588146),
    float2(-0.5128918, 0.1448544),
    float2(0.8581337, -0.424046),
    float2(0.1562584, -0.5610626),
    float2(-0.7647934, 0.2709858),
    float2(-0.3090832, 0.9020988),
    float2(0.3935608, 0.4609676),
    float2(0.3929337, -0.5010948),
    float2(-0.8682281, -0.1990303),
    float2(-0.01973724, 0.6478714),
    float2(-0.3897587, -0.4665619),
    float2(-0.7416366, -0.4377831),
    float2(-0.5523247, 0.4272514),
    float2(-0.5325066, 0.8410385),
    float2(0.3085465, -0.7842533),
    float2(0.8400612, -0.200119),
    float2(0.6632416, 0.3067062),
    float2(-0.4462856, -0.04265022),
    float2(0.06892014, 0.812484),
    float2(0.5149567, -0.7502338),
    float2(0.6464897, -0.4666451),
    float2(-0.159861, 0.1038342),
    float2(0.6455986, 0.04419327),
    float2(-0.7445076, 0.5035095),
    float2(0.9430245, 0.3139912),
    float2(0.0349884, -0.7968109),
    float2(-0.9517487, 0.2963554),
    float2(-0.7304786, -0.01006928),
    float2(-0.5862702, -0.5531025),
    float2(0.3029106, 0.09497032),
    float2(0.09025345, -0.3503742),
    float2(0.4356628, -0.0710125),
    float2(0.4112572, 0.7500054),
    float2(0.3401214, -0.3047142),
    float2(-0.2192158, -0.6911137),
    float2(-0.4676369, 0.6570358),
    float2(0.6295372, 0.5629555),
    float2(0.1253822, 0.9892166),
    float2(-0.1154335, 0.8248222),
    float2(-0.4230408, -0.7129914),
};

//一种伪随机
float random(float3 seed, int i)
{
    float4 seed4 = float4(seed, i);
    float dot_product = dot(seed4, float4(12.9898, 78.233, 45.164, 94.673));
    return frac(sin(dot_product) * 43758.5453);
}

float2 RotateUV(float3 coord, float2 offset, int i)
{
    //这里的随机也可以直接采样噪声图
    float angle = 2.0 * PI * random(coord * 1000.0, i);
    float s = sin(angle);
    float c = cos(angle);

    // 直接乘上旋转矩阵
    offset = float2(offset.x * c + offset.y * s, offset.x * -s + offset.y * c);
    return coord.xy + offset;
}

//这里使用随机旋转泊松采样
//TODO：可以实现一下分层泊松采样
//随机泊松采样+级联抖动混合，1+1大于2了属于是
//此外大核心的随机泊松采样会严重加剧自阴影的情况
void SampleShadow_ComputeSamples_Random(real4 shadowMapTexture_TexelSize, real3 coord,
                                        out real fetchesWeights[16],
                                        out real2 fetchesUV[16])
{
    //在8x8滤波核的大小上进行，这个也可以做成参数
    float filterSize = 3;
    for (int i = 0; i < 16; i++)
    {
        // 直接乘上旋转矩阵
        float2 offset = poissonDisk[i] * shadowMapTexture_TexelSize.x * filterSize;
        fetchesUV[i] = RotateUV(coord, offset, i);
        fetchesWeights[i] = 1.f / 16;
    }
}

float SamplePCF(float3 shadowCoord, float2 textureSize,TEXTURE2D_SHADOW_PARAM(tex, samplerTex))
{
    float shadow = 0;
    #ifdef PCF
    real fetchesWeights[PCF_FILTER_SAMPLES];
    real2 fetchesUV[PCF_FILTER_SAMPLES];
    real4 size = textureSize.yyxx;
    PCF_FILTER_SETUP(size, shadowCoord, fetchesWeights, fetchesUV);
    for (int i = 0; i < PCF_FILTER_SAMPLES; i++)
    {
        float3 newShadowCoord = float3(fetchesUV[i].xy, shadowCoord.z);
        shadow += fetchesWeights[i] * SAMPLE_TEXTURE2D_SHADOW(tex, samplerTex, newShadowCoord);
    }
    #endif

    return shadow;
}

//该PCSS算法参考自https://github.com/TheMasonX/UnityPCSS
//想让这个核心的大小都会受到哪些效果影响，以及不受哪些参数影响等等
//可以考虑实现一个基于LightSize版本的，该种实现并未严格遵循公式
//是否需要线性深度？不需要，因为正交
//TOOD:优化参数的直观性，为1的时候效果非常弱，约等于没有
float AverageBlockerDepth(float3 shadowCoord, float searchSize,
                          TEXTURE2D_PARAM(tex, samplerTex))
{
    float aveBlockerDepth = 0;
    float blockerDepth = 0;
    float blockerCount = 0.001f;

    for (int i = 0; i < PCSS_SAMPLES; i++)
    {
        float2 offset = poissonDisk[i] * searchSize;
        //旋转优化，以避免噪声抖动
        float2 coord = RotateUV(shadowCoord, offset, i);
        float value = SAMPLE_TEXTURE2D(tex, samplerTex, coord);
        //TODO：考虑翻转的情况，不过目前来说似乎没用，毕竟深度是自己控制写入？
        #ifdef UNITY_REVERSED_Z
        if (value > shadowCoord.z)
        #else
        if (value < shadowCoord.z)
        #endif
        {
            blockerDepth += value;
            blockerCount += 1.0;
        }
    }

    aveBlockerDepth = blockerDepth / blockerCount;
    #ifdef UNITY_REVERSED_Z
    aveBlockerDepth = 1 - aveBlockerDepth;
    #endif
    return aveBlockerDepth;
}

//根据BlockerDepth获取最终的PCFFilterSize
float GetPCFFilterSize(float3 shadowCoord, float textureSize, float softness, float scale,
                       TEXTURE2D_PARAM(tex, samplerTex))
{
    float depth = shadowCoord.z;
    #ifdef UNITY_REVERSED_Z
    depth = 1 - depth;
    #endif

    //如果searchSize小于1，应该跳过采样了，不然白白采了32个样本
    float searchSize = softness * scale * (depth - .02f) * textureSize / depth;
    float blockerDepth = AverageBlockerDepth(shadowCoord, searchSize,TEXTURE2D_ARGS(tex, samplerTex));

    if (blockerDepth == 0) return 0;

    //见到有些写法用世界坐标，NDC，线性深度等等，由于是正交，因此没有必要
    //和常规求半影不同，这里直接做一个减法，似乎是没必要用LightSize
    float penumbra = depth - blockerDepth;
    return penumbra;
}

float SamplePCSS(float3 shadowCoord, float textureSize, float softness, float scale,TEXTURE2D_PARAM(tex, samplerTex),
                 TEXTURE2D_SHADOW_PARAM(texShadow, sampleTexShadow))
{
    float filterSize = GetPCFFilterSize(shadowCoord, textureSize, softness, scale,TEXTURE2D_ARGS(tex, samplerTex));

    //penumbra = 1.0 - pow(1.0 - penumbra, SoftnessFalloff);

    //跳过采样
    if (filterSize == 0) return SAMPLE_TEXTURE2D_SHADOW(texShadow, sampleTexShadow, shadowCoord);

    float shadow = 0;
    filterSize *= textureSize * softness * scale;
    for (int i = 0; i < PCSS_SAMPLES; i++)
    {
        float2 offset = poissonDisk[i] * filterSize;
        float2 coord = RotateUV(shadowCoord, offset, i);
        shadow += SAMPLE_TEXTURE2D_SHADOW(texShadow, sampleTexShadow, float3(coord,shadowCoord.z));
    }

    return shadow / PCSS_SAMPLES;
}

#endif
