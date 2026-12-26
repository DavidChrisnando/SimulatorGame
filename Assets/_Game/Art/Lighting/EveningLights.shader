// The evening in one draw: light from windows on the ground, pools of light below the street lamps, and a small halo around every
// lamp. It only makes brighter what is already drawn there. EveningShapes.cs makes the shape.
Shader "Hotel Juragan/Evening Lights"
{
    Properties
    {
        [MainColor] _BaseColor ("Colour", Color) = (1, 0.62, 0.27, 1)
        _Strength ("Strength", Range(0, 2)) = 1
    }

    SubShader
    {
        // Together with the other patches of light, before the signs.
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-100" "IgnoreProjector" = "True" }

        Pass
        {
            Name "Evening"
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
            #include "CozyLight.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Strength;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION; // Of a halo, only its middle.
                float4 corner : TEXCOORD0; // x and y: from -1 to 1, z: strength, w: evenly lit.
                float4 kind : TEXCOORD1; // x: 0 patch, 1 halo, 2 halo of a lamp near the owner. y: how wide, z: 1 if it goes out at bedtime, w: which lamp.
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 shape : TEXCOORD0;
                half3 light : TEXCOORD1;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                float3 place = input.positionOS.xyz;
                float wide = input.kind.y;
                output.light = _BaseColor.rgb * (_Strength * half(input.corner.z) * _CozyEvening.x * lerp(1.0, _CozyEvening.y, half(input.kind.z)));
                if (input.kind.x > 1.5)
                {
                    uint lamp = uint(input.kind.w);
                    place = _CozyHalo[lamp].xyz;
                    wide = _CozyHalo[lamp].w;
                    output.light = _CozyHaloLight[lamp].rgb * _Strength;
                }
                else
                {
                    output.light *= CozyFlicker(place, _Time.y);
                }
                float4 onScreen = mul(UNITY_MATRIX_V, float4(place, 1.0));
                if (input.kind.x > 0.5)
                {
                    // It faces the camera, and stands a little closer than its lamp, so the lamp doesn't cut it in half.
                    onScreen.xyz *= 1.0 - 0.14 / max(1.0, length(onScreen.xyz));
                    onScreen.xy += float2(input.corner.xy) * wide;
                }
                output.positionCS = mul(UNITY_MATRIX_P, onScreen);
                output.shape = half4(input.corner.xy, input.corner.w, input.kind.x);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                return half4(input.light * CozyGlowShape(input.shape.xy, input.shape.z, input.shape.w), 0.0);
            }
            ENDHLSL
        }
    }
}
