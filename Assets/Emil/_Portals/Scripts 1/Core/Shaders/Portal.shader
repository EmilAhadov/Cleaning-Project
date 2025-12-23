Shader "Custom/Portal_URP"
{
    Properties
    {
        // Renamed to _BaseMap to match C# script
        [MainTexture] _BaseMap("Portal Texture", 2D) = "white" {}
        _InactiveColour("Inactive Colour", Color) = (1, 1, 1, 1)
        _DisplayMask("Display Mask", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        LOD 100
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 screenPos : TEXCOORD0;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            // SRP Batcher compatibility
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _InactiveColour;
                float _DisplayMask;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                // ComputeScreenPos calculates coordinates relative to the camera view
                OUT.screenPos = ComputeScreenPos(OUT.positionCS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // Perspective divide to get 0-1 UV coordinates
                float2 uv = IN.screenPos.xy / IN.screenPos.w;

                // Sample the texture from the Portal Camera
                half4 portalCol = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv);

                // Switch between the portal view and the inactive color
                return portalCol * _DisplayMask + _InactiveColour * (1.0 - _DisplayMask);
            }
            ENDHLSL
        }
    }
    Fallback "Universal Forward"
}