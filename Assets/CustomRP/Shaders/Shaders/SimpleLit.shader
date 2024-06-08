Shader "CustomRP/SimpleLit"
{
    Properties
    {
        _BaseColor("BaseColor", Color) = (0.5, 0.5, 0.5, 1.0)
        _BaseTex("BaseTexture", 2D) = "white" {}
        _NormalTex("NormalTex", 2D) = "white" {}
        _NormalScale("NormalScale", Float) = 1
        [HideInInspector]_Metallic ("Metallic", Float) = 1
        _Smoothness ("Smoothness", Float) = 1
    }
    SubShader
    {
        Tags
        {
            "GBufferMaterialType" = "CustomLit"
        }
        Pass
        {
            Tags
            {
                "Lightmode" = "SimpleLit"
            }

            HLSLPROGRAM
            #include "../ShaderPass/SimpleLitPass.hlsl"
            #pragma shader_feature_local _ _NORMALMAP
            #pragma enable_d3d11_debug_symbols
            #pragma vertex SimpleLitPassVertex
            #pragma fragment SimpleLitPassFragment
            ENDHLSL
        }
    }
    CustomEditor "SimpleLitShaderGUI"
}