// The sky behind everything, in the place of Unity's own sky, so it costs no extra draw. The sums are in CozySky.hlsl, and
// SkyLook.cs sets the colours of the hour.
Shader "Hotel Juragan/Sky"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Background" "Queue" = "Background" "PreviewType" = "Skybox" }

        Pass
        {
            Name "Sky"

            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "CozySky.hlsl"

            half4 _CozyHaze; // The same as in CozyLight.hlsl.

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 way : TEXCOORD0;
            };

            Varyings Vertex(float4 positionOS : POSITION)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(positionOS.xyz);
                output.way = positionOS.xyz;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                return half4(CozySkyColour(normalize(input.way), _CozyHaze.rgb), 1.0);
            }
            ENDHLSL
        }
    }
}
