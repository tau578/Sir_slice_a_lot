// Пластилин: цвет из вершин, бугры и отпечатки пальцев считаются на лету.
// Для браузера бугры и отпечатки нужно будет запечь в текстуру.
Shader "Sir Slice-a-lot/Clay"
{
    Properties
    {
        [Toggle(_CHEESE)] _Cheese ("Сыр: гладкий, без отпечатков", Float) = 0

        _SpecStrength ("Highlight strength", Range(0, 0.5)) = 0.22
        _SpecWidth ("Highlight width", Range(0, 1)) = 0.5058
        _SpecDetail ("Highlight break-up by bumps", Range(0, 1)) = 1
        _EyeSpecStrength ("Eyes: highlight strength", Range(0, 2)) = 0.9
        _EyeSpecWidth ("Eyes: highlight width", Range(0, 1)) = 0.21545

        _BumpStrength ("Сила бугров", Range(0, 2)) = 1
        _Fingerprints ("Fingerprint strength", Range(0, 2)) = 1
        _Wrap ("Shadow softness", Range(0, 1)) = 0.12

        _RimStrength ("Rim light strength", Range(0, 2)) = 1
        _Exposure ("Яркость", Range(0, 1)) = 0.43
        _Sky ("Свет сверху", Color) = (0.765, 0.807, 0.877, 1)
        _Ground ("Отсвет снизу", Color) = (0.62, 0.485, 0.45, 1)
        _Fill ("Заполняющий свет справа", Color) = (0.62, 0.557, 0.537, 1)
        [HideInInspector] _Boil ("Сдвиг отпечатков", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float _Cheese, _BumpStrength, _Exposure, _Boil;
            float _SpecStrength, _SpecWidth, _SpecDetail, _EyeSpecStrength, _EyeSpecWidth, _Fingerprints, _Wrap, _RimStrength;
            float4 _Sky, _Ground, _Fill;
        CBUFFER_END

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            half4 color : COLOR;
            float4 clay : TEXCOORD0;
        };
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local _CHEESE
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
                o.clay = v.clay;
                o.color = v.color;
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

            float Fingerprint(float3 p)
            {
                float3 q = p * 1.9 + 0.4 * Noise(p * 2.0), i = floor(q), f = frac(q) - 0.5;
                if (Hash(i + 7.0) < 0.45) return 0.0;
                float3 o = (float3(Hash(i), Hash(i + 3.0), Hash(i + 5.0)) - 0.5) * 0.5;
                float mask = smoothstep(0.36, 0.16, length((f - o) * float3(1.0, 0.75, 1.0)));
                float3 centre = o + float3(0.1, -0.3, 0.0);
                return mask * sin(length((f - centre) * float3(1.25, 0.8, 1.0)) * 115.0 + 3.0 * Noise(p * 7.0));
            }

            // Высота поверхности. Материал лежит в альфе цвета: 0 пластилин, 0.5 плитка, 1 глаз.
            float Height(float3 p, float kind)
            {
                #if _CHEESE
                return 0.0016 * Noise(p * 11.0);
                #else
                if (kind > 0.75) return 0.0;
                p += _Boil * float3(0.05, 0.03, 0.04) * step(kind, 0.25);
                float h = 0.030 * Noise(p * 3.1) + 0.016 * abs(Noise(p * 6.3 + 9.0) - 0.5) + 0.0045 * Noise(p * 19.0) + 0.0011 * _Fingerprints * Fingerprint(p);
                if (kind > 0.25)
                    h -= 0.02 * (smoothstep(0.06, 0.0, abs(frac(p.x * 1.15 + 0.04 * sin(p.y * 3.0)) - 0.5)) +
                                 smoothstep(0.06, 0.0, abs(frac(p.y * 1.35 + 0.05 * sin(p.x * 2.0)) - 0.5)));
                return h;
                #endif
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
                float3 glow = 0.0;
                #if _CHEESE
                albedo = float3(0.84, 0.40, 0.035) * (0.9 + 0.16 * Noise(p * 5.0));
                glow = float3(0.16, 0.06, 0.0);
                #else
                albedo = pow(abs(i.color.rgb), 2.2);
                if (kind > 0.75) { shine = _EyeSpecStrength; gloss = Gloss(_EyeSpecWidth); wrap = 0.2; }
                else albedo *= 0.88 + 0.24 * Noise(p * 2.3);
                #endif

                Light key = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                float facing = dot(n, key.direction), shadow = key.shadowAttenuation, open = i.clay.w;
                float diffuse = saturate((facing + wrap) / (1.0 + wrap)) * shadow;
                float spark = pow(saturate(dot(sparkNormal, normalize(key.direction + v))), gloss) * shine * shadow * step(0.0, facing);
                float3 ambient = lerp(_Ground.rgb, _Sky.rgb, 0.5 + 0.5 * n.y) * open;
                float fill = saturate(dot(n, normalize(float3(0.75, 0.25, -0.6)))) * open;
                float rim = pow(1.0 - saturate(dot(n, v)), 3.0) * saturate(dot(n, normalize(float3(0.6, 0.5, 0.6)))) * open * (kind > 0.75 ? 1.0 : _RimStrength);

                float3 c = albedo * (key.color * diffuse + ambient + _Fill.rgb * fill) + spark * key.color
                    + glow * (0.4 + 0.6 * shadow) + rim * float3(0.54, 0.36, 0.27);
                float2 u = (i.positionCS.xy - 0.5 * _ScaledScreenParams.xy) / _ScaledScreenParams.y;
                c *= 1.0 - 0.35 * smoothstep(0.45, 1.05, length(u * float2(0.8, 1.0)));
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
