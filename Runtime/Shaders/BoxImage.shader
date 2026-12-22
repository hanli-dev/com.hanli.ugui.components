Shader "Hanli/UI/BoxImage"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Alpha Clip", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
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
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            #include "UnityCG.cginc"

            /// <summary>接收矩形几何与外观参数。</summary>
            struct Attributes
            {
                float4 vertex : POSITION;
                half4 color : COLOR;
                float4 uv : TEXCOORD0;
                float4 box : TEXCOORD1;
                float4 radii : TEXCOORD2;
                float4 colors : TEXCOORD3;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            /// <summary>传递局部坐标、颜色与遮罩参数。</summary>
            struct Varyings
            {
                float4 vertex : SV_POSITION;
                float4 uv : TEXCOORD0;
                float4 box : TEXCOORD1;
                float4 radii : TEXCOORD2;
                half4 fill : TEXCOORD3;
                half4 stroke : TEXCOORD4;
                float4 mask : TEXCOORD5;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            half4 _TextureSampleAdd;
            float4 _ClipRect;
            float _UIMaskSoftnessX, _UIMaskSoftnessY;

            half4 decodeColor(float2 packedColor)
            {
                float2 high = floor(packedColor / 256);
                float2 low = packedColor - high * 256;
                half4 c = half4(high.x, low.x, high.y, low.y) / 255.0;
                #ifndef UNITY_COLORSPACE_GAMMA
                    c.rgb = GammaToLinearSpace(c.rgb);
                #endif
                return c;
            }

            Varyings vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.box = v.box;
                o.radii = v.radii;
                o.fill = decodeColor(v.colors.xy) * v.color;
                o.stroke = decodeColor(v.colors.zw) * v.color;
                float2 pixel = o.vertex.w / abs(mul((float2x2)UNITY_MATRIX_P, _ScreenParams.xy));
                float4 rect = clamp(_ClipRect, -2e10, 2e10);
                o.mask = float4(v.vertex.xy * 2 - rect.xy - rect.zw,
                    0.25 / (0.25 * float2(_UIMaskSoftnessX, _UIMaskSoftnessY) + abs(pixel)));
                return o;
            }

            float distanceToBox(float2 p, float2 extent, float4 r)
            {
                // 同时检查四个角，兼容超过半边长的独立圆角。
                float4 x = max(0, float4(-p.x, p.x, p.x, -p.x) - extent.x + r);
                float4 y = max(0, float4(p.y, p.y, -p.y, -p.y) - extent.y + r);
                float4 d = sqrt(x*x + y*y) - r;
                float2 edge = abs(p) - extent;
                float straight = max(edge.x, edge.y);
                d = lerp(straight.xxxx, d, step(0.000001, x * y));
                return max(max(d.x, d.y), max(d.z, d.w));
            }

            half4 frag(Varyings i) : SV_Target
            {
                float2 p = i.uv.zw;
                float2 extent = i.box.xy;
                float width = i.box.z;
                float limit = i.box.w;
                float outer = distanceToBox(p, extent, i.radii);
                float2 pixel = max(fwidth(p), 0.0001);
                float aa = clamp(fwidth(outer), min(pixel.x, pixel.y), max(pixel.x, pixel.y) * 1.414214);
                float coverage = saturate(0.5 - outer / aa);
                float fillCoverage = coverage;
                if (width > 0)
                {
                    float inner = distanceToBox(p, extent - width, max(0, i.radii - width));
                    fillCoverage = width >= min(extent.x, extent.y) ? 0 : min(coverage, saturate(0.5 - inner / aa));
                }
                half4 fill = (tex2D(_MainTex, i.uv.xy) + _TextureSampleAdd) * i.fill;
                if (limit != 0)
                    fill.a *= saturate(0.5 + (abs(limit) - abs(limit > 0 ? p.x : p.y)) / (limit > 0 ? pixel.x : pixel.y));
                half4 stroke = i.stroke;
                fill.a *= fillCoverage;
                stroke.a *= coverage - fillCoverage;
                half4 result = half4(fill.rgb * fill.a + stroke.rgb * stroke.a, fill.a + stroke.a);
                #ifdef UNITY_UI_CLIP_RECT
                    float2 mask = saturate((_ClipRect.zw - _ClipRect.xy - abs(i.mask.xy)) * i.mask.zw);
                    result *= mask.x * mask.y;
                #endif
                #ifdef UNITY_UI_ALPHACLIP
                    clip(result.a - 0.001);
                #endif
                return result;
            }
            ENDCG
        }
    }
}
