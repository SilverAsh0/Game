#ifndef CUSTOM_BRDF_INCLUDED
#define CUSTOM_BRDF_INCLUDED

//！！！！不要除零！！！！

float SpecularStrength(float3 L, float3 V, float3 N, float rough)
{
    float3 H = normalize(L + V);
    float nh2 = Square(saturate(dot(N, H)));
    float lh2 = Square(saturate(dot(L, H)));
    float r2 = Square(rough);
    float d2 = Square(nh2 * (r2 - 1.0) + 1.00001);
    float normalization = rough * 4.0 + 2.0;
    return r2 / (d2 * max(0.1, lh2) * normalization);
}

//法线分布函数
float D_TrowbridgeReitzGGX(float3 N, float3 H, float rough)
{
    float rough2 = rough * rough;
    float NdotH = max(dot(N, H), 0.0);
    float NdotH2 = NdotH * NdotH;

    float nom = rough2;
    float denom = NdotH2 * (rough2 - 1.0) + 1.0;
    denom = PI * denom * denom;

    return nom / denom;
}

float V_SmithSchlickGGX(float3 N, float3 V, float3 L, float rough)
{
    float NoV = max(dot(N, V), 0.0);
    float NoL = max(dot(N, L), 0.0);
    float r = (rough + 1.0);
    float k = (r * r) / 8.0;
    float ggx1 = NoV / (NoV * (1.0 - k) + k);
    float ggx2 = NoL / (NoL * (1.0 - k) + k);
    return ggx1 * ggx2;
}

//菲涅尔函数
float3 F_Schlick(float3 F0, float3 V, float3 H)
{
    float VoH = max(dot(V, H), 0.0);
    return F0 + (1 - F0) * pow(1 - VoH, 5);
}

float3 BlinnPhong_Fixed(real3 T, real3 H, real specularExponent)
{
    real TdotH = dot(T, H);
    real sinTHSq = saturate(1.0 - TdotH * TdotH);

    real dirAttn = saturate(TdotH + 1.0);

    real n = specularExponent;
    real norm = (n + 2) * rcp(2 * PI);

    return dirAttn * norm * PositivePow(sinTHSq, 0.5 * n);
}

float BlinnPhong(half3 H, half3 N, half smoothness)
{
    half NoH = half(saturate(dot(N, H)));
    half modifier = pow(NoH, smoothness);
    return modifier;
}

#endif
