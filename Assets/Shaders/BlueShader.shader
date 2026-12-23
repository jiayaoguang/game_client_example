Shader "Effect/TransparentRim_URP"
{
    Properties
    {
        _RimColor("Rim Color", Color) = (0.5, 0.5, 0.5, 0.5)
        _InnerColor("Inner Color", Color) = (0.5, 0.5, 0.5, 0.5)
        _InnerColorPower("Inner Color Power", Range(0.0, 1.0)) = 0.5
        _RimPower("Rim Power", Range(0.0, 5.0)) = 2.5
        _AlphaPower("Alpha Rim Power", Range(0.0, 8.0)) = 4.0
        _AllPower("All Power", Range(0.0, 10.0)) = 1.0
    }

    SubShader
    {
        Tags 
        { 
            "RenderType" = "Transparent" 
            "Queue" = "Transparent" 
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _SHADOWS_SOFT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 viewDirWS : TEXCOORD2;
            };

            // Properties
            CBUFFER_START(UnityPerMaterial)
                float4 _RimColor;
                float4 _InnerColor;
                float _InnerColorPower;
                float _RimPower;
                float _AlphaPower;
                float _AllPower;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs vertexInput = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normalInput = GetVertexNormalInputs(input.normalOS);

                output.positionCS = vertexInput.positionCS;
                output.positionWS = vertexInput.positionWS;
                output.normalWS = normalInput.normalWS;
                output.viewDirWS = GetCameraPositionWS() - vertexInput.positionWS;

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // Normalize directions
                float3 normalWS = normalize(input.normalWS);
                float3 viewDirWS = normalize(input.viewDirWS);

                // Rim effect
                half rim = 1.0 - saturate(dot(viewDirWS, normalWS));
                half rimTerm = pow(rim, _RimPower);
                half alphaRim = pow(rim, _AlphaPower);

                // Final color
                half3 rimColor = _RimColor.rgb * rimTerm * _AllPower;
                half3 innerColor = _InnerColor.rgb * 2.0 * _InnerColorPower;
                half3 finalColor = rimColor + innerColor;

                // Final alpha
                half finalAlpha = alphaRim * _AllPower;

                return half4(finalColor, finalAlpha);
            }
            ENDHLSL
        }
    }

    FallBack "Universal Render Pipeline/Unlit"
}