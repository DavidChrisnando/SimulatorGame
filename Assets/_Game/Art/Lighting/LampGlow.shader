// A soft patch of lamp light on a wall or the ground. It only makes brighter what is already drawn there, and it isn't a
// real light, so it stays cheap on a phone. Use it on Unity's Quad: the light fades to nothing before the edge.
// With "Evenly lit" at 0 it is round, for a lamp. With more it is a square with soft edges, for a window lit from inside.
Shader "Hotel Juragan/Lamp Glow"
{
    Properties
    {
        [MainColor] _BaseColor ("Colour", Color) = (1, 0.62, 0.25, 1)
        _Strength ("Strength", Range(0, 1)) = 0.3
        _Even ("Evenly lit", Range(0, 0.9)) = 0
    }

    SubShader
    {
        // Before the other see-through things, so the light never shines on a sign that hangs in front of it.
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-100" "IgnoreProjector" = "True" }

        Pass
        {
            Name "Glow"
            Tags { "LightMode" = "UniversalForward" }

            Blend One One, Zero One
            ZWrite Off
            ZTest LEqual
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            // Every property is in here, which the SRP Batcher needs.
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Strength;
                half _Even;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half2 fromMiddle : TEXCOORD0; // 1 at the middle of each side.
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.fromMiddle = half2(input.uv * 2.0 - 1.0);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                // 0 inside the evenly lit part, and 1 at the edge.
                half2 fade = max(abs(input.fromMiddle) - _Even, 0.0h) / (1.0h - _Even);
                half light = saturate(1.0h - dot(fade, fade));
                return half4(_BaseColor.rgb * (_Strength * light * light), 0.0h);
            }
            ENDHLSL
        }
    }
}
