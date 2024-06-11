Shader "Hidden/DeferredShading"
{
    SubShader
    {
        ZWrite Off
        ZTest Always
        Pass//用于写入光锥体的Pass
        {
            Tags
            {
                "LightMode" = "StencilVolume"
            }

            HLSLPROGRAM
            #include "../ShaderPass/DeferredShadingPass.hlsl"
            #pragma enable_d3d11_debug_symbols

            #pragma vertex StencilVolumeVertex
            #pragma fragment StencilVolumeFragment
            ENDHLSL
        }

        Pass
        {
            Tags
            {
                "LightMode" = "CustomLitPass"
            }

            HLSLPROGRAM
            #include "../ShaderPass/DeferredShadingPass.hlsl"
            #pragma enable_d3d11_debug_symbols

            #pragma vertex CustomLitDeferredVertex
            #pragma fragment CustomLitDeferredFragment
            ENDHLSL
        }

        Pass
        {
            Tags
            {
                "LightMode" = "SimpleLitPass"
            }

            HLSLPROGRAM
            #include "../ShaderPass/DeferredShadingPass.hlsl"
            #pragma enable_d3d11_debug_symbols

            #pragma vertex CustomLitDeferredVertex
            #pragma fragment CustomLitDeferredFragment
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