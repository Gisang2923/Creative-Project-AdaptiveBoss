Shader "Sprites/GroundFog"
{
    Properties
    {
        _FogColor ("Fog Color", Color) = (0.4, 0.38, 0.35, 1)
        _Opacity ("Opacity", Range(0, 1)) = 0.22
        _FlowSpeed ("Flow Speed", Float) = 0.025
        _NoiseScale ("Noise Scale", Float) = 9
        _EdgeSoftness ("Edge Softness", Range(0.01, 1)) = 0.65
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 vertex : SV_POSITION; float2 uv : TEXCOORD0; };
            fixed4 _FogColor;
            float _Opacity, _FlowSpeed, _NoiseScale, _EdgeSoftness;
            float hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float noise(float2 p)
            {
                float2 cell = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(hash(cell), hash(cell + float2(1, 0)), f.x),
                    lerp(hash(cell + float2(0, 1)), hash(cell + 1), f.x), f.y);
            }
            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                float t = _Time.y * _FlowSpeed;
                float2 p = i.uv * float2(_NoiseScale, 2.5);
                float n1 = noise(p + float2(t, t * 0.12));
                float n2 = noise(p * 1.83 + float2(-t * 0.63, t * 0.17));
                float density = saturate(0.25 + n1 * 0.5 + n2 * 0.35);
                float heightFade = 1.0 - smoothstep(0.0, _EdgeSoftness, i.uv.y);
                float sideFade = smoothstep(0.0, 0.035, i.uv.x) *
                    smoothstep(0.0, 0.035, 1.0 - i.uv.x);
                return fixed4(_FogColor.rgb,
                    saturate(_FogColor.a * _Opacity * density * heightFade * sideFade));
            }
            ENDCG
        }
    }
}
