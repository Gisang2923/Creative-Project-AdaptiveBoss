Shader "UI/EnvironmentScreenDarkness"
{
    Properties
    {
        _DarkColor ("Dark Color", Color) = (0, 0, 0, 1)
        _Center ("Player Center", Vector) = (0.5, 0.5, 0, 0)
        _Aspect ("Aspect", Float) = 1.77778
        _Radius ("Bright Radius", Range(0, 2)) = 0.3
        _Softness ("Softness", Range(0.001, 2)) = 0.8
        _OuterStrength ("Overall Darkness", Range(0, 1)) = 0.45
        _InnerStrength ("Near Player Darkness", Range(0, 1)) = 0.05
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            struct v2f { float4 vertex : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            fixed4 _DarkColor;
            float4 _Center;
            float _Aspect, _Radius, _Softness, _OuterStrength, _InnerStrength;
            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                float2 offset = (i.uv - _Center.xy) * float2(_Aspect, 1);
                float distanceFromPlayer = length(offset);
                float blend = smoothstep(_Radius, _Radius + max(_Softness, 0.001), distanceFromPlayer);
                float darkness = lerp(_InnerStrength, _OuterStrength, blend);
                return fixed4(_DarkColor.rgb * i.color.rgb,
                    saturate(darkness * _DarkColor.a * i.color.a));
            }
            ENDCG
        }
    }
}
