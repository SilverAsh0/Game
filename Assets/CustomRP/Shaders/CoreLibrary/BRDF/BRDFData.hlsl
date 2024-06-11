#ifndef CUSTOM_BRDFDATA_INCLUDED
#define CUSTOM_BRDFDATA_INCLUDED

struct BRDFData
{
    float3 albedo;
    float3 specular;
    float metallic;
    float roughness;
};

#include "BRDF.hlsl"

//TODO：优化hlsl文件的依赖关系，不要传结构体进去，不然后面难维护

#define MIN_REFLECTIVITY 0.04

float OneMinusReflectivity(float metallic)
{
    float range = 1.0 - MIN_REFLECTIVITY;
    return range - metallic * range;
}

BRDFData GetBRDFData(SurfaceData surface)
{
    BRDFData brdf;

    float perceptualRoughness = PerceptualSmoothnessToPerceptualRoughness(surface.smoothness);
    brdf.roughness = PerceptualRoughnessToRoughness(perceptualRoughness);
    brdf.metallic = surface.metallic;

    #ifdef _SPECULAR
    brdf.albedo = surface.albedo;
    brdf.specular = surface.specular;
    #else
    float oneMinusReflectivity = OneMinusReflectivity(surface.metallic);
    //而对于金属来说其albedo为0
    brdf.albedo = surface.albedo * oneMinusReflectivity;
    //对于非金属，固定的最小反射率为0.04
    brdf.specular = lerp(MIN_REFLECTIVITY, surface.albedo, surface.metallic);
    #endif

    // #ifdef _PREMULTIPLY_ALPHA
    // brdf.diffuse *= surface.alpha;
    // #endif

    return brdf;
}


BRDFData GetBRDFDataSimple(SurfaceData surface)
{
    BRDFData brdf;
    brdf.albedo = surface.albedo;
    brdf.specular = surface.specular;
    brdf.metallic = surface.metallic;
    brdf.roughness = surface.smoothness;

    // #ifdef _PREMULTIPLY_ALPHA
    // brdf.diffuse *= surface.alpha;
    // #endif

    return brdf;
}


//URP BRDF
//TODO:有问题，需优化
float3 DirectBRDF(float3 L, float3 V, float3 N, BRDFData brdf)
{
    return SpecularStrength(L, V, N, brdf.roughness) * brdf.specular + brdf.albedo;
}

float3 MicrofacetBRDF(float3 L, float3 V, float3 N, BRDFData brdf)
{
    float3 H = normalize(L + V);
    float D = D_TrowbridgeReitzGGX(N, H, brdf.roughness);
    float G = V_SmithSchlickGGX(N, V, L, brdf.roughness);
    float3 F = F_Schlick(brdf.specular, V, H);
    float3 ks = F;
    float3 kd = one - F;
    //kd *= 1 - brdf.metallic; //不应该在这里加的
    float3 diffuse = kd * brdf.albedo / PI;
    float3 numerator = D * G * F;
    float denominator = 4.0 * max(dot(N, V), 0.001) * max(dot(N, L), 0.001);
    float3 specular = ks * numerator / denominator;
    return diffuse + specular;
}


//效果有点怪。。。
float3 BlinnPhongBRDF(float3 L, float3 V, float3 N, BRDFData brdf)
{
    float3 H = normalize(L + V);
    float exponent = BlinnPhong(H, N, clamp(brdf.roughness * 32, 1, 32));
    float3 diffuse = brdf.albedo / PI;
    float3 specular = float3(exponent, exponent, exponent) * (one - brdf.albedo);
    return diffuse + specular;
}

#endif
