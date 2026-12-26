// The rain around the camera: thin drops and small rings where they land. Everything moves here, so the game never touches the
// shapes and it is one draw. The file Rain.asset only says which triangle is which drop. RainLook.cs switches it on. Below a
// roof there is no rain. It is drawn before signs and markers, so it never lies on top of words and prices.
Shader "Hotel Juragan/Rain"
{
    Properties
    {
        _Strength ("How visible drops are", Range(0, 1)) = 0.36
        _Splash ("How visible splashes are", Range(0, 1)) = 0.4
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-90" "IgnoreProjector" = "True" "DisableBatching" = "True" }

        Pass
        {
            Name "Rain"
            Tags { "LightMode" = "UniversalForward" }

            Blend One OneMinusSrcAlpha, Zero One
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "CozyLight.hlsl"
            #include "CozyRain.hlsl"

            TEXTURE2D(_CozyCover);

            // Every property is in here, which the SRP Batcher needs.
            CBUFFER_START(UnityPerMaterial)
                half _Strength;
                half _Splash;
            CBUFFER_END

            struct Attributes
            {
                float3 seed : POSITION;
                float4 corner : TEXCOORD0; // The corner, the kind and a number by chance.
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 fromMiddle : TEXCOORD0; // z: the kind, w: the age.
                half4 colour : TEXCOORD1;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                float3 middle;
                half shown;
                half age;
                float3 place = CozyDrop(input.seed, input.corner.xy, input.corner.z, input.corner.w, _WorldSpaceCameraPos, UNITY_MATRIX_V[1].xyz, middle, shown, age);
                half cover = SAMPLE_TEXTURE2D_LOD(_CozyCover, sampler_LinearClamp, CozyCoverSpot(middle), 0).r;
                shown *= CozyOpenAir(cover, middle.y);

                output.positionCS = TransformWorldToHClip(place);
                shown *= CozyAroundRoom(output.positionCS.xy / max(output.positionCS.w, 0.01));
                output.fromMiddle = half4(half2(input.corner.xy), half(input.corner.z), age);
                output.colour = half4(0.0, 0.0, 0.0, 0.0);
                if (shown > 0.01) output.colour = half4(CozyDropColour(middle), shown * (input.corner.z > 0.5 ? _Splash : _Strength));
                else output.positionCS = float4(2.0, 2.0, 2.0, 1.0); // Out of the picture, so it costs no pixels.
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half visible = input.colour.a * CozyDropShape(input.fromMiddle.xy, input.fromMiddle.z, input.fromMiddle.w);
                return half4(input.colour.rgb * visible, visible);
            }
            ENDHLSL
        }
    }
}
