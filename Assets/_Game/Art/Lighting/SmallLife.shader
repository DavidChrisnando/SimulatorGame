// Petals, butterflies and sparrows in one mesh, so a phone draws them in one go. Every point moves by itself, see SmallLife.hlsl.
// It uses the colours of the day, but it gets no shadow from others and casts none. The sparrows have a soft dark spot instead.
Shader "Hotel Juragan/Small Life"
{
    SubShader
    {
        // After the ground and everything solid, because of the soft spots, and before the light of the lamps.
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-150" "IgnoreProjector" = "True" }

        Pass
        {
            Name "Life"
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
            #include "SmallLife.hlsl"

            // The same as in CozyLight.hlsl. DayLight.cs sets them.
            half4 _CozySky;
            half4 _CozySide;
            half4 _CozyGround;

            struct Attributes
            {
                float4 positionOS : POSITION; // Seen from the middle of one petal, butterfly or sparrow.
                float3 normalOS : NORMAL;
                half4 colour : COLOR;
                float4 home : TEXCOORD0; // w: what it is.
                float4 own : TEXCOORD1; // x: a number from 0 to 1 for each, y: the side of a wing, z and w: the corner of a soft spot.
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 colour : TEXCOORD0;
                half2 fromMiddle : TEXCOORD1; // 0 everywhere, except on a soft spot.
            };

            Varyings Vertex(Attributes input)
            {
                float3 p = input.positionOS.xyz;
                float3 normal = input.normalOS;
                float own = input.own.x;
                half dark = 0.0;
                if (input.home.w < LIFE_BUTTERFLY - 0.5) Petal(p, normal, input.home.xyz, own, _Time.y);
                else if (input.home.w < LIFE_SPARROW - 0.5) Butterfly(p, normal, input.home.xyz, own, input.own.y, _Time.y);
                else if (input.home.w < LIFE_SHADOW - 0.5) Sparrow(p, normal, input.home.xyz, own, input.own.y, _Time.y);
                else dark = half(SparrowShadow(p, input.home.xyz, own, _Time.y));

                half3 facing = half3(normalize(TransformObjectToWorldDir(normal, false)));
                half3 light = lerp(_CozySide.rgb, _CozySky.rgb, saturate(facing.y));
                light = lerp(light, _CozyGround.rgb, saturate(-facing.y));
                half towards = dot(facing, half3(_MainLightPosition.xyz));
                light = light * (1.0 + _CozySide.a * towards) + half3(_MainLightColor.rgb) * saturate(towards);

                Varyings output;
                output.positionCS = TransformObjectToHClip(p);
                bool isSpot = input.home.w > LIFE_SHADOW - 0.5;
                output.colour = isSpot ? half4(0.0, 0.0, 0.0, dark * input.colour.a) : half4(half3(SRGBToLinear(input.colour.rgb)) * light, 1.0);
                output.fromMiddle = half2(input.own.zw);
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
