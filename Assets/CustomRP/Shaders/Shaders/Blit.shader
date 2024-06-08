Shader "Hidden/Blit"
{

    SubShader
    {
        
        HLSLPROGRAM
        ENDHLSL
        
        Pass
        {
            ZTest Always
            ZWrite Off
            Blend off
            Cull Off
            HLSLPROGRAM
            #pragma vertex BlitVertex
            #pragma fragment BlitFragment

            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Assets/CustomRP/Shaders/ShaderPass/BlitPass.hlsl"
            ENDHLSL
        }
    }
}