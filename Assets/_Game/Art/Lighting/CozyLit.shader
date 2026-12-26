// How almost everything in Hotel Juragan is drawn. It replaces Unity's Simple Lit and keeps its colours and pictures.
// Added to the sun and its shadow: light from the sky, the sides and the ground, the nearest lamps, darker feet of walls and
// furniture, soft marks on the surface, a bright edge around people, and richer colours. The sums are in CozyLight.hlsl.
// People walk and breathe: the phone moves their points, with the sums in CozyWalk.hlsl.
// Leaves, flags and cloth of our own models move in the wind, with the sums in CozyWind.hlsl.
// In the rain, ground, roofs and wood in the open air get dark and shiny. Those sums are in CozyRain.hlsl.
// One light, one pass and no full-screen effect, so it stays cheap on a phone. With COZY_SIMPLE it leaves out the lamps,
// the marks, the wet ground and the bright edge, for very slow phones.
Shader "Hotel Juragan/Cozy Lit"
{
    Properties
    {
        [MainTexture] _BaseMap ("Picture with the colours", 2D) = "white" {}
        [MainColor] _BaseColor ("Colour", Color) = (1, 1, 1, 1)
        [NoScaleOffset] _SurfaceMap ("Soft marks", 2D) = "linearGrey" {}
        _SurfaceAmount ("Marks: patches, grass, plaster, soil", Vector) = (0, 0, 0, 0)
        _SurfaceWaves ("Slow waves of light and dark", Range(0, 0.4)) = 0
        _Rim ("Bright edge, for people", Range(0, 1)) = 0
        _Sway ("Wind for models that don't keep it: metres at a height of 1", Range(0, 0.2)) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Hidden side", Float) = 2
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" "IgnoreProjector" = "True" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);
        TEXTURE2D(_SurfaceMap);
        SAMPLER(sampler_SurfaceMap);

        // Every property is in here and the same for every pass, which the SRP Batcher needs.
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half4 _SurfaceAmount;
            half _SurfaceWaves;
            half _Rim;
            half _Cull;
            half _Sway;
        CBUFFER_END

        #include "CozyWalk.hlsl"
        #include "CozyMoves.hlsl"
        #include "CozyWind.hlsl"

        /// Moves a point of a person. WalkMotion.cs packs all it needs into the one number that Unity keeps for every renderer, so
        /// people share their materials and are still drawn together. Everything else has 0 there and stays exactly as it is.
        void CozyPerson(inout float3 positionOS, inout float3 normalOS)
        {
            uint number = unity_RendererUserValue;
            UNITY_BRANCH
            if (number != 0)
            {
                float swing = ((number >> 7) & 63) * (0.8 / 63.0);
                float4 walk = float4((number & 127) / 128.0, swing, ((number >> 28) & 1) + ((number >> 31) & 1) * 2, ((number >> 25) & 7) / 7.0);
                // Everyone breathes at their own moment, because everyone stands somewhere else. It fades while they walk.
                float4x4 toWorld = GetObjectToWorldMatrix();
                float own = toWorld._m03 * 2.1 + toWorld._m23 * 1.3;
                float2 idle = sin(float2(_Time.y * 1.9 + own, _Time.y * 0.6 + own * 1.7)) * saturate(1.0 - swing * 6.0);
                float4 body = float4((int((number >> 13) & 63) - 32) * (0.2 / 31.0), (int((number >> 19) & 63) - 32) * (0.2 / 31.0), idle);
                // Someone who does not walk needs no step, so its place holds what they do instead. The lean holds how much and since when.
                uint move = ((number >> 7) & 63) == 0 ? (number & 127) : 0;
                float broad = 0.0;
                if (move != 0)
                {
                    body.xy = float2(0.0, 0.0);
                    walk.xyw = float3(0.0, 0.0, 0.0); // Nobody carries anything in a move, so that place holds the build of the body.
                    broad = (number >> 25) & 7;
                }
                float3 rest = positionOS;
                CozyWalk(positionOS, normalOS, walk, body);
                UNITY_BRANCH
                if (move != 0)
                {
                    uint last = (number >> 18) & 127;
                    float much = ((number >> 13) & 31) / 31.0;
                    // Sleepers don't need the start, so it holds the height of their eyes.
                    float4 now = move == 4 ? float4(4.0, much, _Time.y + own, last == 0 ? 0.0 : 1.2 + last * 0.0015) : float4(move, much, _Time.y - last * 0.1, 0.0);
                    now.z = frac(now.z / MOVE_SECONDS) * MOVE_SECONDS;
                    CozyMove(rest, positionOS, normalOS, float4(walk.xyz, broad), now);
                }
            }
        }

        /// Moves a point in the wind. Models without the mark, and points that are fixed, stay exactly where they are.
        void CozyLeaf(inout float3 positionOS, float2 sway)
        {
            UNITY_BRANCH
            if (sway.y > 1.5 || _Sway > 0.0)
            {
                float3 place = TransformObjectToWorld(positionOS);
                float reach = CozySway(sway, _Sway, place.y - GetObjectToWorldMatrix()._m13);
                positionOS += TransformWorldToObjectDir(CozyWind(place, _Time.y) * reach, false);
            }
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            ZWrite On
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex Vertex
            #pragma fragment Fragment

            // The kinds of shadow that Unity can choose for the phone and the computer, and contact shading for the computer.
            #pragma multi_compile_fragment _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ COZY_SIMPLE

            // Mobile_RPAsset asks for the simplest soft shadows. Otherwise the phone also gets the two better kinds, chosen for each
            // pixel, and those are longer than all the rest of this shader together.
            #if defined(SHADER_API_MOBILE) && defined(_SHADOWS_SOFT)
                #undef _SHADOWS_SOFT
                #define _SHADOWS_SOFT_LOW 1
            #endif

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "CozyLight.hlsl"
            #include "CozyRain.hlsl"

            TEXTURE2D(_CozyCover); // How high the roofs are. Only looked at while something is wet.

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                float2 sway : TEXCOORD3;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                half3 normalWS : TEXCOORD2;
                half3 shadeLight : TEXCOORD3;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                CozyPerson(input.positionOS.xyz, input.normalOS);
                CozyLeaf(input.positionOS.xyz, input.sway);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = half3(TransformObjectToWorldNormal(input.normalOS));
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                // While the game isn't running, nothing sets our own values. The colour of the scene's settings is used then.
                output.shadeLight = _CozySky.a > 0.5 ? CozyShadeLight(output.normalWS, half3(_MainLightPosition.xyz)) : half3(SampleSH(output.normalWS));
                UNITY_BRANCH
                if (input.sway.y > 1.5) output.shadeLight = CozyLeafLight(output.shadeLight, input.sway, output.positionWS, output.normalWS, half3(_MainLightPosition.xyz), half3(_MainLightColor.rgb));
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half3 normal = half3(normalize(input.normalWS));
                half3 colour = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb * _BaseColor.rgb;
            #if !defined(COZY_SIMPLE)
                half3 wet = half3(0.0, 0.0, 0.0);
                half openSky = 1.0; // Less in the shadow of a cloud.
                // People, furniture and everything else that is smooth leave this out.
                UNITY_BRANCH
                if (_SurfaceWaves + dot(abs(_SurfaceAmount), half4(1.0, 1.0, 1.0, 1.0)) > 0.0)
                {
                    half4 marks = SAMPLE_TEXTURE2D(_SurfaceMap, sampler_SurfaceMap, CozySurfacePlace(input.positionWS, normal));
                    colour = CozySurface(colour, marks, _SurfaceAmount, _SurfaceWaves, input.positionWS);
                    UNITY_BRANCH
                    if (_CozyAir.w > 0.0) openSky = CozyCloudShadow(input.positionWS);

                    UNITY_BRANCH
                    if (_CozyWet > 0.0)
                    {
                        half cover = SAMPLE_TEXTURE2D_LOD(_CozyCover, sampler_LinearClamp, CozyCoverSpot(input.positionWS), 0).r;
                        wet = CozyWetness(marks, _SurfaceAmount, normal.y, CozyOpenAir(cover, input.positionWS.y), input.positionWS);
                        colour = CozyWetColour(colour, wet);
                    }
                }
            #endif

                Light sun = GetMainLight(TransformWorldToShadowCoord(input.positionWS), input.positionWS, half4(1.0, 1.0, 1.0, 1.0));
                // Around people the sun reaches a little further, so faces and arms stay soft.
                half around = _Rim * 0.4;
                half facing = saturate((dot(normal, sun.direction) + around) / (1.0 + around));
                // Without sun.distanceAttenuation: on a computer Unity doesn't fill it in for this shader, and the one sun lights everything.
                half3 sunLight = sun.color * (facing * sun.shadowAttenuation);
            #if !defined(COZY_SIMPLE)
                sunLight *= openSky;
            #endif
                half3 shadeLight = input.shadeLight;
            #if defined(_SCREEN_SPACE_OCCLUSION)
                AmbientOcclusionFactor contact = GetScreenSpaceAmbientOcclusion(GetNormalizedScreenSpaceUV(input.positionCS));
                sunLight *= contact.directAmbientOcclusion;
                shadeLight *= contact.indirectAmbientOcclusion;
            #endif
                half3 light = (shadeLight + sunLight) * CozyFoot(input.positionWS, normal.y);

            #if !defined(COZY_SIMPLE)
                UNITY_BRANCH
                if (_CozyLampsOn > 0.0) light += CozyLamps(input.positionWS, normal);

                UNITY_BRANCH
                if (_Rim > 0.0)
                {
                    half edge = 1.0 - saturate(dot(normal, half3(normalize(_WorldSpaceCameraPos - input.positionWS))));
                    light += (input.shadeLight + sun.color * 0.35) * (_Rim * 2.5 * edge * edge * edge);
                }

                half3 seen = colour * light;
                UNITY_BRANCH
                if (wet.x > 0.0) seen += CozyWetShine(wet, input.positionWS, normal, half3(normalize(_WorldSpaceCameraPos - input.positionWS)));
                return half4(CozyFar(CozyGrade(seen), input.positionWS), 1.0);
            #else
                return half4(CozyFar(CozyGrade(colour * light), input.positionWS), 1.0);
            #endif
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection; // Set by Unity while it draws the shadows.

            float4 Vertex(float4 positionOS : POSITION, float3 normalOS : NORMAL, float2 sway : TEXCOORD3) : SV_POSITION
            {
                CozyPerson(positionOS.xyz, normalOS);
                CozyLeaf(positionOS.xyz, sway);
                float3 place = TransformObjectToWorld(positionOS.xyz);
                float3 moved = ApplyShadowBias(place, TransformObjectToWorldNormal(normalOS), _LightDirection);
                // Unity moves the shadow away from walls and feet by about 15 cm, which leaves a bright line there. This is enough.
                return ApplyShadowClamping(TransformWorldToHClip(lerp(place, moved, 0.64)));
            }

            half4 Fragment() : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }

            ZWrite On
            ColorMask R
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex Vertex
            #pragma fragment Fragment

            float4 Vertex(float4 positionOS : POSITION, float2 sway : TEXCOORD3) : SV_POSITION
            {
                float3 unused = float3(0.0, 1.0, 0.0);
                CozyPerson(positionOS.xyz, unused);
                CozyLeaf(positionOS.xyz, sway);
                return TransformObjectToHClip(positionOS.xyz);
            }

            half Fragment(float4 positionCS : SV_POSITION) : SV_Target
            {
                return positionCS.z;
            }
            ENDHLSL
        }

        // Only for the contact shading on a computer.
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            ZWrite On
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex Vertex
            #pragma fragment Fragment

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half3 normalWS : TEXCOORD0;
            };

            Varyings Vertex(float4 positionOS : POSITION, float3 normalOS : NORMAL, float2 sway : TEXCOORD3)
            {
                Varyings output;
                CozyPerson(positionOS.xyz, normalOS);
                CozyLeaf(positionOS.xyz, sway);
                output.positionCS = TransformObjectToHClip(positionOS.xyz);
                output.normalWS = half3(TransformObjectToWorldNormal(normalOS));
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                return half4(normalize(input.normalWS), 0.0);
            }
            ENDHLSL
        }
    }

    Fallback "Hidden/Universal Render Pipeline/FallbackError"
}
