// Steam over a pot: a few soft puffs that rise, grow and disappear. They take the colours of the time of day.
// The object stands on the pot. Its size is also the size of the steam, and 0 is none.
Shader "Hotel Juragan/Steam"
{
    Properties
    {
        [MainColor] _BaseColor ("Colour", Color) = (1, 0.98, 0.95, 1)
        _Strength ("Strength", Range(0, 1)) = 0.45
    }

    SubShader
    {
        // Before the signs and the words, so they stay easy to read.
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-80" "IgnoreProjector" = "True" }

        Pass
        {
            Name "Steam"
            Tags { "LightMode" = "UniversalForward" }

            Blend One OneMinusSrcAlpha, Zero One
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "SmallLife.hlsl"

            half4 _CozySky; // The same as in CozyLight.hlsl. DayLight.cs sets it.

            // Every property is in here, which the SRP Batcher needs.
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Strength;
            CBUFFER_END

            struct Attributes
            {
                float4 foot : POSITION;
                float2 corner : TEXCOORD0;
                float4 own : TEXCOORD1; // x: when this puff starts.
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half2 fromMiddle : TEXCOORD0;
                half4 colour : TEXCOORD1;
            };

            Varyings Vertex(Attributes input)
            {
                float age = SteamAge(input.own.x, _Time.y);
                float size = length(TransformObjectToWorldDir(float3(0.0, 1.0, 0.0), false));
                float3 place = TransformWorldToView(TransformObjectToWorld(input.foot.xyz + SteamPlace(age, input.own.x)));
                place.xy += input.corner * (SteamRadius(age) * size);

                Varyings output;
                output.positionCS = TransformWViewToHClip(place);
                output.fromMiddle = half2(input.corner);
                // A little brighter than things in the shade. White while the game isn't running.
                half3 light = _CozySky.a > 0.5 ? _CozySky.rgb * 1.5 + 0.12 : half3(0.8, 0.8, 0.8);
                output.colour = half4(_BaseColor.rgb * min(light, 0.9), _Strength * half(SteamStrength(age)) * min(half(size), 1.0));
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half soft = saturate(1.0 - dot(input.fromMiddle, input.fromMiddle));
                half cover = input.colour.a * soft * soft;
                return half4(input.colour.rgb * cover, cover);
            }
            ENDHLSL
        }
    }
}
