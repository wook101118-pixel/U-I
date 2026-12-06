Shader "sung_wook/ToxicLake"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _CrestColor ("Crest Color", Color) = (1, 1, 1, 1)
        _SurfaceY ("Surface Y", Float) = -3
        _PixelsPerUnit ("Pixels Per Unit", Float) = 16
        _WaveAmplitude ("Wave Amplitude", Float) = 4
        _WaveLength ("Wave Length", Float) = 4.5
        _FoamStrength ("Foam Strength", Float) = 0.4
        _WaveSpeed ("Wave Speed", Float) = 0.35
        _RippleStrength ("Ripple Strength", Float) = 0.3
        _RippleSpacing ("Ripple Spacing", Float) = 12
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        TEXTURE2D(_MainTex);
        SAMPLER(sampler_MainTex);

        CBUFFER_START(UnityPerMaterial)
            half4  _Color;
            half4  _CrestColor;
            float  _SurfaceY;
            float  _PixelsPerUnit;
            float  _WaveAmplitude;
            float  _WaveLength;
            float  _WaveSpeed;
            float  _FoamStrength;
            float  _RippleStrength;
            float  _RippleSpacing;
        CBUFFER_END

        struct Attributes
        {
            float3 positionOS : POSITION;
            float4 color      : COLOR;
            float2 uv         : TEXCOORD0;
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            half4  color      : COLOR;
            float2 uv         : TEXCOORD0;
            float3 positionWS : TEXCOORD1;
        };

        Varyings Vert(Attributes input)
        {
            Varyings output;
            output.positionWS = TransformObjectToWorld(input.positionOS);
            output.positionCS = TransformWorldToHClip(output.positionWS);
            output.uv         = input.uv;
            output.color      = input.color * _Color;
            return output;
        }

        float WaveDepth(float x, float t)
        {
            float k     = 6.2831853 / max(_WaveLength, 0.01);
            float phase = t * _WaveSpeed * 6.2831853;
            float w     = sin(x * k - phase) * 0.65 + sin(x * k * 2.3 + phase * 1.7 + 1.3) * 0.35;
            return (w * 0.5 + 0.5) * _WaveAmplitude;
        }

        half4 Frag(Varyings input) : SV_Target
        {
            float  ppu     = _PixelsPerUnit;
            float  t       = _Time.y;
            float2 pix     = floor(input.positionWS.xy * ppu);
            float  centerX = (pix.x + 0.5) / ppu;

            float depth   = round(WaveDepth(centerX, t));
            float surface = _SurfaceY * ppu - depth;
            float below   = surface - (pix.y + 0.5);

            float mask  = step(0.0, below);
            float crest = step(abs(below - 0.5), 0.25);
            float foam  = step(abs(below - 1.5), 0.25) * _FoamStrength * saturate(1.0 - depth / max(_WaveAmplitude, 0.01) + 0.35);

            half4 color = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);

            float rowFromTop = _SurfaceY * ppu - pix.y - 1.0;
            float spacing    = max(_RippleSpacing, 4.0);
            float band       = floor(rowFromTop / spacing);
            float inBand     = rowFromTop - band * spacing;
            float lineY      = spacing * 0.5 + round(1.5 * sin(centerX * 1.7 + t * 1.3 + band * 2.1));
            float onLine     = step(abs(inBand - lineY), 0.25);
            float direction  = fmod(band, 2.0) < 1.0 ? 1.0 : -1.0;
            float dash       = frac(centerX * 0.35 - t * 0.25 * direction + band * 0.37);
            float dashMask   = step(0.55, dash) * step(dash, 0.95);
            float ripple     = onLine * dashMask * _RippleStrength * step(spacing * 0.5, rowFromTop);

            color.rgb = lerp(color.rgb, _CrestColor.rgb, saturate(max(max(crest, foam), ripple)));
            color    *= input.color;
            color.a  *= mask;
            return color;
        }
        ENDHLSL

        Pass
        {
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            ENDHLSL
        }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            ENDHLSL
        }
    }
}
