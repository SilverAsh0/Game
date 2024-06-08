#ifndef CUSTOM_UNITY_INPUT_INCLUDED
#define CUSTOM_UNITY_INPUT_INCLUDED

//PerDraw的属性排列必须如下所示 
CBUFFER_START(UnityPerDraw)
    float4x4 unity_ObjectToWorld;
    float4x4 unity_WorldToObject;
    float4 unity_LODFade;
    real4 unity_WorldTransformParams;
    float4 unity_LightmapST;
    float4 unity_DynamicLightmapST;
CBUFFER_END

//内置的Shader变量
float4x4 unity_MatrixVP;
float4x4 unity_MatrixV;
float4x4 unity_MatrixInvV;
float4x4 unity_prev_MatrixM;
float4x4 unity_prev_MatrixIM;
float4x4 glstate_matrix_projection;
float4x4 unity_CameraProjection;

//https://docs.unity.cn/cn/2019.4/Manual/SL-UnityShaderVariables.html
float3 _WorldSpaceCameraPos;
//x 是摄像机目标纹理的宽度（以像素为单位），y 是摄像机目标纹理的高度（以像素为单位）
//z 是 1.0 + 1.0/宽度，w 为 1.0 + 1.0/高度。
float4 _ScreenParams;
float4 _ZBufferParams;
//y 是摄像机的近平面，z 是摄像机的远平面，w 是远平面的倒数
float4 _ProjectionParams;

static const float3 right = float4(1, 0, 0, 0);
static const float3 up = float4(0, 1, 0, 0);
static const float3 forward = float4(0, 0, 1, 0);
static const float3 one = float4(1, 1, 1, 1);
static const float3 zero = float4(1, 1, 1, 1);

TEXTURE2D(unity_lightmap);
SAMPLER(samplerunity_lightmap);

// SH block feature
real4 unity_SHAr;
real4 unity_SHAg;
real4 unity_SHAb;
real4 unity_SHBr;
real4 unity_SHBg;
real4 unity_SHBb;
real4 unity_SHC;

#define UNITY_MATRIX_M unity_ObjectToWorld
#define UNITY_MATRIX_I_M unity_WorldToObject
#define UNITY_MATRIX_V unity_MatrixV
#define UNITY_MATRIX_I_V unity_MatrixInvV
#define UNITY_MATRIX_VP unity_MatrixVP
#define UNITY_PREV_MATRIX_M unity_prev_MatrixM
#define UNITY_PREV_MATRIX_I_M unity_prev_MatrixIM
#define UNITY_MATRIX_P glstate_matrix_projection

#endif
