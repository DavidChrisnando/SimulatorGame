// Fireflies: small warm dots that drift, swell and fade. They only make brighter what is behind them and light nothing else.
// All of them are one mesh of small squares that always face the camera, so a phone draws them in one go.
Shader "Hotel Juragan/Fireflies"
{
    Properties
    {
        [MainColor] _BaseColor ("Colour", Color) = (1, 0.82, 0.32, 1)
        _Radius ("Size in metres", Range(0.02, 0.3)) = 0.13
    }

    SubShader
    {
        // Before the signs and the words, so no light lies over them.
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-90" "IgnoreProjector" = "True" }

        Pass
        {
            Name "Fireflies"
            Tags { "LightMode" = "UniversalForward" }

            Blend One One, Zero One
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "SmallLife.hlsl"

            // Every property is in here, which the SRP Batcher needs.
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _Radius;
            CBUFFER_END

            struct Attributes
            {
                float4 home : POSITION;
                float2 corner : TEXCOORD0;
                float4 own : TEXCOORD1; // See FireflyPlace.
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half3 fromMiddle : TEXCOORD0; // z: how bright it is now.
            };

            Varyings Vertex(Attributes input)
            {
                float shown = LifeSize(_LifeShown.y, input.own.x);
                float3 place = TransformWorldToView(TransformObjectToWorld(FireflyPlace(input.home.xyz, input.own, _Time.y)));
                place.xy += input.corner * (_Radius * shown);

                Varyings output;
                output.positionCS = TransformWViewToHClip(place);
                output.fromMiddle = half3(input.corner, FireflyLight(input.own, _Time.y) * shown);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                // A wide soft glow with a small bright middle.
                half glow = saturate(1.0 - dot(input.fromMiddle.xy, input.fromMiddle.xy));
                half middle = glow * glow * glow * glow;
                middle *= middle;
                return half4(_BaseColor.rgb * (input.fromMiddle.z * (glow * glow * 0.28 + middle * middle * 1.3)), 0.0);
            }
            ENDHLSL
        }
    }
}
