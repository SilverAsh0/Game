Shader "Hidden/DeferredShading"
{
    Properties
    {
        _ReadMask("",Integer) = 0
        
        _CustomLitRef("",Integer) = 0
        
        _SimpleLitRef("",Integer) = 0
    }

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
                "LightMode" = "CustomUnlitPass"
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
                "LightMode" = "CustomLitPass"
            }
            Stencil
            {
                Comp Equal
                Ref [_CustomLitRef]
                ReadMask [_ReadMask]
                //必须也设置WriteMask，
                //不然ReadMask设置不上，好奇怪
                WriteMask 0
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
            Stencil
            {
                Comp Equal
                Ref [_SimpleLitRef]
                ReadMask [_ReadMask]
                //必须也设置WriteMask，
                //不然ReadMask设置不上，好奇怪
                WriteMask 0
            }
            HLSLPROGRAM
            #include "../ShaderPass/DeferredShadingPass.hlsl"
            #pragma enable_d3d11_debug_symbols

            #pragma vertex SimpleLitDeferredVertex
            #pragma fragment SimpleLitDeferredFragment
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