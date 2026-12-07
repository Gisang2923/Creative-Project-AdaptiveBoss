Shader "THE LAST OATH/UI/Gothic HUD Color Grade"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Image Color", Color) = (1, 1, 1, 1)
        _Saturation ("Saturation", Range(0, 1.5)) = 1
        _Brightness ("Brightness", Range(0.5, 1.5)) = 1
        _Contrast ("Contrast", Range(0.5, 1.5)) = 1
        _Tint ("Tint", Color) = (1, 1, 1, 1)
        _HighlightCompression ("Highlight Compression", Range(0, 1)) = 0
        _EffectStrength ("Effect Strength", Range(0, 1)) = 0

        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
        [HideInInspector] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "GothicHudColorGrade"

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 localPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            fixed4 _Color;
            fixed4 _Tint;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;
            half _Saturation;
            half _Brightness;
            half _Contrast;
            half _HighlightCompression;
            half _EffectStrength;

            v2f vert(appdata_t input)
            {
                v2f output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.localPosition = input.vertex;
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.texcoord = input.texcoord;
                output.color = input.color * _Color;
                return output;
            }

            fixed4 frag(v2f input) : SV_Target
            {
                fixed4 sprite = tex2D(_MainTex, input.texcoord) + _TextureSampleAdd;
                half3 original = sprite.rgb;
                half luminance = dot(original, half3(0.2126, 0.7152, 0.0722));
                half3 graded = lerp(half3(luminance, luminance, luminance), original, _Saturation);
                graded = (graded - 0.5h) * _Contrast + 0.5h;
                graded = saturate(graded * _Brightness * _Tint.rgb);

                // Compress only the brightest tones; dark metal detail stays intact.
                half3 highlights = max(graded - 0.6h, 0.0h);
                graded -= _HighlightCompression * highlights * highlights / 0.4h;

                fixed4 result = fixed4(lerp(original, graded, _EffectStrength), sprite.a);
                result *= input.color;

                #ifdef UNITY_UI_CLIP_RECT
                result.a *= UnityGet2DClipping(input.localPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(result.a - 0.001h);
                #endif

                return result;
            }
            ENDCG
        }
    }
}
