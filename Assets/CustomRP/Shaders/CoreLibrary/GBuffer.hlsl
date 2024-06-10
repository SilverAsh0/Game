#ifndef CUSTOM_GBUFFER_INCLUDED
#define CUSTOM_GBUFFER_INCLUDED

#define GBUFFER_SAMPLER sampler_linear_clamp
SAMPLER(GBUFFER_SAMPLER);
TEXTURE2D(_GBuffer0); //0中存储albedo
TEXTURE2D(_GBuffer1); //1中存储F0
TEXTURE2D(_GBuffer2); //2中存储normal
TEXTURE2D(_GBuffer3); //3中存储position

struct FragmentOutput
{
    half4 GBuffer0 : SV_Target0;
    half4 GBuffer1 : SV_Target1;
    half4 GBuffer2 : SV_Target2;
    half4 GBuffer3 : SV_Target3;
};

float3 PackNormalSimple(float3 normal)
{
    normal += one;
    normal /= 2;
    return normal;
}

float3 UnpackNormalSimple(float3 normal)
{
    normal *= 2;
    normal -= one;
    return normal;
}

float2 Sign(float2 xy)
{
    return float2(xy.x >= 0 ? 1 : -1, xy.y >= 0 ? 1 : -1);
}

//八面体的代码直接看挺难懂的
//这里的八面体似乎不用再转到0-1存储了？
//部分情况下法线有点问题，集中在x轴上的法线出问题，待优化
//已修复，翻转问题
//结果体现为x方向上的出问题
//八面体打包
float2 PackNormalOct(float3 normal)
{
    //求交点，参数方程形式求解
    float2 xy = normal / (abs(normal.x) + abs(normal.y) + abs(normal.z));
    if (normal.z >= 0) //上四面，一定要大于等于0
    {
        return xy;
    }
    else
    {
        float2 temp = 1 - abs(xy.yx); //翻转
        float2 sign = Sign(xy); //定象限
        return temp * sign;
    }
}

//八面体解包
float3 UnpackNormalOct(float2 oct)
{
    float3 xyz = float3(oct.xy, 1 - abs(oct.x) - abs(oct.y));
    if (xyz.z >= 0) //上四面
    {
        return normalize(xyz);
    }
    else
    {
        float2 temp = 1 - abs(xyz.yx);
        float2 sign = Sign(xyz.xy);
        return normalize(float3(temp * sign, xyz.z));
    }
}

//输出的是表面属性，而不是什么BRDF属性
FragmentOutput SurfaceDataAndInputDataToGBuffer(SurfaceData surface, InputData input)
{
    FragmentOutput output;
    output.GBuffer0 = half4(surface.albedo, surface.alpha);
    output.GBuffer1 = half4(surface.metallic, surface.metallic, surface.metallic, surface.smoothness);
    output.GBuffer2 = half4(PackNormalOct(input.normalWS), 0, 0);
    //output.GBuffer2 = half4(PackNormalSimple(input.normalWS), 0);
    output.GBuffer3 = half4(input.positionWS, 1);
    return output;
}

//从GBuffer中读取Surface
SurfaceData SurfaceDataFromGBuffer(float2 uv)
{
    SurfaceData surface;
    float4 _gBuffer0 = SAMPLE_TEXTURE2D(_GBuffer0, GBUFFER_SAMPLER, uv);
    float4 _gBuffer1 = SAMPLE_TEXTURE2D(_GBuffer1, GBUFFER_SAMPLER, uv);
    surface.albedo = _gBuffer0.rgb;
    surface.alpha = _gBuffer0.a;
    surface.metallic = _gBuffer1.r;
    surface.specular = _gBuffer1.rrr;
    surface.smoothness = _gBuffer1.a;
    surface.dither = 0;
    return surface;
}

InputData InputDataFromGBuffer(float2 uv)
{
    InputData input;
    float4 _gBuffer2 = SAMPLE_TEXTURE2D(_GBuffer2, GBUFFER_SAMPLER, uv);
    float4 _gBuffer3 = SAMPLE_TEXTURE2D(_GBuffer3, GBUFFER_SAMPLER, uv);
    input.normalWS = UnpackNormalOct(_gBuffer2.xyz);
    //input.normalWS = UnpackNormalSimple(_gBuffer2.xyz);
    input.positionWS = _gBuffer3.xyz;
    input.viewDirWS = normalize(_WorldSpaceCameraPos - input.positionWS);
    //不是Scene窗口的朝向，因此要取负
    input.viewDepth = -TransformWorldToView(input.positionWS).z;
    input.uv = uv;
    return input;
}

#endif
