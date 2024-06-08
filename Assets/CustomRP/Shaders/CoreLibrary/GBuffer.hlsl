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
    half4 GBuffer3 : SV_Target3; // Camera color attachment
};

//输出的是表面属性，而不是什么BRDF属性
FragmentOutput SurfaceDataAndInputDataToGBuffer(SurfaceData surface, InputData input)
{
    FragmentOutput output;
    output.GBuffer0 = half4(surface.albedo, surface.alpha);
    output.GBuffer1 = half4(surface.metallic, surface.metallic, surface.metallic, surface.smoothness);
    output.GBuffer2 = half4(input.normalWS, 1);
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
    input.normalWS = _gBuffer2.xyz;
    input.positionWS = _gBuffer3.xyz;
    input.viewDirWS = normalize(_WorldSpaceCameraPos - input.positionWS);
    //不是Scene窗口的朝向，因此要取负
    input.viewDepth = -TransformWorldToView(input.positionWS).z;
    input.uv = uv;
    return input;
}

#endif
