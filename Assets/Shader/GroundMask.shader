Shader "Custom/GroundHole"
{
    Properties
    {
        _GroundColor ("Ground Color", Color) = (0.93, 0.96, 1.0, 1)
        _BaseMap ("Ground Texture", 2D) = "white" {}
        _Tiling ("Texture Tiling", Float) = 0.15

        _NoiseStrength ("Noise Strength", Range(0, 0.3)) = 0.08
        _SparkleDensity ("Sparkle Density", Range(0, 0.05)) = 0.008
        _SparkleStrength ("Sparkle Strength", Range(0, 1)) = 0.5

        _RimColor ("Ribbon Outline Color", Color) = (0.35, 0.2, 0.1, 1)
        _RimWidth ("Ribbon Width (x radius)", Float) = 0.18
        _StripeColorA ("Stripe Color A", Color) = (0.85, 0.1, 0.16, 1)
        _StripeColorB ("Stripe Color B", Color) = (1, 1, 1, 1)
        _StripeCount ("Stripe Count (integer)", Float) = 28
        _StripeTwist ("Stripe Twist", Float) = 1.0

        _RimOuterColor ("Soft Outer Ring Color", Color) = (0.75, 0.85, 0.95, 1)
        _OuterWidth ("Soft Outer Ring (x radius)", Float) = 0.3
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        // ---------- Main pass ----------
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            // Hole script theke global ashe
            float4 _HolePos;
            float _HoleRadius;

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _GroundColor;
                half4 _RimColor;
                half4 _RimOuterColor;
                half4 _StripeColorA;
                half4 _StripeColorB;
                float _Tiling;
                float _NoiseStrength;
                float _SparkleDensity;
                float _SparkleStrength;
                float _RimWidth;
                float _OuterWidth;
                float _StripeCount;
                float _StripeTwist;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            float h21(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }

            float vnoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(h21(i), h21(i + float2(1, 0)), u.x),
                            lerp(h21(i + float2(0, 1)), h21(i + float2(1, 1)), u.x), u.y);
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionCS = TransformWorldToHClip(OUT.positionWS);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 wp = IN.positionWS.xz;
                float2 d2 = wp - _HolePos.xz;
                float dist = length(d2);

                // hole er bhitor pixel kete fela
                clip(dist - _HoleRadius);

                // ---------- snow ground ----------
                half3 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, wp * _Tiling).rgb;
                float n = vnoise(wp * 0.35) * 0.65 + vnoise(wp * 1.1) * 0.35;
                half3 ground = tex * _GroundColor.rgb * lerp(1.0 - _NoiseStrength, 1.0, n);

                // ---------- ribbon ----------
                float edge = dist - _HoleRadius;                    // hole er edge e 0
                float rw = max(_RimWidth * _HoleRadius, 1e-4);      // width radius er sathe bare
                float ow = _OuterWidth * _HoleRadius;
                float pix = max(fwidth(dist), 1e-5);

                float ribbon = 1.0 - smoothstep(rw - pix, rw + pix, edge);
                float bevel = 1.0 - smoothstep(rw, rw + ow, edge);

                // candy stripe: angle diye, twist diye diagonal
                float turns = atan2(d2.y, d2.x) * 0.15915494;       // -0.5 theke 0.5
                float t = turns * _StripeCount + (edge / rw) * _StripeTwist;
                float tri = abs(frac(t) * 2.0 - 1.0);
                float w = 2.0 * pix * (_StripeCount * 0.15915494 / max(dist, 1e-3) + abs(_StripeTwist) / rw);
                float stripe = smoothstep(0.5 - w, 0.5 + w, tri);
                half3 ribbonCol = lerp(_StripeColorA.rgb, _StripeColorB.rgb, stripe);

                // patla outline (tomar brown)
                float inner = 1.0 - smoothstep(0.0, rw * 0.14, edge);
                float outer = smoothstep(rw * 0.86, rw, edge);
                ribbonCol = lerp(ribbonCol, _RimColor.rgb, saturate(inner + outer));

                half3 albedo = lerp(ground, _RimOuterColor.rgb, bevel * 0.7);
                albedo = lerp(albedo, ribbonCol, ribbon);

                // ---------- lighting ----------
                float4 shadowCoord = TransformWorldToShadowCoord(IN.positionWS);
                Light mainLight = GetMainLight(shadowCoord);
                half3 n3 = normalize(IN.normalWS);
                half ndl = saturate(dot(n3, mainLight.direction));
                half3 diffuse = mainLight.color * ndl * mainLight.shadowAttenuation;
                half3 ambient = SampleSH(n3);

                half3 color = albedo * (diffuse + ambient);

                // ---------- sparkle (ribbon e na) ----------
                float2 cell = floor(wp * 12.0);
                float twinkle = 0.5 + 0.5 * sin(_Time.y * 4.0 + h21(cell + 7.0) * 6.2831);
                float sparkle = step(1.0 - _SparkleDensity, h21(cell)) * twinkle * (1.0 - ribbon);
                color += sparkle * _SparkleStrength;

                return half4(color, 1);
            }
            ENDHLSL
        }

        // ---------- Shadow pass (hole er jaygay shadow o kete jabe) ----------
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            float4 _HolePos;
            float _HoleRadius;
            float3 _LightDirection;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(IN.normalOS);
                float4 posCS = TransformWorldToHClip(ApplyShadowBias(OUT.positionWS, normalWS, _LightDirection));
                #if UNITY_REVERSED_Z
                    posCS.z = min(posCS.z, UNITY_NEAR_CLIP_VALUE * posCS.w);
                #else
                    posCS.z = max(posCS.z, UNITY_NEAR_CLIP_VALUE * posCS.w);
                #endif
                OUT.positionCS = posCS;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                clip(distance(IN.positionWS.xz, _HolePos.xz) - _HoleRadius);
                return 0;
            }
            ENDHLSL
        }
    }
}