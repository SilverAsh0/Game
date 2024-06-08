#ifndef CUSTOM_CORE_INCLUDE
#define CUSTOM_CORE_INCLUDE

float4 ComputeScreenPos(float4 positionCS)
{
    float4 o = positionCS * 0.5f;
    o.xy = float2(o.x, o.y * _ProjectionParams.x) + o.w;
    o.zw = positionCS.zw;
    return o;
}

float3x3 GetTBNMatrix(float3 t, float3 b, float3 n)
{
    float3x3 tbn = float3x3(t, b, n);
    return tbn;
}

// float3 PackNormal(float3 normal)
// {
//     normal += one;
//     normal /= 2;
//     return normal;
// }
//
// float3 UnpackNormal(float3 normal)
// {
//     normal *= 2;
//     normal -= one;
//     return normal;
// }

#endif
