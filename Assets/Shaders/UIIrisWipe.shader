// Full-screen black overlay with a circular hole. Shrinking _Radius closes the iris
// until the screen is pitch black. Optional pixelation gives the edge a chunky pixel-art look.
Shader "UI/IrisWipe"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Color", Color) = (0,0,0,1)

        // Hole radius, measured in screen heights. A negative value = fully closed (all black).
        _Radius ("Radius", Float) = 1
        // Hole center, 0..1 across the screen (0.5, 0.5 = middle).
        _Center ("Center", Vector) = (0.5, 0.5, 0, 0)
        // Soft edge width, in screen heights. 0 = hard edge.
        _Softness ("Softness", Float) = 0
        // 0 = smooth edge. Otherwise the circle is drawn on a grid this many pixels tall.
        _PixelsHigh ("Pixels High", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Overlay"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Name "Default"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color  : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color  : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            fixed4 _Color;
            float _Radius;
            float4 _Center;
            float _Softness;
            float _PixelsHigh;

            v2f vert(appdata_t v)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.vertex = UnityObjectToClipPos(v.vertex);
                OUT.color = v.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                // Position on screen, 0..1. (The overlay covers the whole screen.)
                float2 uv = IN.vertex.xy / _ScreenParams.xy;
                #if UNITY_UV_STARTS_AT_TOP
                uv.y = 1.0 - uv.y;
                #endif

                float aspect = _ScreenParams.x / _ScreenParams.y;

                // Optional: snap to a coarse pixel grid so the circle edge is stair-stepped.
                if (_PixelsHigh > 0.5)
                {
                    float2 grid = float2(_PixelsHigh * aspect, _PixelsHigh);
                    uv = (floor(uv * grid) + 0.5) / grid;
                }

                float2 p = uv - _Center.xy;
                p.x *= aspect;
                float d = length(p);

                // 0 inside the hole (see-through), 1 outside (black).
                float a = (_Softness > 0.0001)
                    ? smoothstep(_Radius, _Radius + _Softness, d)
                    : step(_Radius, d);

                fixed4 col = IN.color;
                col.a *= a;
                return col;
            }
            ENDCG
        }
    }
}
