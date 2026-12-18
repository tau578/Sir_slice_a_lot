// Clay for rigid parts. The same look as ClayTransition/Clay.shader (gloss variant B), but the bumps are tied to the part itself,
// so a part can move and turn without its bumps sliding. Draft: for a browser the bumps must be baked into a texture.
Shader "Sir Slice-a-lot/Clay Part"
{
    Properties
    {
        [Toggle(_TINT)] _UseTint ("One colour instead of vertex colours", Float) = 0
        _Tint ("Colour", Color) = (1, 1, 1, 1)
        _Glow ("Own glow", Color) = (0, 0, 0, 1)
        _ClayScale ("Bump scale", Float) = 0.5
        _Seed ("Bump offset", Vector) = (0, 0, 0, 0)

        _SpecStrength ("Highlight strength", Range(0, 0.5)) = 0.045
        _SpecWidth ("Highlight width", Range(0, 1)) = 0.7
        _SpecDetail ("Highlight break-up by bumps", Range(0, 1)) = 0.4
        _EyeSpecStrength ("Eyes: highlight strength", Range(0, 2)) = 0.9
        _EyeSpecWidth ("Eyes: highlight width", Range(0, 1)) = 0.21545

        _BumpStrength ("Bump strength", Range(0, 2)) = 1
        _Wrap ("Shadow softness", Range(0, 1)) = 0.12

        _RimStrength ("Rim light strength", Range(0, 2)) = 0.35
        _Exposure ("Exposure", Range(0, 1)) = 0.43
        _Metal ("Metal: 0 is clay, 1 is gold", Range(0, 1)) = 0
        _Sky ("Light from above", Color) = (0.765, 0.807, 0.877, 1)
        _Ground ("Bounce from below", Color) = (0.62, 0.485, 0.45, 1)
        _Fill ("Fill light from the right", Color) = (0.62, 0.557, 0.537, 1)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float _UseTint, _ClayScale, _BumpStrength, _Exposure, _Metal;
            float _SpecStrength, _SpecWidth, _SpecDetail, _EyeSpecStrength, _EyeSpecWidth, _Wrap, _RimStrength;
            float4 _Tint, _Glow, _Seed, _Sky, _Ground, _Fill;
        CBUFFER_END

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            half4 color : COLOR;
            float2 light : TEXCOORD0; // x: how open the point is to light
        };
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local _TINT
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float4 clay : TEXCOORD2;
                half4 color : COLOR;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                #if _TINT
                // Plain meshes such as a stretched cube: undo the stretching, or the bumps stretch with it.
                float3 size = float3(length(UNITY_MATRIX_M._m00_m10_m20), length(UNITY_MATRIX_M._m01_m11_m21), length(UNITY_MATRIX_M._m02_m12_m22));
                o.clay = float4(v.positionOS.xyz * size * _ClayScale + _Seed.xyz, 1.0);
                o.color = half4(_Tint.rgb, 0.0);
                #else
                o.clay = float4(v.positionOS.xyz * _ClayScale + _Seed.xyz, v.light.x);
                o.color = v.color;
                #endif
                return o;
            }

            float Hash(float3 p)
            {
                p = frac(p * 0.3183099 + 0.1) * 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            float Noise(float3 x)
            {
                float3 i = floor(x), f = frac(x);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(lerp(Hash(i), Hash(i + float3(1, 0, 0)), f.x), lerp(Hash(i + float3(0, 1, 0)), Hash(i + float3(1, 1, 0)), f.x), f.y),
                    lerp(lerp(Hash(i + float3(0, 0, 1)), Hash(i + float3(1, 0, 1)), f.x), lerp(Hash(i + float3(0, 1, 1)), Hash(i + float3(1, 1, 1)), f.x), f.y), f.z);
            }

            // Height of the surface. The alpha of the colour is the kind: 0 clay, 1 eye.
            float Height(float3 p, float kind)
            {
                if (kind > 0.5) return 0.0;
                return 0.030 * Noise(p * 3.1) + 0.016 * abs(Noise(p * 6.3 + 9.0) - 0.5) + 0.0045 * Noise(p * 19.0);
            }

            // Width 0 is a pinpoint, 1 is a soft patch across half a figure.
            float Gloss(float width) { return exp2(8.0 - 7.0 * width); }

            float3 Tonemap(float3 c) { return saturate((c * (2.51 * c + 0.03)) / (c * (2.43 * c + 0.59) + 0.14)); }

            half4 Frag(Varyings i) : SV_Target
            {
                float kind = i.color.a;
                float3 p = i.clay.xyz, n = normalize(i.normalWS), v = GetWorldSpaceNormalizeViewDir(i.positionWS);
                const float e = 0.004;
                float h = Height(p, kind);
                float3 slope = float3(Height(p + float3(e, 0, 0), kind), Height(p + float3(0, e, 0), kind), Height(p + float3(0, 0, e), kind)) - h;
                slope = TransformObjectToWorldDir(slope / e, false) * 1.25 * _BumpStrength;
                float3 smoothNormal = n;
                n = normalize(n - (slope - dot(slope, n) * n));
                float3 sparkNormal = normalize(lerp(smoothNormal, n, _SpecDetail));

                float3 albedo;
                float wrap = _Wrap, shine = _SpecStrength, gloss = Gloss(_SpecWidth);
                #if _TINT
                albedo = _Tint.rgb;
                #else
                albedo = pow(abs(i.color.rgb), 2.2);
                #endif
                if (kind > 0.5) { shine = _EyeSpecStrength; gloss = Gloss(_EyeSpecWidth); wrap = 0.2; }
                else albedo *= 0.88 + 0.24 * Noise(p * 2.3);

                Light key = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                float facing = dot(n, key.direction), shadow = key.shadowAttenuation, open = i.clay.w;
                float diffuse = saturate((facing + wrap) / (1.0 + wrap)) * shadow;
                float spark = pow(saturate(dot(sparkNormal, normalize(key.direction + v))), gloss) * shine * shadow * step(0.0, facing);
                float3 ambient = lerp(_Ground.rgb, _Sky.rgb, 0.5 + 0.5 * n.y) * open;
                float fill = saturate(dot(n, normalize(float3(0.75, 0.25, -0.6)))) * open;
                float rim = pow(1.0 - saturate(dot(n, v)), 3.0) * saturate(dot(n, normalize(float3(0.6, 0.5, 0.6)))) * open * (kind > 0.5 ? 1.0 : _RimStrength);

                float3 c = albedo * (key.color * diffuse + ambient + _Fill.rgb * fill) + spark * key.color
                    + _Glow.rgb * (0.4 + 0.6 * shadow) + rim * float3(0.54, 0.36, 0.27);
                if (_Metal > 0.0)
                {
                    // Metal has no colour of its own light, only tinted reflections: a lamp by the key light, a window on the right, a dark floor.
                    float3 r = reflect(-v, n);
                    float lamp = smoothstep(0.72, 0.9, dot(r, key.direction)) * shadow, window = smoothstep(0.8, 0.93, dot(r, normalize(float3(0.8, 0.15, -0.58))));
                    // Dark below and at the horizon, bright above: without dark reflections gold looks like yellow plastic.
                    float3 room = float3(0.2, 0.1, 0.04) + _Sky.rgb * float3(1.1, 0.95, 0.7) * smoothstep(0.05, 0.9, r.y) + float3(0.5, 0.26, 0.1) * smoothstep(-0.25, -0.8, r.y);
                    float3 tint = lerp(albedo, float3(1.0, 0.72, 0.3), 0.5 * pow(1.0 - saturate(dot(n, v)), 4.0));
                    float3 gold = tint * (room + key.color * (diffuse * 0.55 + lamp * 3.4) + _Fill.rgb * window * 1.6) * (0.35 + 0.65 * open)
                        + smoothstep(0.96, 0.995, dot(r, key.direction)) * shadow * key.color * float3(2.6, 2.2, 1.4);
                    c = lerp(c, gold, _Metal);
                }
                return half4(Tonemap(c * _Exposure), 1.0);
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
