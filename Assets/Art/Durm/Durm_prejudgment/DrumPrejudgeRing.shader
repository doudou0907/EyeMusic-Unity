Shader "Custom/DrumPrejudgeRing"
{
    Properties
    {
        _RingColor ("Ring Color", Color) = (0.2, 0.95, 1.0, 1.0)
        _HitColor ("Hit Color", Color) = (0.45, 1.0, 0.5, 1.0)
        _MissColor ("Miss Color", Color) = (1.0, 0.35, 0.35, 1.0)
        _RingProgress ("Ring Progress", Range(0, 1)) = 0
        _RingWidth ("Ring Width", Range(0.001, 0.2)) = 0.03
        _StartRadius ("Start Radius", Range(0, 0.7)) = 0.48
        _EndRadius ("End Radius", Range(0, 0.3)) = 0.015
        _Flash ("Flash", Range(0, 1)) = 0
        _FlashSize ("Flash Size", Range(0.01, 0.5)) = 0.12
        _FlashMode ("Flash Mode", Float) = 0
        _GlobalAlpha ("Global Alpha", Range(0, 1)) = 1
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
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _RingColor;
                half4 _HitColor;
                half4 _MissColor;
                half _RingProgress;
                half _RingWidth;
                half _StartRadius;
                half _EndRadius;
                half _Flash;
                half _FlashSize;
                half _FlashMode;
                half _GlobalAlpha;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 centeredUv = input.uv - 0.5;
                float dist = length(centeredUv);

                half radius = lerp(_StartRadius, _EndRadius, saturate(_RingProgress));
                half ringMask = 1.0 - smoothstep(_RingWidth * 0.5, _RingWidth * 0.5 + 0.01, abs(dist - radius));

                half3 color = _RingColor.rgb;
                half alpha = ringMask * _RingColor.a;

                if (_Flash > 0.001)
                {
                    half flashMask = 1.0 - smoothstep(_FlashSize, _FlashSize + 0.02, dist);
                    half3 flashColor = lerp(_HitColor.rgb, _MissColor.rgb, step(0.5, _FlashMode));
                    color = lerp(color, flashColor, _Flash * flashMask);
                    alpha = max(alpha, flashMask * _Flash);
                }

                alpha *= _GlobalAlpha;
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}
