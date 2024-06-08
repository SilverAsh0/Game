#ifndef CUSTOM_SURFACE_INCLUDED
#define CUSTOM_SURFACE_INCLUDED

CBUFFER_START(UnityPerMaterial)
    float4 _BaseColor;
    float4 _BaseTex_ST;
    float _NormalScale;
    float _Metallic;
    float _Smoothness;
    //float _Cutoff;
CBUFFER_END

TEXTURE2D(_BaseTex);
SAMPLER(sampler_BaseTex);
TEXTURE2D(_SpecularTex);
SAMPLER(sampler_SpecularTex);
#ifdef _NORMALMAP
TEXTURE2D(_NormalTex);
//法线的滤波问题
SAMPLER(sampler_NormalTex);
#endif
//#ifdef _PARALLXMAP
TEXTURE2D(_ParallxTex);
SAMPLER(sampler_ParallxTex);
//#endif

#ifdef LIGHTMAP_ON
#define GI_ATTRIBUTE_DATA float2 lightmapUV : TEXCOORD1;
#define GI_VARYINGS_DATA float2 lightmapUV : VAR_LIGHT_MAP_UV;
#define GI_INPUT_DATA float2 lightmapUV;
#define TRANSFER_GI_DATA(input, output) output.lightmapUV = input.lightmapUV;
#define GI_FRAGMENT_DATA(input) input.lightmapUV
#else
#define GI_ATTRIBUTE_DATA
#define GI_VARYINGS_DATA
#define GI_INPUT_DATA
#define TRANSFER_GI_DATA(input, output)
#define GI_FRAGMENT_DATA(input) float2(0,0)
#endif

struct SurfaceData
{
    float3 albedo;
    float3 specular;
    float alpha;
    float metallic;
    float smoothness;
    float dither;
};

struct InputData
{
    float3 positionWS;
    float4 positionCS;
    float3 viewDirWS;
    float3 normalWS;
    float3 tangentWS;
    float3 bitangentWS;
    float2 uv;
    float2 screenUV;
    float viewDepth;
    GI_INPUT_DATA
};

struct Attributes
{
    float3 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float4 tangentOS : TANGENT;
    float2 uv : TEXCOORD0;
    GI_ATTRIBUTE_DATA
};

struct Varyings
{
    float4 positionSV : SV_POSITION;
    float2 uv : TEXCOORD0;
    float3 positionWS : TEXCOORD1;
    float4 positionCS :TEXCOORD2;
    float3 normalWS : TEXCOORD3;
    float4 tangentWS:TEXCOORD4;
    GI_VARYINGS_DATA
};

#include "BRDFData.hlsl"

InputData GetInputData(Varyings varyings)
{
    InputData output;
    output.positionWS = varyings.positionWS;
    output.viewDirWS = normalize(_WorldSpaceCameraPos - varyings.positionWS);
    //不是Scene窗口的朝向，因此要取负
    output.viewDepth = -TransformWorldToView(varyings.positionWS).z;
    output.normalWS = normalize(varyings.normalWS); //归一化，线性插值无法保持归一化
    output.tangentWS = normalize(varyings.tangentWS.xyz);
    //乘以w,unity要这样做
    output.bitangentWS = cross(output.normalWS, output.tangentWS) * varyings.tangentWS.w;
    output.uv = varyings.uv;
    output.positionCS = varyings.positionCS;
    output.screenUV = varyings.positionCS.xy / varyings.positionCS.w;
    TRANSFER_GI_DATA(input, output)
    return output;
}

SurfaceData GetSurfaceData(inout InputData input)
{
    SurfaceData surface = (SurfaceData)0;

    float2 uv = input.uv;

    #ifdef _PARALLXMAP
    float2 vxy = input.viewDirWS.xy;
    float vz = input.viewDirWS.z;
    float h = SAMPLE_TEXTURE2D(_ParallxTex, sampler_ParallxTex, uv);
    //input.uv = uv + (h * vxy) / vz; 写法一，但是视角过低时出问题
    //input.uv = uv + h * vxy; //写法二，将其限制成圆形
    //写法三，陡峭视差映射
    //写法四，视差遮挡映射
    #endif


    float4 albedo = SAMPLE_TEXTURE2D(_BaseTex, sampler_BaseTex, input.uv);
    surface.albedo = albedo.rgb;
    surface.alpha = albedo.a;

    float4 specular = SAMPLE_TEXTURE2D(_SpecularTex, sampler_SpecularTex, input.uv);

    //回头优化写法
    #ifdef _METALLIC
    surface.metallic = specular.r;
    surface.specular = specular.rgb;//没用，后继会覆盖
    surface.smoothness = specular.a;
    surface.metallic *= _Metallic;
    surface.smoothness *= _Smoothness;
    #elif _SPECULAR
    surface.metallic = specular.r;
    surface.specular = specular.rgb;
    surface.smoothness = specular.a;
    surface.metallic *= _Metallic;
    surface.smoothness *= _Smoothness;
    #else
    surface.metallic = _Metallic;
    surface.specular = _Metallic.rrr;
    surface.smoothness = _Smoothness;
    #endif

    #ifdef _NORMALMAP
    float4 texel = SAMPLE_TEXTURE2D(_NormalTex, sampler_NormalTex, input.uv);
    float3 normal = UnpackNormal(texel);
    normal.xy *= _NormalScale;
    normal.z = sqrt(saturate(1 - dot(normal.xy, normal.xy)));
    float3x3 tbn = GetTBNMatrix(input.tangentWS, input.bitangentWS, input.normalWS);
    input.normalWS = TransformTangentToWorld(normal, tbn, true);
    #endif


    #ifdef _CASCADE_BLEND_DITHER
    surface.dither = InterleavedGradientNoise(input.positionCS.xy,0);
    #else
    surface.dither = 0;
    #endif
    return surface;
}

#endif
