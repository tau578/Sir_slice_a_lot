// Casts a shadow only where it lands on the counter. The light behind the counter stays as if the object were not there,
// so the cheese never darkens the customers: docs/art/animation.md. Give it to a renderer that casts shadows only.
Shader "Sir Slice-a-lot/Counter Shadow"
{
    Properties
    {
        _Height ("Height of the counter", Float) = 0.26
        _FarEdge ("Far edge of the counter, z", Float) = 0.77
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Height, _FarEdge;
            CBUFFER_END
            float3 _LightDirection;

            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; };

            Varyings Vert(float4 positionOS : POSITION, float3 normalOS : NORMAL)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(positionOS.xyz);
                o.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(o.positionWS, TransformObjectToWorldNormal(normalOS), _LightDirection)));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 lands = i.positionWS - _LightDirection * ((i.positionWS.y - _Height) / _LightDirection.y);
                clip(_FarEdge - lands.z);
                return 0;
            }
            ENDHLSL
        }
    }
}
