Shader "CustomRP/CustomLit"
{

    Properties
    {
        [HideInInspector]_WorkFlow("WorkFlow",Integer) = 1
        _BaseColor("BaseColor", Color) = (0.5, 0.5, 0.5, 1.0)
        _BaseTex("BaseTexture", 2D) = "white" {}
        _NormalTex("NormalTex", 2D) = "white" {}
        _NormalScale("NormalScale", Float) = 1
        _SpecularTex("SpecularTexture",2D) = "white" {}
        _Metallic ("Metallic", Float) = 1
        _Smoothness ("Smoothness", Float) = 1
        //        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Src Blend", Float) = 1
        //        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Dst Blend", Float) = 0
        //        [Toggle(_CLIPPING)]_Clipping ("Alpha Clipping", Float) = 0
        //        [Toggle(_PREMULTIPLY_ALPHA)] _PremulAlpha ("Premultiply Alpha", Float) = 0
        //        [Enum(Off, 0, On, 1)] _ZWrite ("Z Write", Float) = 1

    }

    SubShader
    {
        Tags
        {
            //自定义键值对
            "GBufferMaterialType" = "CustomLit"
        }

        Pass
        {
            Tags
            {
                "LightMode" = "ShadowCaster"
            }

            ColorMask 0

            HLSLPROGRAM
            #pragma target 3.5
            //#pragma shader_feature _CLIPPING
            #pragma multi_compile_instancing
            #pragma vertex ShadowCasterPassVertex
            #pragma fragment ShadowCasterPassFragment

            #include "Assets/CustomRP/Shaders/ShaderPass/ShadowCasterPass.hlsl"
            ENDHLSL
        }

        Pass
        {
            //Blend [_SrcBlend][_DstBlend]
            //ZWrite [_ZWrite]
            Tags
            {
                "LightMode" = "CustomLit"
            }
            HLSLPROGRAM
            #pragma vertex CustomLitPassVertex
            #pragma fragment CustomLitPassFragment
            // #pragma shader_feature _PREMULTIPLY_ALPHA
            // #pragma shader_feature _CLIPPING
            //是否设置了SpecularTex，如果没设置，就走默认的Metallic流程
            //记得同步到Gbuffer中去
            #pragma shader_feature_local _ _METALLIC _SPECULAR
            #pragma shader_feature_local _ _NORMALMAP

            #pragma enable_d3d11_debug_symbols
            //#pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile _ TILED_SHADING CLUSTERED_SHADING
            #pragma multi_compile _ _PCF3x3 _PCF5x5 _PCF7x7 _PCFRandom _PCSS _VSM
            // #pragma multi_compile _ _CASCADE_BLEND_SOFT _CASCADE_BLEND_DITHER
            #pragma target 3.5
            #include "Assets/CustomRP/Shaders/ShaderPass/CustomLitPass.hlsl"
            ENDHLSL
        }

        Pass
        {
            Tags
            {
                "LightMode" = "GBuffer"
            }
            HLSLPROGRAM
            #pragma vertex CustomLitGBufferPassVertex
            #pragma fragment CustomLitGBufferPassFragment
            #pragma enable_d3d11_debug_symbols
            //Forward有的feature，deferred也要有
            #pragma shader_feature_local _ _METALLIC _SPECULAR
            #pragma shader_feature_local _ _NORMALMAP
            #pragma shader_feature_local _ _ACCURATENORMAL
            #include "Assets/CustomRP/Shaders/ShaderPass/GBufferPass.hlsl"
            ENDHLSL
        }
    }
    CustomEditor "CustomLitShaderGUI"
}