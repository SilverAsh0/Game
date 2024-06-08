#ifndef CUSTOM_LIGHT_INCLUDED
#define CUSTOM_LIGHT_INCLUDED


#define  ADDITIONAL_MAX_LIGHTCOUNT 256


#include "../BRDF/SurfaceData.hlsl"
#include "Shadows.hlsl"

#include "TiledLight.hlsl"


struct Light
{
    float3 color; //光照颜色
    float3 direction; //光照方向
    float shadow; //灯光阴影系数
    float attenuation; //光照衰减
};

//用于ComputeShader中计算灯光索引
struct ComputeLight
{
    //0为dir，1为point
    int type;
    float4 position;
    float4 direction;
};


//MainLight 单独拆出来处理，
//一部分原因估计是是为了区分pixel与vertex形式，强制MainLight走pixel

float4 _MainLightColor;
float4 _MainLightDirection;

int _AdditionalLightsCount;

//目前需要在VulkanAPI下运行，不然会丢数据，蛮奇怪的
//至少Dx11是会丢数据
//应该将所有的dir放在一块的
//毕竟computeshader和stencil deferred对于dir的处理都有点没必要
//不过一般场景中也就几盏dirLight
//对于平行光xyz为方向，w为0
//对于point和spot，xyz为位置，w为半径
StructuredBuffer<float4> _AdditionalLightsPosition;
StructuredBuffer<float4> _AdditionalLightsColor;
//对于dir和point为0
//为聚光灯为光方向
StructuredBuffer<float4> _AdditionalLightsDirection;
//x对于dir为0,point和spot为1,
//y对于dir为1，point和spot为半径平方；
//z为聚光灯参数，w为聚光灯参数，对于dir和point为1
StructuredBuffer<float4> _AdditionalLightsAttention;

// #ifdef TILED_SHADING
// float4 _AdditionalLightsPosition[TILED_SHADING_MAX_LIGHTCOUNT];
// float4 _AdditionalLightsColor[TILED_SHADING_MAX_LIGHTCOUNT];
// float4 _AdditionalLightsDirection[TILED_SHADING_MAX_LIGHTCOUNT];
// float4 _AdditionalLightsAttention[TILED_SHADING_MAX_LIGHTCOUNT];
// // #elif CLUSTERED_SHADING
// // float4 _AdditionalLightsPosition[TILED_SHADING_MAX_LIGHTCOUNT];
// // float4 _AdditionalLightsColor[TILED_SHADING_MAX_LIGHTCOUNT];
// // float4 _AdditionalLightsDirection[TILED_SHADING_MAX_LIGHTCOUNT];
// // float4 _AdditionalLightsAttention[TILED_SHADING_MAX_LIGHTCOUNT];
// #else
// float4 _AdditionalLightsPosition[ADDITIONAL_MAX_LIGHTCOUNT];
// float4 _AdditionalLightsColor[ADDITIONAL_MAX_LIGHTCOUNT];
// float4 _AdditionalLightsDirection[ADDITIONAL_MAX_LIGHTCOUNT];
// float4 _AdditionalLightsAttention[ADDITIONAL_MAX_LIGHTCOUNT];
// #endif

int GetAdditionalLightCount()
{
    return _AdditionalLightsCount;
}

//距离衰减
float GetDistanceAttenuation(float distanceSqr, float2 attention)
{
    float r1 = distanceSqr * attention.x;
    float rMax = attention.y;
    float attenuation = Square(1 - saturate(r1 / rMax));
    return attenuation;
}

//角度衰减
float GetAngleAttenuation(float3 lightDir, float3 spotDir, float2 attention)
{
    float angle = dot(lightDir, spotDir);
    float t = saturate(angle * attention.x + attention.y);
    float attenuation = t * t;
    return attenuation;
}

Light GetMainLight(InputData input)
{
    Light light;
    light.direction = normalize(-_MainLightDirection.xyz);
    light.color = _MainLightColor.rgb;
    light.attenuation = 1;
    ShadowData shadow;
    shadow.positionWS = input.positionWS;
    shadow.normalWS = input.normalWS;
    shadow.viewDepth = input.viewDepth;
    light.shadow = SampleMainLightCascadeShadow(shadow);
    return light;
}


Light GetAdditionalLight(float3 positionWS, int index)
{
    Light light;
    light.color = _AdditionalLightsColor[index].xyz;
    float4 lightPosition = _AdditionalLightsPosition[index];
    float factor = _AdditionalLightsAttention[index].x;
    light.direction = normalize(lightPosition.xyz - positionWS * factor);

    float3 lightDir = lightPosition.xyz - positionWS;
    float distanceSqr = dot(lightDir, lightDir);
    light.attenuation = GetDistanceAttenuation(distanceSqr, _AdditionalLightsAttention[index].xy) *
        GetAngleAttenuation(light.direction, _AdditionalLightsDirection[index],
                            _AdditionalLightsAttention[index].zw);
    light.shadow = 1;
    return light;
}

ComputeLight GetAdditionalComputeLight(int index)
{
    ComputeLight light;
    light.position = _AdditionalLightsPosition[index];
    light.direction = _AdditionalLightsDirection[index];
    light.type = _AdditionalLightsAttention[index].x;
    return light;
}

int GetTiledLightIndex(float2 screenUV)
{
    screenUV.x *= _ScreenParams.x;
    screenUV.y *= _ScreenParams.y;
    int2 tileIndex = int2(screenUV.x / TILE_PIXEL_NUM_X, screenUV.y / TILE_PIXEL_NUM_Y);
    return max(tileIndex.x + tileIndex.y * _CameraTile.z, 0); //获得一维索引，有时候莫名其妙传进来的uv为负的
}

int GetTiledLightCount(float2 screenUV)
{
    int index = GetTiledLightIndex(screenUV);
    //return _TiledLightCountArray[index];
    return _TiledLightCount[index];
}

Light GetTiledLight(float3 positionWS, float2 screenUV, int i)
{
    int tileIndex = GetTiledLightIndex(screenUV) * TILE_MAX_LIGHTCOUNT + i;
    //int index = _TiledLightIndexArray[tileIndex];
    int index = _TiledLightIndex[tileIndex];
    return GetAdditionalLight(positionWS, index);
}

#endif
