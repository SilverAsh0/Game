#ifndef CUSTOM_SHADOW_CASTER_PASS_INCLUDED
#define CUSTOM_SHADOW_CASTER_PASS_INCLUDED

#include "../CoreLibrary/Common.hlsl"


float4 ShadowCasterPassVertex(float3 positionOS: POSITION): SV_POSITION
{
    // float3 positionWS = TransformObjectToWorld(positionOS);
    // positionWS.z = min(positionWS.z, -_ProjectionParams.y);
    float4 positionCS = TransformObjectToHClip(positionOS);
    #if UNITY_REVERSED_Z
    positionCS.z = min(positionCS.z, positionCS.w * UNITY_NEAR_CLIP_VALUE);
    #else
    positionCS.z = max(positionCS.z, positionCS.w * UNITY_NEAR_CLIP_VALUE);
    #endif
    return positionCS;
}

void ShadowCasterPassFragment()
{
}
#endif
