Shader "CustomRP/Unlit"
{

    Properties
    {
        _BaseTex("Texture", 2D) = "white" {}
        _BaseColor("Color", Color) = (1.0, 1.0, 1.0, 1.0)
        //_Cutoff ("Alpha Cutoff", Range(0.0, 1.0)) = 0.5
        //        [Toggle(_CLIPPING)]_Clipping ("Alpha Clipping", Float) = 0
        //        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Src Blend", Float) = 1
        //        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Dst Blend", Float) = 0
        //        [Enum(Off, 0, On, 1)] _ZWrite ("Z Write", Float) = 1
    }

    SubShader
    {

        Pass
        {
            Tags
            {
                "LightMode" = "CustomUnlit"
            }
            //            Blend [_SrcBlend][_DstBlend]
            //            ZWrite [_ZWrite]
            Cull Back
            HLSLPROGRAM
            #pragma vertex UnlitPassVertex
            #pragma fragment UnlitPassFragment
            //#pragma shader_feature _CLIPPING
            #include "Assets/CustomRP/Shaders/ShaderPass/UnlitPass.hlsl"
            ENDHLSL
        }
    }
}