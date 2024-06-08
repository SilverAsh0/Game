Shader "Hidden/StencilDeferred"
{
    SubShader
    {
        ZWrite Off
        ZTest Always
        Pass
        {
            Tags
            {
                "LightMode" = "StencilVolume"
            }

            HLSLPROGRAM
            #include "../ShaderPass/StencilDeferredPass.hlsl"
            #pragma enable_d3d11_debug_symbols

            #pragma vertex StencilVolumeVertex
            #pragma fragment StencilVolumeFragment
            ENDHLSL
        }

        Pass
        {
            Tags
            {
                "LightMode" = "SingleLitPass"
            }

            HLSLPROGRAM
            #include "../ShaderPass/StencilDeferredPass.hlsl"
            #pragma enable_d3d11_debug_symbols

            #pragma vertex StencilSingleVertex
            #pragma fragment StencilSingleFragment
            ENDHLSL
        }

        //        Pass
        //        {
        //            Tags
        //            {
        //                "LightMode" = "DirectionalCustomLit"
        //            }
        //            
        //            HLSLPROGRAM
        //            ENDHLSL
        //        }
        //        
        //        Pass
        //        {
        //            Tags
        //            {
        //                "LightMode" = "DirectionalSimpleLit"
        //            }
        //            
        //            HLSLPROGRAM
        //            ENDHLSL
        //        }
        //                
        //        Pass
        //        {
        //            Tags
        //            {
        //                "LightMode" = "PunctualCustomLit"
        //            }
        //            
        //            HLSLPROGRAM
        //            ENDHLSL
        //        }
        //        
        //        Pass
        //        {
        //            Tags
        //            {
        //                "LightMode" = "PunctualSimpleLit"
        //            }
        //            
        //            HLSLPROGRAM
        //            ENDHLSL
        //        }
    }

}