// Cheese: a matte rind, yellow flesh, amber glossy eyes. Everything is computed from the point inside the cheese,
// so the pattern does not move when the cheese is cut, and the rind is a thin band on every cut.
// The strength of the light is its own, the same in every scene and at any time of day: docs/art/palette.md.
Shader "Sir Slice-a-lot/Cheese"
{
    Properties
    {
        [Toggle(_CUT)] _Cut ("This is a cut", Float) = 0

        [Header(Flesh)]
        _Flesh ("Flesh", Color) = (1.00, 0.88, 0.43, 1)
        _FleshNearRind ("Flesh next to the rind", Color) = (0.98, 0.77, 0.25, 1)
        _Amber ("Depth of an eye", Color) = (0.80, 0.49, 0.15, 1)
        _FleshGloss ("Flesh gloss", Range(0, 1)) = 0.28
        _EyeGloss ("Eye gloss", Range(0, 1)) = 0.7

        [Header(Rind)]
        _Rind ("Rind", Color) = (0.97, 0.72, 0.16, 1)
        _RindDark ("Rind, dark patches", Color) = (0.88, 0.56, 0.10, 1)
        _RindThickness ("Rind thickness", Range(0, 0.1)) = 0.035
        _RindBump ("Rind roughness", Range(0, 2)) = 0.35

        [Header(Light)]
        _Light ("Light", Color) = (1, 0.965, 0.9, 1)
        _LightStrength ("Light strength", Range(0, 3)) = 1.05
        _Sky ("Light from above", Color) = (0.80, 0.78, 0.74, 1)
        _Ground ("Bounce from below", Color) = (0.66, 0.52, 0.36, 1)
        _Scatter ("How far light goes into the flesh", Range(0, 1)) = 0.5
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _Flesh, _FleshNearRind, _Amber, _Rind, _RindDark, _Light, _Sky, _Ground;
            float _Cut, _FleshGloss, _EyeGloss, _RindThickness, _RindBump, _LightStrength, _Scatter;
        CBUFFER_END

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float4 inside : TEXCOORD0; // xyz: the point in the whole cheese, w: depth under the rind
            float2 open : TEXCOORD1;   // x: how open the point is to light
        };
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local_fragment _CUT
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Assets/_Project/Cheese/Noise.hlsl"

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float4 inside : TEXCOORD2;
                float open : TEXCOORD3;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.inside = v.inside;
                o.open = v.open.x;
                return o;
            }

            // Pores, scuffs and the print of the cloth the wheel was pressed in.
            float3 RindSlope(float3 p, out float grain)
            {
                float4 warp = NoiseSlope(p * 3.0), weft = NoiseSlope(p * 3.0 + 5.0), pores = NoiseSlope(p * 37.0);
                float2 across, along;
                sincos(p.x * 95.0 + 3.0 * warp.w, across.x, across.y);
                sincos(p.z * 95.0 + 3.0 * weft.w, along.x, along.y);
                float3 cloth = across.y * along.x * (float3(95, 0, 0) + 9.0 * warp.xyz) + across.x * along.y * (float3(0, 0, 95) + 9.0 * weft.xyz);
                grain = pores.w;
                return 0.0040 * 14.0 * NoiseSlope(p * 14.0).xyz + 0.0030 * 37.0 * pores.xyz + 0.0005 * cloth;
            }

            // Much fainter than the rind: the player must not take it for dents.
            float3 FleshSlope(float3 p) { return 0.0012 * 9.0 * NoiseSlope(p * 9.0).xyz + 0.0005 * 40.0 * NoiseSlope(p * 40.0).xyz; }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 p = i.inside.xyz, n = normalize(i.normalWS), v = GetWorldSpaceNormalizeViewDir(i.positionWS);
                float depth = i.inside.w;

                // The border of the rind is sharp at any distance; the rind is a little thicker in some places.
                float border = depth - _RindThickness * (0.7 + 0.6 * Noise(p * 4.0));
                float flesh = smoothstep(-0.5, 0.5, border / max(fwidth(border), 1e-4));

                // Only the side of the border that is seen.
                float grain = 0.5;
                float3 rindSlope = 0.0, fleshSlope = 0.0;
                if (flesh < 1.0) rindSlope = RindSlope(p, grain) * _RindBump;
                if (flesh > 0.0) fleshSlope = FleshSlope(p);
                float3 slope = TransformObjectToWorldDir(lerp(rindSlope, fleshSlope, flesh), false);
                n = normalize(n - (slope - dot(slope, n) * n));

                float patches = smoothstep(0.3, 0.75, 0.6 * Noise(p * 2.2) + 0.4 * Noise(p * 7.0));
                float3 rindColour = lerp(_Rind.rgb, _RindDark.rgb, patches * 0.6) * (0.94 + 0.12 * grain);

                float3 fleshColour = lerp(_FleshNearRind.rgb, _Flesh.rgb, smoothstep(0.0, 0.22, depth)) * (0.97 + 0.06 * Noise(p * 3.0));
                float gloss = _FleshGloss;
                #if !_CUT
                // Light that gets into an eye wanders in the flesh and comes out amber.
                float closed = 1.0 - i.open;
                fleshColour = lerp(fleshColour, _Amber.rgb, smoothstep(0.12, 0.6, closed) * 0.9);
                gloss = lerp(_FleshGloss, _EyeGloss, smoothstep(0.02, 0.2, closed));
                #endif

                float3 albedo = lerp(rindColour, fleshColour, flesh);
                gloss = lerp(0.3, gloss, flesh);

                Light key = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                float facing = dot(n, key.direction), shadow = key.shadowAttenuation;
                // Red light travels further in the flesh than blue: the edge of the shadow is soft and warm.
                float3 wrap = float3(0.55, 0.32, 0.14) * _Scatter * lerp(0.4, 1.0, flesh);
                float3 diffuse = saturate((facing + wrap) / (1.0 + wrap));
                diffuse *= lerp(shadow.xxx, pow(max(shadow, 0.02), float3(0.6, 0.85, 1.0)), _Scatter * flesh);
                float3 ambient = lerp(_Ground.rgb, _Sky.rgb, 0.5 + 0.5 * n.y) * lerp(0.3, 1.0, i.open);

                float power = exp2(2.0 + 7.0 * gloss);
                float spark = pow(saturate(dot(n, normalize(key.direction + v))), power) * (power + 8.0) / 25.0 * 0.04 * shadow * step(0.0, facing);
                float rim = pow(1.0 - saturate(dot(n, v)), 4.0) * 0.12 * gloss * i.open;

                float3 light = _Light.rgb * _LightStrength;
                float3 c = albedo * (light * diffuse + ambient * 0.72) + light * spark + _Sky.rgb * rim;
                return half4(c, 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;

            float4 Vert(Attributes v) : SV_POSITION
            {
                float3 p = TransformObjectToWorld(v.positionOS.xyz), n = TransformObjectToWorldNormal(v.normalOS);
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, n, _LightDirection)));
            }

            half4 Frag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            float4 Vert(Attributes v) : SV_POSITION { return TransformObjectToHClip(v.positionOS.xyz); }
            half4 Frag(float4 p : SV_POSITION) : SV_Target { return p.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            struct Varyings { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; };
            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target { return half4(normalize(i.normalWS), 0.0); }
            ENDHLSL
        }
    }
}
