// The animals in one mesh, and each vehicle that passes in another, so a phone draws each in one go. Every point moves by itself, see
// LivingThings.hlsl. It uses the light of the day and of the lamps, but it gets no shadow and casts none. There are soft dark spots instead.
Shader "Hotel Juragan/Living Things"
{
    SubShader
    {
        // After the ground and everything solid, because of the soft spots, and before the light of the lamps.
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-149" "IgnoreProjector" = "True" "DisableBatching" = "True" }

        Pass
        {
            Name "Living"
            Tags { "LightMode" = "UniversalForward" }

            Blend One OneMinusSrcAlpha, Zero One
            ZWrite On
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "CozyLight.hlsl"
            #include "LivingThings.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION; // An animal is seen from its own middle, a vehicle from the ground under it.
                float3 normalOS : NORMAL;
                half4 colour : COLOR; // a: how much sun it gets, or how strong a soft spot is.
                float4 home : TEXCOORD0; // w: what it is.
                float4 own : TEXCOORD1; // x: a number from 0 to 1 for each, y: which part, z and w: the corner of a soft spot, or a leg.
                float4 more : TEXCOORD2; // See each animal in LivingThings.hlsl.
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 colour : TEXCOORD0;
                half2 fromMiddle : TEXCOORD1; // 0 everywhere, except on a soft spot.
            };

            Varyings Vertex(Attributes input)
            {
                float3 place = input.positionOS.xyz;
                float3 normal = input.normalOS;
                LivingThing(place, normal, input.home, input.own, input.more, GetObjectToWorldMatrix()._m03, _Time.y);

                float3 placeWS = TransformObjectToWorld(place);
                half3 facing = half3(normalize(TransformObjectToWorldDir(normal, false)));
                half3 toSun = half3(_MainLightPosition.xyz);
                // Before the game sets the colours of the day, as in the scene view, everything gets the same light.
                half3 light = _CozySky.a > 0.5 ? CozyShadeLight(facing, toSun) : half3(0.7, 0.7, 0.7);
                light += half3(_MainLightColor.rgb) * (saturate(dot(facing, toSun) * 0.85 + 0.15) * input.colour.a);
                if (_CozyLampsOn > 0.0) light += CozyLamps(placeWS, facing);

                Varyings output;
                output.positionCS = TransformWorldToHClip(placeWS);
                output.colour = LivingLook(half3(SRGBToLinear(input.colour.rgb)), input.colour.a, input.own.y, light);
                bool isSoft = IsPart(input.own.y, PART_SPOT) || IsPart(input.own.y, PART_GLOW);
                output.fromMiddle = isSoft ? half2(input.own.zw) : half2(0.0, 0.0);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half soft = saturate(1.0 - dot(input.fromMiddle, input.fromMiddle));
                return input.colour * (soft * soft);
            }
            ENDHLSL
        }
    }
}
