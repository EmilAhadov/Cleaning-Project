Shader "Custom/Slice_URP"
{
    Properties
    {
        _BaseMap("Albedo", 2D) = "white" {}
        _BaseColor("Color", Color) = (1,1,1,1)
        
        [Header(Slicing)]
        _SliceNormal("Slice Normal", Vector) = (0,0,0,0)
        _SliceCentre("Slice Centre", Vector) = (0,0,0,0)
        _SliceOffsetDst("Slice Offset", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        LOD 200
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
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 worldPos : TEXCOORD0;
                float2 uv : TEXCOORD1;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);


                float4 _BaseMap_ST;
                half4 _BaseColor;
                float3 _SliceNormal;
                float3 _SliceCentre;
                float _SliceOffsetDst;

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.worldPos = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 adjustedCentre = _SliceCentre + _SliceNormal * _SliceOffsetDst;
                float3 offsetToPos = IN.worldPos - adjustedCentre;
                
                // Discard pixels on the wrong side of the plane
                float3 n = normalize(_SliceNormal);
                clip(dot(offsetToPos, n) - 0.0001);



                half4 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;
                return albedo;
            }
            ENDHLSL
        }
    }
}